using Crestron.SimplSharp;
using Directory = Crestron.SimplSharp.CrestronIO.Directory;
using File = Crestron.SimplSharp.CrestronIO.File;

namespace goblin_tools.FileOps
{
    /// <summary>
    /// Provides methods for formatting file paths and checking for file existence.
    /// </summary>
    public static class DirectoryHelper
    {
        /// <summary>
        /// Converts the directory delimiters depending on the underlying platform type.
        /// replaces all backslash (\) characters with the forward slash character (/).
        /// </summary>
        /// <param name="currentPath">The relative or absolute file path to correct.</param>
        /// <returns>The same file path given as an argument but formatted correctly based on the platform.</returns>
        public static string NormalizePath(string currentPath)
        {
            return currentPath.Replace("\\", "/");
        }

        /// <summary>
        /// Returns the directory path to the control systems User folder. string does not include the trailing '/'.
        /// </summary>
        /// <returns>the application directory with '/User' or 'user' appended.</returns>
        public static string GetUserFolder()
        {
            var userFolder = CrestronEnvironment.DevicePlatform ==  eDevicePlatform.Server ? "User" : "user";
            return $"{Directory.GetApplicationRootDirectory()}/{userFolder}";
        }

        /// <summary>
        /// Check to see if a given file exists on the control system.
        /// </summary>
        /// <param name="filepath">The full filepath to check, including file extension.</param>
        /// <returns>true of the file exists, false otherwise.</returns>
        public static bool FileExists(string filepath)
        {
            return File.Exists(filepath);
        }
    }
}