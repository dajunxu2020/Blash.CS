namespace WPSNET.Common
{

    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.IO;
    using System.Runtime.InteropServices;
    using System.Text;

    [System.Runtime.InteropServices.ProgId("WinINI")]

    public class WinINI
    {
        //############################################################################
        //Module Description:
        //  This is C# class wrapper for Windows INI file
        //Remarks:
        //  Avoid using chars such as \ ; # = in section and key names 
        //Dependencies:
        //  None
        //Revisions:
        //  JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //  OCT. 09, 2017 Dajun Xu (dajun.xu@boeing.com) - Converted to C# from VB
        //############################################################################

        //----------------------------------------------------------------------------
        //Class Internal Variables
        //----------------------------------------------------------------------------
        //INI file path
        private string _iniPath = string.Empty;
        //Section name of last call to Set/GetVal
        private string _section = string.Empty;
        //cached for easy referencing Value property

        public const char Item_Delimiter = ';';

        //----------------------------------------------------------------------------
        //Win32 API declarations
        //----------------------------------------------------------------------------
        [DllImport("KERNEL32.DLL", EntryPoint = "GetPrivateProfileIntA", SetLastError = false, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern int GetPrivateProfileInt(string lpApplicationName, string lpKeyName, int nDefault, string lpFileName);
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileStringA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int GetPrivateProfileString(string lpApplicationName, string lpKeyName, string lpDefault, byte[] lpReturnedString, int nSize, string lpFileName);
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileSectionNamesA", CharSet = CharSet.Ansi, SetLastError = true, ExactSpelling = true)]
        private static extern int GetPrivateProfileSectionNames(byte[] lpReturnedString, int nSize, string lpFileName);
        [DllImport("KERNEL32.DLL", EntryPoint = "WritePrivateProfileStringA", SetLastError = false, CharSet = CharSet.Ansi, ExactSpelling = true, CallingConvention = CallingConvention.StdCall)]
        private static extern int WritePrivateProfileString(string lpApplicationName, string lpKeyName, string lpString, string lpFileName);
        [DllImport("kernel32", EntryPoint = "GetPrivateProfileSectionA", CharSet = CharSet.Ansi)]
        private static extern int GetPrivateProfileSection(string lpApplicationName, byte[] lpReturnedString, int nSize, string lpFileName);
        //############################################################################
        //
        //   Class Constructors
        //
        //############################################################################

        public WinINI()
        {
        }

        public WinINI(string filePath)
        {
            _iniPath = filePath;
        }
        //############################################################################
        //
        //   Class Private Functions
        //
        //############################################################################

        //****************************************************************************
        //Purpose:
        //   Retrieve the value of query key in a section
        //Return:
        //   A string value of key
        //Parameters:
        //   Section[in] - The section name of INI file
        //   ColumnIndex[in]     - The key name of interest
        //Remarks:
        //   1) The section name is cached for subsequent calls to Value property
        //   2) The function allocates buffer size dynamically
        //   3) When the section name is null, it returns a list of all section names
        //      When then key name is null, it returns a list of all keys of section
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        private string getString(string Section, string Key)
        {

            const int Buffer_Size = 64;
            const int Buffer_Delta = 512;

            if (string.IsNullOrEmpty(Section)) Section = string.Empty;
            if (string.IsNullOrEmpty(Key)) Key = string.Empty;

            int bufSize = Buffer_Size;
            int valSize = 0;
            byte[] buf;
            bool tooSmall = false;

            do
            {
                if (tooSmall) bufSize += Buffer_Delta;
                buf = new byte[bufSize];
                valSize = GetPrivateProfileString(Section, Key, string.Empty, buf, bufSize, _iniPath);
                if (string.IsNullOrEmpty(Section) || string.IsNullOrEmpty(Key))
                    tooSmall = (valSize == bufSize - 2);
                else
                    tooSmall = (valSize == bufSize - 1);
            } while (tooSmall);

            StringBuilder sb = new StringBuilder(valSize * 2);

            if (valSize > 0)
            {
                for (int i = 0; i < valSize; i++)
                {
                    if (buf[i] == 0)
                    {
                        sb.Append(Item_Delimiter);
                    }
                    else
                    {
                        sb.Append(Convert.ToChar(buf[i]).ToString());
                    }
                }
                return sb.ToString();
            }
            else
            {
                return string.Empty;
            }

        }

        //****************************************************************************
        //Purpose:
        //   Parse a delimited string to an item list 
        //Return:
        //   A list of string item
        //Parameters:
        //   itemListStr [in] - The string to parse
        //Remarks:
        //   1) This function is used to retrieve list of key names and section names
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        private List<string> parseList(string itemListStr)
        {
            string[] items = itemListStr.Split(new char[1] { Item_Delimiter });

            List<string> itemList = new List<string>();

            foreach (string item in items)
            {
                if (!String.IsNullOrEmpty(item))
                    itemList.Add(item);
            }

            return itemList;
        }

        //############################################################################
        //
        //   Class Public Properties Thru COM Interface
        //
        //############################################################################

        //****************************************************************************
        //Purpose:
        //   Set the INI file path name
        //Return:
        //Parameters:
        //   IniPath[in] - The path name of INI file
        //Remarks:
        //   1) This property must be called first in order to use an INI file
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        public string FilePath
        {
            get { return _iniPath; }
            set
            {
                _iniPath = value;
                _section = "";
            }
        }

        //****************************************************************************
        //Purpose:
        //   Set a key value of an INI file section
        //Return:
        //   None
        //Parameters:
        //   ColumnIndex[in] - ColumnIndex name of interest
        //   Val[in] - Value to set to the key
        //Remarks:
        //   1) The section for the key is assumed to be the section of last call to
        //      SetString or GetString, so this property can only be used after calling
        //      SetString or GetString
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        public string GetString(string Key)
        {
            if (string.IsNullOrEmpty(_section))
            {
                return string.Empty;
            }
            else
            {
                return GetString(_section, Key);
            }
        }

        //############################################################################
        //
        //   Class Public Methods/Functions Thru COM Interface
        //
        //############################################################################

        //****************************************************************************
        //Purpose:
        //   Retrieve the value of query key in a section
        //Return:
        //   A string value of key
        //Parameters:
        //   Section[in] - The section name of INI file
        //   ColumnIndex[in]     - The key name of interest
        //   DefValue [in] - A default value in case of no key or 
        //Remarks:
        //   1) The section name is cached for subsequent calls to Value property
        //   2) The function returns "" if the key/section name invalid
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        public string GetString(string Section, string Key)
        {
            string retVal = getString(Section, Key);
            _section = Section;
            if (string.IsNullOrEmpty(retVal))
            {
                return string.Empty;
            }
            else
            {
                return retVal;
            }
        }

        public T GetValue<T>(string section, string key, T defaultValue)
        {
            string s = GetString(section, key);

            if (string.IsNullOrEmpty(s))
            {
                return defaultValue;
            }
            else
            {
                if (typeof(T).IsEnum)
                {
                    return (T)Enum.Parse(typeof(T), s);
                }
                else
                {
                    return (T)Convert.ChangeType(s, typeof(T));
                }
            }
        }

        public T GetValue<T>(string section, string key)
        {
            string s = GetString(section, key);

            if (string.IsNullOrEmpty(s))
            {
                throw new ArgumentException($"Can't find {section}:{key}");
            }
            else
            {
                if (typeof(T).IsEnum)
                {
                    return (T)(Enum.Parse(typeof(T), s));
                }
                else
                {
                    return (T)Convert.ChangeType(s, typeof(T));
                }
            }
        }


        public int GetInt(string Section, string Key, int defInt)
        {
            string retVal = GetString(Section, Key);
            return int.TryParse(retVal, out int result) ? result : defInt;
        }

        public int GetInt(string Section, string Key)
        {
            string retVal = GetString(Section, Key);
            if (int.TryParse(retVal, out int result)) return result;
            throw new ArgumentException($"Can't find key '{Key}' in section '{Section}'");
        }

        //****************************************************************************
        //Purpose:
        //   Set the value of a key in a section
        //Return:
        //   None
        //Parameters:
        //   Section[in] - The section name of INI file
        //   ColumnIndex[in]     - The key name of interest
        //   Value[in]     - The key value to set
        //Remarks:
        //   1) The section name is cached for subsequent calls to Value property
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        public void SetString(string Section, string Key, string Value)
        {
            WritePrivateProfileString(Section, Key, Value, _iniPath);
            _section = Section;
        }
        public void SetString(string Key, string Value)
        {
            if (string.IsNullOrEmpty(_section))
            {
                return;
            }
            SetString(_section, Key, Value);
        }

        //****************************************************************************
        //Purpose:
        //   Enumerate keys in a section
        //Return:
        //   A list of key name in the query section or an empty list
        //Parameters:
        //   Section[in] - The section name in INI file
        //Remarks:
        //   1) The typical use of this function is in the situation where one wants
        //      to reference key without knowing key names first
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        public List<string> GetKeys(string Section)
        {
            if (string.IsNullOrEmpty(Section))
            {
                throw new ArgumentException($"Invalid section name {Section}!");
            }

            //SetInitialSize variables and establishing enumeration
            string keyNames = getString(Section, string.Empty);

            return parseList(keyNames);
        }

        //****************************************************************************
        //Purpose:
        //   Enumerate section names
        //Return:
        //   A list of section names
        //Parameters:
        //   None
        //Remarks:
        //   1) The typical use of this function is in the situation where one wants
        //      to reference key without knowing key names first
        //Revisions:
        //   JUN. 17, 2004 Dajun Xu (dajun.xu@boeing.com)
        //****************************************************************************
        public List<string> GetSections()
        {
            //GetPrivateProfileSectionNames();
            string sectionNames = getString(string.Empty, string.Empty);

            return parseList(sectionNames);
        }


        // ****************************************************************************
        // Purpose:
        // get all contents of section
        // Return:
        // key=value pairs
        // Parameters:
        // Section[in] - The section name of INI file
        // Remarks:
        // Revisions:
        // Apr. 05, 2016 Dajun Xu (dajun_xu@yahoo.com)
        // ****************************************************************************
        public string GetSectionData(string section)
        {
            const int BUFSZ_INIT = 1024;
            const int BUFSZ_DELTA = 512;

            int BufferSize = BUFSZ_INIT;
            byte[] Buffer;
            bool BufferTooSmall = false;
            int Size = 0;

            do
            {
                if (BufferTooSmall)
                {
                    BufferSize += BUFSZ_DELTA;
                }
                Buffer = new byte[BufferSize];
                Size = GetPrivateProfileSection(section, Buffer, BufferSize, _iniPath);
                BufferTooSmall = (Size == BufferSize - 2);
            }
            while (BufferTooSmall);

            if (Size == 0) return string.Empty;

            string retVal = string.Empty;
            int index = 0;
            int length = 0;

            for (int i = 0; i <= Size; i++)
            {
                if (Buffer[i] == 0)
                {
                    retVal += Encoding.Default.GetString(Buffer, index, length) + '\n';
                    length = 0;
                    index = i + 1;
                }
                else
                {
                    length += 1;
                }
            }
            return retVal.Trim();
        }


        public Dictionary<string, string> GetKeyVals(string Section)
        {
            string data = GetSectionData(Section);
            string[] keyvalpairs = data.Split(new char[] { '\n' });


            var allKeyVals = new Dictionary<string, string>();

            for (int i = 0; i < keyvalpairs.Length; i++)
            {
                string[] keyvals = keyvalpairs[i].Split(new char[] { '=' }, 2);
                if (keyvals.Length == 2)
                {
                    string key = keyvals[0].Trim();
                    string val = keyvals[1].Trim();
                    if (allKeyVals.ContainsKey(key))
                    {
                        allKeyVals[key] += " " + val;
                    }
                    else
                    {
                        allKeyVals.Add(key, val);
                    }
                }
                else
                {
                    Debug.Print("Keyvals Length={0}", keyvals.Length);
                }
            }
            return allKeyVals;
        }

        public void ClearEntries(string section, int afterIndex)
        {
            List<string> keys = this.GetKeys(section);
            foreach (string key in keys)
            {
                int pos = key.IndexOf('.');
                int index = 0;
                if (pos > 0 && int.TryParse(key.Substring(pos + 1), out index))
                {
                    if (index >= afterIndex)
                    {
                        this.SetString(section, key, "");
                    }
                }
            }
        }
        public bool Exists
        {
            get
            {
                return File.Exists(_iniPath);
            }
        }
    }
}
