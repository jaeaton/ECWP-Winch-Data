namespace ViewModels
{
    /// <summary>
    /// Where the program keeps its own files. The program's folder can't be written once it is
    /// installed (Program Files, a signed macOS .app, /usr or /opt on Linux), so settings and the
    /// crash log go in the user's application data folder:
    /// Windows %LOCALAPPDATA%\ECWP Winch Data, macOS ~/Library/Application Support/ECWP Winch Data,
    /// Linux ~/.local/share/ECWP Winch Data.
    /// </summary>
    public static class AppPaths
    {
        private const string FolderName = "ECWP Winch Data";

        /// <summary>The folder for the program's settings and crash log, created if missing.</summary>
        public static string DataDirectory
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData,
                                              Environment.SpecialFolderOption.Create),
                    FolderName);
                Directory.CreateDirectory(dir);
                return dir;
            }
        }

        /// <summary>
        /// The path of one of the program's settings files. A file left in the program's folder
        /// by an earlier version is copied here the first time, so existing settings carry over.
        /// </summary>
        public static string SettingsFile(string fileName)
        {
            string path = Path.Combine(DataDirectory, fileName);
            string legacy = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, fileName);
            try
            {
                if (!File.Exists(path) && File.Exists(legacy))
                {
                    File.Copy(legacy, path);
                }
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            return path;
        }

        /// <summary>
        /// The folder winch logs go in when none has been chosen: the user's Documents folder
        /// (their home folder on Linux without one), created if missing.
        /// </summary>
        public static string DefaultLogDirectory
        {
            get
            {
                string dir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments,
                                              Environment.SpecialFolderOption.Create),
                    FolderName);
                Directory.CreateDirectory(dir);
                return dir;
            }
        }
    }
}
