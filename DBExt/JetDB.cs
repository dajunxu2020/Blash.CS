using System.ComponentModel;
using Dao = Microsoft.Office.Interop.Access.Dao;

namespace DBExt
{

    public class JetDB
    {
        internal Dao.DBEngine daoEngine = new Dao.DBEngine();

        private Dao.Database openDaoDatabase(string DbPath)
        {
            return daoEngine.Workspaces[0].OpenDatabase(DbPath);
        }


        // ############################################################################
        // Module Description:
        // This class provides some helpers for DAO objects
        // Remarks:
        // 1) The class "Instancing" property is set to GobalMutiluse (VB6)
        // i.e. All functions can be referenced globally without creating obj
        // Dependencies:
        // g_Tracer, g_MsgBox, DAO
        // Revisions:
        // JUN. 17, 2004 Dajun Xu (dajun_xu@yahoo.com)
        // ############################################################################

        // ############################################################################
        // #
        // # Public Functions thru COM Interface
        // #
        // ############################################################################

        // ****************************************************************************
        // Purpose:
        // This routine tests a table definition to ensure it is a linked table, and
        // then removes the table definition and replaces it using the supplied
        // connect string.
        // Return:
        // None
        // Parameters:
        // Database[in]  - DAO.Database object where the table sits
        // TableName[in] - The name of table to check
        // ConnectStr[in]- Connection string
        // Remarks:
        // History:
        // 02-25-2002 WPS
        // ****************************************************************************
        public bool LinkTable(string DatabasePath, string TableName, string ConnectStr, string? SourceTableName)
        {
            Dao.Database Db;
            Dao.TableDef Td;

            Db = openDaoDatabase(DatabasePath);
            if (Db is null)
            {
                return false;
            }

            if (string.IsNullOrEmpty(SourceTableName))
            {
                SourceTableName = TableName;
            }

            bool createTable = true;

            try
            {
                // Test that table is a linked table
                Td = Db.TableDefs[TableName];
                if (Td.Connect != "")
                {
                    if (Td.SourceTableName == SourceTableName)
                    {
                        createTable = false;
                        Td.Connect = ConnectStr;
                        Td.RefreshLink();
                        Db.Close();
                        return true;
                    }
                    // Td.SourceTableName = SourceTableName
                    Db.TableDefs.Delete(TableName);
                }
            }
            catch
            {
            }

            if (createTable)
            {
                // create the tabledef
                Td = Db.CreateTableDef(TableName);
                Td.Connect = ConnectStr;
                Td.SourceTableName = SourceTableName;
                // define the table def
                Db.TableDefs.Append(Td);
                // clean things up
                Db.Close();
                //Td = default;
                return true;
            }

            return false;

        }

        // ****************************************************************************
        // Purpose:
        // rename a table in a database
        // Return:
        // none
        // Parameters:
        // DatabasePath[in] - the path to database file
        // OldName [in] - the table name to rename (case insensitve)
        // NewName [in] - the new table name (case insensitve)
        // History:
        // 02-25-2002 Dajun Xu
        // ****************************************************************************
        public void RenameTable(string DatabasePath, string OldName, string NewName)
        {

            Dao.Database Db = openDaoDatabase(DatabasePath);
            if (Db is null)
            {
                return;
            }

            // Test that table is a linked table
            try
            {
                Dao.TableDef Td = Db.TableDefs[OldName];
                Td.Name = NewName;
            }
            catch
            {
                //Td = default;
            }
            Db.Close();
        }

        // ****************************************************************************
        // Purpose:
        // check if a table name is in the database
        // Return:
        // yes - if there is, no - none
        // Parameters:
        // TableName[in] - the table name to query (case insensitve)
        // Db - DAO.Database object where the table sits
        // History:
        // 02-25-2002 Dajun Xu
        // ****************************************************************************
        public bool IsTableInDb(string DatabasePath, string TableName)
        {

            Dao.Database Db;

            Db = openDaoDatabase(DatabasePath);
            if (Db is null)
            {
                return false;
            }

            TableName = TableName.Trim().ToUpper();

            foreach (Dao.TableDef Td in Db.TableDefs)
            {
                if (TableName == Td.Name.ToUpper())
                {
                    Db.Close();
                    return true;
                }
            }

            return false;
        }

        // ****************************************************************************
        // Purpose:
        // check if a table name is in the database
        // Return:
        // yes - if there is, no - none
        // Parameters:
        // TableName[in] - the table name to query (case insensitve)
        // Db - DAO.Database object where the table sits
        // History:
        // 02-25-2002 Dajun Xu
        // ****************************************************************************
        public bool DeleteTable(string DatabasePath, string TableName)
        {

            Dao.Database Db;

            Db = openDaoDatabase(DatabasePath);
            if (Db is null)
            {
                return false;
            }

            TableName = TableName.Trim().ToUpper();

            foreach (Dao.TableDef Td in Db.TableDefs)
            {
                if (TableName == Td.Name.ToUpper())
                {
                    Db.TableDefs.Delete(TableName);
                    Db.Close();
                    return true;
                }
            }

            Db.Close();
            return true;
        }

        // ****************************************************************************
        // Purpose:
        // Returns T-SQL create table statement for an Access table
        // Return:
        // yes - if there is, no - none
        // Parameters:
        // TableName[in] - the table name to query (case insensitve)
        // Db - DAO.Database object where the table sits
        // Remarks:
        // May need additional work to handle more field types and unique indices
        // History:
        // 02-25-2002 Dajun Xu
        // ****************************************************************************
        public string GenerateSQL(string DatabasePath, string TableName)
        {

            Dao.Database Db;
            Dao.TableDef Td;

            Db = openDaoDatabase(DatabasePath);
            if (Db is null)
            {
                return string.Empty;
            }

            Dao.Field Fld;
            Dao.Index Idx;
            string Sql;
            string FieldSql;
            string TableSql;

            Td = Db.TableDefs[TableName];

            try
            {
                // Build new
                Sql = "CREATE TABLE [" + TableName + "] (";

                foreach (Dao.Field currentFld in Td.Fields)
                {
                    Fld = currentFld;
                    FieldSql = "\n\t[" + Fld.Name + "] ";
                    switch ((Dao.DataTypeEnum)Fld.Type)
                    {
                        case Dao.DataTypeEnum.dbDate:
                            {
                                FieldSql = FieldSql + "DATETIME";
                                break;
                            }
                        case Dao.DataTypeEnum.dbText:
                            {
                                FieldSql = FieldSql + "TEXT(" + Fld.Size + ")";
                                break;
                            }
                        case Dao.DataTypeEnum.dbMemo:
                            {
                                FieldSql = FieldSql + "LONGTEXT";
                                break;
                            }
                        case Dao.DataTypeEnum.dbBoolean:
                            {
                                FieldSql = FieldSql + "BIT";
                                break;
                            }
                        case Dao.DataTypeEnum.dbInteger:
                            {
                                FieldSql = FieldSql + "SHORT";
                                break;
                            }
                        case Dao.DataTypeEnum.dbLong:
                            {
                                FieldSql = FieldSql + "LONG";
                                break;
                            }
                        case Dao.DataTypeEnum.dbCurrency:
                            {
                                FieldSql = FieldSql + "CURRENCY";
                                break;
                            }
                        case Dao.DataTypeEnum.dbSingle:
                            {
                                FieldSql = FieldSql + "SINGLE";
                                break;
                            }
                        case Dao.DataTypeEnum.dbDouble:
                            {
                                FieldSql = FieldSql + "DOUBLE";
                                break;
                            }
                        case Dao.DataTypeEnum.dbLongBinary:
                            {
                                FieldSql = FieldSql + "LONG";
                                if ((Fld.Attributes & (int)Dao.FieldAttributeEnum.dbAutoIncrField) != 0)
                                {
                                    FieldSql = FieldSql + "COUNTER";
                                }
                                else
                                {
                                    FieldSql = FieldSql + "LONGBINARY";
                                }

                                break;
                            }

                        default:
                            {
                                throw new InvalidEnumArgumentException("Unknown field type creating table " + TableName + "." + Fld.Name);
                            }
                    }

                    if (Fld.Required | (Fld.Attributes & (int)Dao.FieldAttributeEnum.dbAutoIncrField) != 0)
                    {
                        FieldSql = FieldSql + " NOT NULL";
                    }
                    else
                    {
                        FieldSql = FieldSql + " NULL";
                    }
                    Sql = Sql + FieldSql + ",";
                }
                Sql = Sql.TrimEnd(',') + ");\n";

                TableSql = Sql;

                // Primary keys/Indexes
                foreach (Dao.Index currentIdx in Td.Indexes)
                {
                    Idx = currentIdx;
                    Sql = "CREATE ";
                    if (Idx.Primary | Idx.Unique)
                    {
                        Sql = Sql + "UNIQUE ";
                    }
                    Sql = Sql + "INDEX [" + Idx.Name + "] ON [" + TableName + "](";
                    foreach (Dao.Field currentFld1 in Idx.Fields)
                    {
                        Fld = currentFld1;
                        Sql = Sql + "\n\t[" + Fld.Name + "],";
                    }
                    Sql = Sql.TrimEnd(',');
                    if (Idx.Primary)
                    {
                        Sql = Sql + ") WITH PRIMARY;";
                    }
                    else if (Idx.Required)
                    {
                        Sql = Sql + ") WITH DISALLOW NULL;";
                    }
                    else if (Idx.IgnoreNulls)
                    {
                        Sql = Sql + ") WITH IGNORE NULL;";
                    }
                    else
                    {
                        Sql = Sql + ");";
                    }
                    Sql = Sql + "\n";
                }

                TableSql = TableSql + Sql;
                Db.Close();

                return TableSql;
            }

            // TODO: Foreign Keys
            catch
            {
                return string.Empty;
            }
            finally
            {
                //Idx = default;
                //Fld = default;
                //Td = default;
                //Db = default;
                //return string.Empty;
            }
        }

        public bool CompactDatabase(string DbPath, string TargetPath)
        {
            string TmpFile;

            if (!string.IsNullOrEmpty(TargetPath) && (TargetPath.ToLower() != DbPath.ToLower()))
            {
                TmpFile = TargetPath;
            }
            else
            {
                TmpFile = System.IO.Path.GetTempPath();
                TmpFile = System.IO.Path.Combine(TmpFile, "_tempdb_.tmp");
            }

            if (System.IO.File.Exists(TmpFile))
            {
                System.IO.File.Delete(TmpFile);
                if (System.IO.File.Exists(TmpFile))
                {
                    return false;
                }
            }

            int counter = 30;
            while (counter > 0)
            {
                try
                {
                    daoEngine.CompactDatabase(DbPath, TmpFile);
                    break;
                }
                catch
                {
                    counter -= 1;
                    System.Threading.Thread.Sleep(1000);
                }
            }

            if (!string.IsNullOrEmpty(TargetPath))
            {
                return true;
            }

            if (System.IO.File.Exists(TmpFile))
            {
                if (new System.IO.FileInfo(TmpFile).Length > 0)
                {
                    System.IO.File.Delete(DbPath);
                    File.Move(TmpFile, DbPath);
                    return true;
                }
            }

            return false;
        }

        public bool InstallQuery(string DatabasePath, string QueryName, string QuerySQL)
        {

            Dao.Database db;

            db = openDaoDatabase(DatabasePath);
            if (db is null)
            {
                return false;
            }

            Dao.QueryDef qy;
            try
            {
                qy = db.QueryDefs[QueryName];
                db.QueryDefs.Delete(QueryName);
            }
            catch
            {
            }
            qy = db.CreateQueryDef(QueryName, QuerySQL);
            db.Close();
            return true;
        }

        public string GetQuerySQL(string DatabasePath, string QueryName)
        {

            Dao.Database db;
            string sqlText = string.Empty;

            db = openDaoDatabase(DatabasePath);

            Dao.QueryDef qy;
            try
            {
                qy = db.QueryDefs[QueryName];
                sqlText = qy.SQL;
            }
            catch
            {
                sqlText = string.Empty;
            }
            finally
            {
                db.Close();
            }
            return sqlText;
        }



    }
}