namespace Winsock
{

    /// <summary>
    /// A class that wraps a file allowing you to serialize it for transport.
    /// </summary>
    [Serializable()]
    public class WinsockFileData
    {

        #region  Private Members 

        private byte[] _fileData; // Stores the file data
        private string _fileName; // Stores the file name

        #endregion

        #region  Constructor 

        /// <summary>
        /// Initializes a new instance of the WinsockFileData class.
        /// </summary>
        public WinsockFileData()
        {
            _fileData = null;
            _fileName = null;
        }

        #endregion

        #region  Properties 

        /// <summary>
        /// Gets or sets the name of the file.
        /// </summary>
        public string FileName
        {
            get
            {
                return _fileName;
            }
            set
            {
                _fileName = value;
            }
        }

        /// <summary>
        /// Gets or sets the contents of the file.
        /// </summary>
        public byte[] FileData
        {
            get
            {
                return _fileData;
            }
            set
            {
                _fileData = value;
            }
        }

        #endregion

        #region  Methods 

        /// <summary>
        /// Saves the file to the specified path.
        /// </summary>
        /// <param name="save_path">The full path of the file to save to.</param>
        /// <param name="append">Whether you want to append the data to the end of an existing file or not.</param>
        public void SaveFile(string save_path, bool append = false)
        {
            File.WriteAllBytes(save_path, _fileData);
        }

        /// <summary>
        /// Reads a file into the WinsockFileData class.
        /// </summary>
        /// <param name="file_path">The full path of the file you want to read.</param>
        public bool ReadFile(string file_path)
        {
            var fi = new FileInfo(file_path);
            if (fi.Exists)
            {
                _fileData = new byte[1];
                _fileName = fi.Name;
                // _fileData = My.Computer.FileSystem.ReadAllBytes(fi.FullName)
                _fileData = File.ReadAllBytes(fi.FullName);
            }
            else
            {
                return false;
            }
            return true;
        }

        #endregion

    }
}