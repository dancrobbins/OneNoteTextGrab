using System;
using System.IO;

public static class StartupShortcut
{
    public static void Set(bool enable)
    {
        try
        {
            var startup = Environment.GetFolderPath(Environment.SpecialFolder.Startup);
            var targetDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", "OneNoteTextGrab");
            var exePath = Path.Combine(targetDir, "OneNoteTextGrab.exe");
            var lnkPath = Path.Combine(startup, "OneNoteTextGrab.lnk");

            if (enable)
            {
                if (!Directory.Exists(targetDir)) Directory.CreateDirectory(targetDir);
                // do not move files here; installer should copy them. Create shortcut only if exe exists.
                if (!File.Exists(exePath)) return;
                dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
                var shortcut = shell.CreateShortcut(lnkPath);
                shortcut.TargetPath = exePath;
                shortcut.WorkingDirectory = targetDir;
                shortcut.Save();
            }
            else
            {
                if (File.Exists(lnkPath)) File.Delete(lnkPath);
            }
        }
        catch { }
    }
}
