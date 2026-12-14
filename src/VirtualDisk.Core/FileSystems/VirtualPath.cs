namespace Qcow2Explorer.FileSystems;

public static class VirtualPath
{
    public static string Normalize(string path, bool preserveBackslashes = false)
    {
        if (string.IsNullOrWhiteSpace(path) || path == "/")
        {
            return "/";
        }

        return "/" + string.Join('/', Split(path, preserveBackslashes));
    }

    public static string Combine(string directoryPath, string name, bool preserveBackslashes = false)
    {
        var normalizedDirectory = Normalize(directoryPath, preserveBackslashes);
        return normalizedDirectory == "/" ? $"/{name}" : $"{normalizedDirectory}/{name}";
    }

    public static string GetParent(string path, bool preserveBackslashes = false)
    {
        var segments = Split(path, preserveBackslashes);
        return segments.Length <= 1 ? "/" : "/" + string.Join('/', segments[..^1]);
    }

    public static string[] Split(string path, bool preserveBackslashes = false)
    {
        var normalized = preserveBackslashes ? path : path.Replace('\\', '/');
        return normalized.Split('/', StringSplitOptions.RemoveEmptyEntries);
    }
}
