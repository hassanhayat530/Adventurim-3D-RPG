using Godot;

public static class ApiKeyStore
{
    private const string FilePath = "user://api.cfg";
    private const string Section = "apiKey";

    // Binds the file to this machine. This is obfuscation, not real security
    private static string Password => "adventurim-" + OS.GetUniqueId();

    public static string Load()
    {
        var cfg = new ConfigFile();
        if (cfg.LoadEncryptedPass(FilePath, Password) != Error.Ok)
            return null;
        string key = cfg.GetValue(Section, "key", "").AsString();
        return string.IsNullOrEmpty(key) ? null : key;
    }

    public static Error Save(string key)
    {
        var cfg = new ConfigFile();
        cfg.SetValue(Section, "key", key);
        return cfg.SaveEncryptedPass(FilePath, Password);
    }

    public static void Clear()
    {
        DirAccess.RemoveAbsolute(ProjectSettings.GlobalizePath(FilePath));
    }
}