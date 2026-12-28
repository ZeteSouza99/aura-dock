namespace AuraDock.UseCases.Welcome;

// Reads one version from a changelog in the format of Keep a Changelog.
public static class Changelog
{
    private const string VersionMark = "## ";
    private const string GroupMark = "### ";
    private const string ItemMark = "- ";

    // Null when the changelog does not have the version.
    public static ReleaseNotes? Find(string changelog, string version)
    {
        var lines = changelog.Split('\n').Select(line => line.Trim());
        var own = lines
            .SkipWhile(line => !line.StartsWith($"{VersionMark}[{version}]", StringComparison.Ordinal))
            .Skip(1)
            .TakeWhile(line => !line.StartsWith(VersionMark, StringComparison.Ordinal))
            .Where(line => line.Length > 0)
            .ToList();
        return own.Count == 0 ? null : Read(own);
    }

    private static ReleaseNotes Read(IReadOnlyList<string> lines)
    {
        var summary = lines.TakeWhile(line => !line.StartsWith(GroupMark, StringComparison.Ordinal));
        var groups = new List<ReleaseNotesGroup>();
        foreach (var line in lines)
        {
            if (line.StartsWith(GroupMark, StringComparison.Ordinal)) groups.Add(new ReleaseNotesGroup(line[GroupMark.Length..], []));
            else if (line.StartsWith(ItemMark, StringComparison.Ordinal) && groups.Count > 0) groups[^1] = Add(groups[^1], line[ItemMark.Length..]);
        }
        return new ReleaseNotes(string.Join(' ', summary), groups);
    }

    private static ReleaseNotesGroup Add(ReleaseNotesGroup group, string item) => group with { Items = [.. group.Items, item] };
}
