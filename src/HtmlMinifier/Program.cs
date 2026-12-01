using System.CommandLine;
using HtmlMinifier;

var rootCommand = new RootCommand("HTML Minifier");

// Add upstream repository directory option.
var upstreamOption = new Option<string>("--upstream", "-u")
{
    Required = true,
    Description = "Upstream repository directory"
};
rootCommand.Options.Add(upstreamOption);

// Add upstream repository remote option.
var upstreamRemoteOption = new Option<string>("--upstream-remote")
{
    Description = "Upstream repository remote name. Defaults to origin"
};
rootCommand.Options.Add(upstreamRemoteOption);

// Add upstream repository branch option.
var upstreamBranchOption = new Option<string>("--upstream-branch")
{
    Description = "Upstream repository branch. Defaults to main"
};
rootCommand.Options.Add(upstreamBranchOption);

// Add upstream baseline commit option.
// This is where the local repository is based on.
var upstreamCommitOption = new Option<string>("--baseline-commit", "-c")
{
    Required = true,
    Description = "Upstream baseline commit hash"
};
rootCommand.Options.Add(upstreamCommitOption);

// Add local target repository directory option.
var targetOption = new Option<string>("--target", "-t")
{
    Required = true,
    Description = "Target repository directory"
};
rootCommand.Options.Add(targetOption);

// Add local target repository branch option.
var targetBranchOption = new Option<string>("--target-branch")
{
    Description = "Target repository branch. Defaults to main"
};
rootCommand.Options.Add(targetBranchOption);

// Add allow deletion option.
// When enabled, allow upstream to delete files in the target repository.
var allowDeleteOption = new Option<bool>("--allow-delete")
{
    Description = "Allow upstream to delete files. Defaults to false"
};
rootCommand.Options.Add(allowDeleteOption);

// Add dry run option.
// When enabled, the tool will not actually merge the commits.
var dryRunOption = new Option<bool>("--dry-run")
{
    Description = "Dry run. Defaults to false"
};
rootCommand.Options.Add(dryRunOption);

// Parse command line arguments and execute the main entry point.
rootCommand.SetAction(parseResult =>
{
    var upstream = parseResult.GetValue(upstreamOption);
    var upstreamRemote = parseResult.GetValue(upstreamRemoteOption) ?? "origin";
    var upstreamBranch = parseResult.GetValue(upstreamBranchOption) ?? "main";
    var upstreamCommit = parseResult.GetValue(upstreamCommitOption);
    var target = parseResult.GetValue(targetOption);
    var targetBranch = parseResult.GetValue(targetBranchOption) ?? "main";
    var allowDelete = parseResult.GetValue(allowDeleteOption);
    var dryRun = parseResult.GetValue(dryRunOption);
    return Action.MainEntryPoint(upstream, upstreamRemote, upstreamBranch, upstreamCommit,
        target, targetBranch, allowDelete, dryRun);
});

return rootCommand.Parse(args).Invoke();


