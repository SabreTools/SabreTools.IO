using System;
#if NETCOREAPP3_1 || NETSTANDARD
using System.Runtime.InteropServices;
#endif

namespace SabreTools.IO
{
    /// <summary>
    /// Helpers for the system environment
    /// </summary>
    public static class SystemEnvironment
    {
        #region Operating System

        /// <summary>
        /// Determine if the current system is MacOS
        /// </summary>
        public static bool IsLinux
        {
            get
            {
#if NETFRAMEWORK
                // .NET Framework can never be Linux
                return false;
#elif NETCOREAPP3_1 || NETSTANDARD
                return RuntimeInformation.IsOSPlatform(OSPlatform.Linux);
#else
                return OperatingSystem.IsLinux();
#endif
            }
        }

        /// <summary>
        /// Determine if the current system is MacOS
        /// </summary>
        public static bool IsMacOS
        {
            get
            {
#if NETFRAMEWORK
                // .NET Framework can never be MacOS
                return false;
#elif NETCOREAPP3_1 || NETSTANDARD
                return RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
#else
                return OperatingSystem.IsMacOS();
#endif
            }
        }

        /// <summary>
        /// Determine if the current system is Windows
        /// </summary>
        public static bool IsWindows
        {
            get
            {
#if NETFRAMEWORK
                // .NET Framework is always Windows
                return true;
#elif NETCOREAPP3_1 || NETSTANDARD
                return RuntimeInformation.IsOSPlatform(OSPlatform.Windows);
#else
                return OperatingSystem.IsWindows();
#endif
            }
        }

        #endregion

        #region Paths

        /// <summary>
        /// Get the appdata directory
        /// </summary>
        public static string AppDataDirectory
        {
            get
            {
#if NET20 || NET35
                return Environment.ExpandEnvironmentVariables("%APPDATA%");
#else
                return Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
#endif
            }
        }

        /// <summary>
        /// Get the home directory for the current user
        /// </summary>
        public static string HomeDirectory
        {
            get
            {
#if NET20 || NET35
                return Environment.ExpandEnvironmentVariables("%HOMEDRIVE%%HOMEPATH%");
#else
                return Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
#endif
            }
        }

        /// <summary>
        /// Get the local appdata directory for the current user
        /// </summary>
        public static string LocalAppDataDirectory
        {
            get
            {
#if NET20 || NET35
                return Environment.ExpandEnvironmentVariables("%LOCALAPPDATA%");
#else
                return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
#endif
            }
        }

        /// <summary>
        /// Get the runtime directory
        /// </summary>
        public static string RuntimeDirectory
        {
            get
            {
#if NET20 || NET35 || NET40 || NET452
                return System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
#else
                return AppContext.BaseDirectory;
#endif
            }
        }

        #endregion
    }
}
