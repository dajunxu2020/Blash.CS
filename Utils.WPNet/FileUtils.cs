using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace WPSNET.Utils
{
    public static class FileUtils
    {
        [DllImport("mpr.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern int WNetGetConnection(
            string localName,            // e.g. "Z:"
            StringBuilder remoteName,    // output buffer
            ref int length               // in/out: capacity on entry, required length on exit
            );

        private const int ERROR_MORE_DATA = 234;
        private const int NO_ERROR = 0;

        [DllImport("mpr.dll", EntryPoint = "WNetGetConnectionA")]
        private static extern int WNetGetConnection(string lpszLocalName, string lpszRemoteName, ref int cbRemoteName);

        public static string GetUNCPath(string FilePath)
        {

            if (FilePath.StartsWith(@"\\"))
                return FilePath;

            string DriveLetter = FilePath.Substring(0, 3).ToLower();

            DriveInfo[] allDrives = DriveInfo.GetDrives();
            foreach (var d in allDrives)
            {
                if (d.Name.ToLower() == DriveLetter && d.DriveType == DriveType.Network)
                {
                    string arglpszLocalName = FilePath.Substring(0, 2);
                    string UNCName = new string(' ', 256);
                    int argcbRemoteName = UNCName.Length;
                    StringBuilder sb = new StringBuilder();
                    if (0 == WNetGetConnection(arglpszLocalName, UNCName, ref argcbRemoteName))
                    {
                        UNCName = UNCName.Trim();
                        for (int i = 0; i < UNCName.Length; i++)
                        {
                            if (UNCName[i] == 0)
                            {
                                break;
                            }
                            sb.Append(UNCName[i]);
                        }
                        sb.Append(FilePath.Substring(2));
                        return sb.ToString();
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }
            return string.Empty;
        }

        public static string ToUncPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentNullException(nameof(path));

            // Already UNC?
            if (path.StartsWith(@"\\"))
                return path;

            // Check pattern "X:\"
            if (path.Length >= 2 && path[1] == ':')
            {
                string drive = path.Substring(0, 2); // e.g. "Z:"
                int capacity = 512;
                var sb = new StringBuilder(capacity);
                int size = sb.Capacity;

                int error = WNetGetConnection(drive, sb, ref size);
                if (error == NO_ERROR)
                {
                    string remote = sb.ToString(); // \\server\share
                                                   // combine remote with rest of path (skip drive letter)
                    string remainder = path.Length > 2 ? path.Substring(2) : string.Empty; // e.g. "\folder\file"
                                                                                           // Ensure remote doesn't end with slash
                    remote = remote.TrimEnd('\\', '/');
                    // Normalize remainder
                    remainder = remainder.Replace('/', '\\').TrimStart('\\');
                    return string.IsNullOrEmpty(remainder) ? remote : (remote + "\\" + remainder);
                }
                // If ERROR_MORE_DATA or other errors, optionally retry or fall through to return original
            }
            return path;
        }

        public static bool CompareFiles(string FileFullPath1, string FileFullPath2)
        {
            if (!File.Exists(FileFullPath1) || !File.Exists(FileFullPath1))
            {
                return false;
            }

            FileInfo fi1 = new FileInfo(FileFullPath1);
            FileInfo fi2 = new FileInfo(FileFullPath2);
            if (fi1.Length == fi2.Length && fi1.LastWriteTime == fi2.LastWriteTime)
            {
                return true;
            }
            else if (fi1.Length != fi2.Length)
            {
                return false;
            }

            //var objMD5 = new MD5CryptoServiceProvider();
            var objMD5 = MD5.Create();
            var objEncoding = new System.Text.ASCIIEncoding();

            FileStream objFS = new FileStream(FileFullPath1, FileMode.Open);
            StreamReader objReader = new StreamReader(objFS);
            byte[] aFile1 = objEncoding.GetBytes(objReader.ReadToEnd());
            string strContents1 = objEncoding.GetString(objMD5.ComputeHash(aFile1));
            objReader.Close();
            objFS.Close();

            objFS = new FileStream(FileFullPath2, FileMode.Open);
            objReader = new StreamReader(objFS);
            byte[] aFile2 = objEncoding.GetBytes(objReader.ReadToEnd());
            string strContents2 = objEncoding.GetString(objMD5.ComputeHash(aFile2));

            objReader.Close();
            objFS.Close();
            return strContents1 == strContents2;
        }

        public static bool CompareFiles(FileInfo fi1, FileInfo fi2)
        {
            if (fi1.Length != fi2.Length)
            {
                return false;
            }
            if (fi1.Length == 0L || Math.Abs((fi1.LastWriteTime - fi2.LastWriteTime).TotalSeconds) < 2d)
            {
                return true;
            }
            return File.ReadAllBytes(fi1.FullName).SequenceEqual(File.ReadAllBytes(fi2.FullName));
        }

        public static bool CompareFiles2(string fp1, string fp2)
        {
            var fi1 = new FileInfo(fp1);
            var fi2 = new FileInfo(fp2);
            return CompareFiles(fi1, fi2);
        }

        public static bool IsFileInUse(string fileName)
        {
            if (!File.Exists(fileName))
                return false;

            try
            {
                using (new FileStream(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
                return false;
            }
            catch (IOException)
            {
                return true;
            }
        }


        public static void OpenFileExplorer(string filePath)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = filePath,
                UseShellExecute = true,
                Verb = "open"
            });
        }

        public static void OpenFileWithDefaultApp(string filePath)
        {
            ProcessStartInfo psi = new ProcessStartInfo(filePath);
            psi.UseShellExecute = true;
            System.Diagnostics.Process.Start(psi);
        }

        public static void OpenFileInNotepad(string filePath)
        {
            var startInfo = new ProcessStartInfo("notepad.exe", filePath);
            Process.Start(startInfo);
        }

        public static string CopyFileToDirectory(string FilePath, string toDirectory, string NewFileName)
        {

            if (string.IsNullOrEmpty(NewFileName))
                throw new ArgumentException("Invalid file name");

            string newFilePath = Path.Combine(toDirectory, NewFileName);
            if (File.Exists(newFilePath))
            {
                if (FileUtils.CompareFiles2(FilePath, newFilePath))
                {
                    return newFilePath;
                }
            }

            try
            {
                File.Copy(FilePath, newFilePath, true);
                if (!FileUtils.CompareFiles2(FilePath, newFilePath))
                {
                    File.Delete(newFilePath);
                    throw new IOException($"File is corrupted in transmission. Please try this again. {FilePath}");
                }
                return newFilePath;
            }
            catch
            {
                throw;
            }
        }

        public static void CopyFileExpress(string sourceFilePath, string destinationFilePath)
        {
            if (File.Exists(destinationFilePath))
            {
                if (!FileUtils.CompareFiles2(sourceFilePath, destinationFilePath))
                {
                    File.Copy(sourceFilePath, destinationFilePath, true);
                }
            }
        }


        public static bool IsDirectoryEmpty(string path)
        {
            return !Directory.EnumerateFileSystemEntries(path).Any();
        }

      

        public static void DeleteFiles(string filePath, string pattern)
        {
            foreach (var file in Directory.GetFiles(filePath, pattern))
            {
                try
                {
                    File.Delete(file);
                }
                catch { }
            }
        }
         
        public static void DeleteFileSilent(string filePath)
        {
            if (File.Exists(filePath))
            {
                try { File.Delete(filePath); }
                catch { }
            }
        }
         
        public static void DeleteDirectorySilent(string directoryName)
        {
            if (Directory.Exists(directoryName))
            {
                try { Directory.Delete(directoryName, true); }
                catch { }
            }
        } 

        public static void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
         

    }
}
