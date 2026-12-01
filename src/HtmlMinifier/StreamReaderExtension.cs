using System.Text;
using System.Text.RegularExpressions;

namespace HtmlMinifier;

public static partial class StreamReaderExtension
{
    /// <summary>
    /// Minify the HTML code
    /// </summary>
    /// <param name="reader">The StreamReader.</param>
    /// <param name="features">Any features to enable / disable.</param>
    /// <returns>The minified HTML code.</returns>
    public static string MinifyHtmlCode(this StreamReader reader, Features features)
    {
        ArgumentNullException.ThrowIfNull(reader);

        ArgumentNullException.ThrowIfNull(features);

        try
        {
            return MinifyHtmlCode(reader.ReadToEnd(), features);
        }
        catch (OutOfMemoryException ex)
        {
            throw new InvalidOperationException("File is too large to process", ex);
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException("Error reading file content", ex);
        }
    }

    /// <summary>
    /// Minifies the HTML code
    /// </summary>
    /// <param name="htmlCode">The HTML as a string</param>
    /// <param name="features">Any features to enable / disable.</param>
    /// <returns>The minified HTML code.</returns>
    public static string MinifyHtmlCode(string htmlCode, Features features)
    {
        if (string.IsNullOrEmpty(htmlCode))
        {
            return htmlCode;
        }

        ArgumentNullException.ThrowIfNull(features);

        try
        {
            string contents;

            // Minify the contents
            contents = MinifyHtml(htmlCode, features);

            // Ensure that the max length is less than 65K characters
            contents = EnsureMaxLength(contents, features);

            // Re-add the @model declaration
            contents = ReArrangeDeclarations(contents);

            return contents;
        }
        catch (ArgumentException)
        {
            throw;
        }
        catch (RegexMatchTimeoutException ex)
        {
            throw new InvalidOperationException("Minification timed out - file may be too complex", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Failed to minify HTML content: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Find any occurences of the particular Razor keywords
    /// and add a new line or move to the top of the view.
    /// </summary>
    /// <param name="fileContents">The contents of the file</param>
    /// <returns>
    /// The <see cref="string"/>.
    /// </returns>
    public static string ReArrangeDeclarations(string fileContents)
    {
        // A list of all the declarations
        Dictionary<string, bool> declarations = new()
        {
            { "@model ", true },
            { "@using ", false },
            { "@inherits ", false }
        };

        // Loop through the declarations
        foreach (var declaration in declarations)
        {
            fileContents = ReArrangeDeclaration(fileContents, declaration.Key, declaration.Value);
        }

        return fileContents;
    }

    /// <summary>
    /// Re-arranges the razor syntax on its own line.
    /// It seems to break the razor engine if this isnt on
    /// it's own line in certain cases.
    /// </summary>
    /// <param name="fileContents">The file contents.</param>
    /// <param name="declaration">The declaration keywords that will cause a new line split.</param>
    /// <returns>
    /// The <see cref="string"/>.
    /// </returns>
    private static string ReArrangeDeclaration(string fileContents, string declaration, bool bringToTop)
    {
        // Find possible multiple occurences in the file contents
        MatchCollection matches = Regex.Matches(fileContents, declaration);

        // Loop through the matches
        int alreadyMatched = 0;
        foreach (Match match in matches)
        {
            int position = declaration.Length;
            int declarationPosition = match.Index;

            // If we have more than one match, we need to keep the counter moving everytime we add a new line
            if (matches.Count > 1 && alreadyMatched > 0)
            {
                // Cos we added one or more new line break \n\r
                declarationPosition += (2 * alreadyMatched);
            }

            while (declarationPosition >= 0)
            {
                // Move one forward
                position += 1;
                if (position > fileContents.Length) break;
                string substring = fileContents.Substring(declarationPosition, position);

                // Check if it contains a whitespace at the end
                if (!substring.EndsWith(", ") && (substring.EndsWith(' ')
                    || substring.EndsWith('>') && fileContents.Substring(declarationPosition + position - 1, 2) != ">>"))
                {
                    if (bringToTop)
                    {
                        // First replace the occurence
                        fileContents = fileContents.Replace(substring, "");

                        // Next move it to the top on its own line
                        fileContents = substring + Environment.NewLine + fileContents;
                        break;
                    }
                    else
                    {
                        // Add a line break afterwards
                        fileContents = fileContents.Replace(substring, substring + Environment.NewLine);
                        alreadyMatched++;
                        break;
                    }
                }
            }
        }

        return fileContents;
    }

    /// <summary>
    /// Minifies the given HTML string.
    /// </summary>
    /// <param name="htmlContents">The html to minify.</param>
    /// <param name="features">The features</param>
    /// <returns>
    /// The <see cref="string"/>.
    /// </returns>
    public static string MinifyHtml(string htmlContents, Features features)
    {
        if (string.IsNullOrEmpty(htmlContents))
        {
            return htmlContents;
        }

        ArgumentNullException.ThrowIfNull(features);

        try
        {
            // First, remove all JavaScript comments
            if (!features.IgnoreJsComments)
            {
                htmlContents = RemoveJavaScriptComments(htmlContents);
            }

            // Extract <pre>, <textarea> and <code> contents to protect their whitespace
            var preTagContents = new List<string>();
            htmlContents = PreTextAreaCodeRegex.Replace(htmlContents, match =>
            {
                preTagContents.Add(match.Value);
                return $"{{{{PRE_TAG_CONTENT_{preTagContents.Count - 1}}}}}";
            });

            // Remove special keys
            htmlContents = htmlContents.Replace("/*", "{{{SLASH_STAR}}}");

            // Minify the string
            htmlContents = CommentRegex.Replace(htmlContents, "");

            // ReplaceTextLine
            htmlContents = ReplaceTextLine(htmlContents);

            // Replace line comments
            htmlContents = TripleCommentRegex.Replace(htmlContents, "");

            // Replace line comments
            htmlContents = LineCommentRegex.Replace(htmlContents, "");

            // Replace spaces between quotes
            htmlContents = SpaceBetweenQuotesRegex.Replace(htmlContents, " ");

            // Replace line breaks
            htmlContents = LineBreakRegex.Replace(htmlContents, "\n");

            // Preserve a single significant space between two adjacent inline elements
            // (e.g. two links). This whitespace is visible and must survive the bracket
            // rule below, which otherwise strips all whitespace between tags.
            // See https://github.com/deanhume/html-minifier/issues/59
            htmlContents = InlineTagsRegex.Replace(htmlContents, "$1{{{INLINE_SPACE}}}");

            // Replace spaces between brackets
            htmlContents = SpaceBetweenBracketsRegex.Replace(htmlContents, "><");

            // Restore the significant inline whitespace protected above
            htmlContents = htmlContents.Replace("{{{INLINE_SPACE}}}", " ");

            // Normalize whitespace inside attribute values
            htmlContents = WhitespaceInsideAttributeValueRegex.Replace(htmlContents, m =>
                "=\"" + m.Groups[1].Value.Trim() + "\"");

            // Replace comments
            if (!features.IgnoreHtmlComments)
            {
                if (features.IgnoreKnockoutComments)
                {
                    htmlContents = KnockoutCommentValueRegex.Replace(htmlContents, "");
                }
                else
                {
                    htmlContents = NormalCommentValueRegex.Replace(htmlContents, "");
                }
            }

            // single-line doctype must be preserved
            var firstEndBracketPosition = htmlContents.IndexOf('>', StringComparison.Ordinal);
            if (firstEndBracketPosition >= 0)
            {
                htmlContents = htmlContents.Remove(firstEndBracketPosition, 1);
                htmlContents = htmlContents.Insert(firstEndBracketPosition, ">");
            }

            // Put back special keys
            htmlContents = htmlContents.Replace("{{{SLASH_STAR}}}", "/*");

            // Restore <pre> contents
            for (int i = 0; i < preTagContents.Count; i++)
            {
                htmlContents = htmlContents.Replace($"{{{{PRE_TAG_CONTENT_{i}}}}}", preTagContents[i]);
            }

            return htmlContents.Trim();
        }
        catch (RegexMatchTimeoutException ex)
        {
            throw new InvalidOperationException("Regex operation timed out during minification", ex);
        }
        catch (ArgumentException ex)
        {
            throw new InvalidOperationException($"Invalid HTML content: {ex.Message}", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Unexpected error during minification: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Replaces new comment lines (@:) in Razor with HTML text tag
    /// </summary>
    /// <param name="htmlContents">The html to minify</param>
    /// <returns>A string with all comment lines replaced with text tags</returns>
    private static string ReplaceTextLine(string htmlContents)
    {
        var sb = new StringBuilder();
        htmlContents = htmlContents.Replace("\r\n", "\n");
        foreach (var line in RawLineBreakRegex.Split(htmlContents))
        {
            if (line.Contains("@:"))
                sb.AppendLine(line.Replace("@:", "<text>") + "</text>");
            else
                sb.AppendLine(line);
        }
        return sb.ToString();
    }

    /// <summary>
    /// Removes any JavaScript Comments in a script block
    /// </summary>
    /// <param name="javaScriptComments"></param>
    /// <returns>A string with all JS comments removed</returns>
    public static string RemoveJavaScriptComments(string javaScriptComments)
    {
        if (string.IsNullOrEmpty(javaScriptComments))
        {
            return javaScriptComments;
        }

        try
        {
            // Remove JavaScript comments
            Regex extractScripts = JavaScriptRegex;

            // Loop through the script blocks
            foreach (Match match in extractScripts.Matches(javaScriptComments))
            {
                var scriptBlock = match.Value;

                javaScriptComments = javaScriptComments.Replace(scriptBlock, JavaScriptCommentRegex.Replace(scriptBlock, ""));

            }

            return javaScriptComments;
        }
        catch (RegexMatchTimeoutException ex)
        {
            throw new InvalidOperationException("Timeout while removing JavaScript comments", ex);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException($"Error removing JavaScript comments: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Ensure that the max character count is less than 65K.
    /// If so, break onto the next line.
    /// </summary>
    /// <param name="htmlContents">The minified HTML</param>
    /// <param name="features">The features</param>
    /// <returns>A html string</returns>
    public static string EnsureMaxLength(string htmlContents, Features features)
    {
        if (features.MaxLength > 0)
        {
            int htmlLength = htmlContents.Length;
            int currentMaxLength = features.MaxLength;
            int position;

            while (htmlLength > currentMaxLength)
            {
                position = htmlContents.LastIndexOf("><", currentMaxLength);
                htmlContents = string.Concat(htmlContents.AsSpan(0, position + 1), "\n", htmlContents.AsSpan(position + 1));
                currentMaxLength += features.MaxLength;
            }
        }
        return htmlContents;
    }

    [GeneratedRegex(@"<(?:pre|textarea|code)[^>]*>[\s\S]*?<\/(?:pre|textarea|code)>")]
    private static partial Regex PreTextAreaCodeRegex { get; }

    [GeneratedRegex(@"/\*([^*]|[\r\n]|(\*+([^*/]|[\r\n])))*\*+/")]
    private static partial Regex CommentRegex { get; }

    [GeneratedRegex(@"/// (.*?)\r?\n", RegexOptions.Singleline)]
    private static partial Regex TripleCommentRegex { get; }

    [GeneratedRegex(@"(?<![/\\])// (.*?)\r?\n", RegexOptions.Singleline)]
    private static partial Regex LineCommentRegex { get; }

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpaceBetweenQuotesRegex { get; }

    [GeneratedRegex(@"\s*\n\s*")]
    private static partial Regex LineBreakRegex { get; }

    [GeneratedRegex(@"(</(?:a|abbr|acronym|b|bdi|bdo|big|button|cite|code|data|dfn|em|font|i|kbd|label|mark|q|rp|rt|ruby|s|samp|small|span|strike|strong|sub|sup|time|tt|u|var|wbr)>)\s+(?=<(?:a|abbr|acronym|b|bdi|bdo|big|button|cite|code|data|dfn|em|font|i|kbd|label|mark|q|rp|rt|ruby|s|samp|small|span|strike|strong|sub|sup|time|tt|u|var|wbr)[\s/>])", RegexOptions.IgnoreCase, "en-US")]
    private static partial Regex InlineTagsRegex { get; }

    [GeneratedRegex(@"\s*\>\s*\<\s*")]
    private static partial Regex SpaceBetweenBracketsRegex { get; }

    [GeneratedRegex(@"=""([^"">]*)""")]
    private static partial Regex WhitespaceInsideAttributeValueRegex { get; }

    [GeneratedRegex(@"<!--(?!(\[|<!|>|\s*#include))(?!ko .*)(?!\/ko)(.*?)-->")]
    private static partial Regex KnockoutCommentValueRegex { get; }

    [GeneratedRegex(@"<!--(?!(\[|<!|>|\s*#include))(.*?)-->")]
    private static partial Regex NormalCommentValueRegex { get; }

    [GeneratedRegex("\n")]
    private static partial Regex RawLineBreakRegex { get; }

    [GeneratedRegex(@"<script[^>]*>[\s\S]*?</script>")]
    private static partial Regex JavaScriptRegex { get; }

    [GeneratedRegex(@"[^:|""|'\\]//(.*?)\r?\n")]
    private static partial Regex JavaScriptCommentRegex { get; }
}
