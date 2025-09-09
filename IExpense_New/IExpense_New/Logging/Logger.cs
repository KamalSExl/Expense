// Decompiled with JetBrains decompiler
// Type: iExpense.Logging.Logger
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using iExpense.Models;
using System;
using System.Configuration;
using System.Data;
using System.Data.OracleClient;
using System.IO;
using System.Text;

namespace iExpense.Logging
{
    public class Logger : BaseBR<string>, ILogging
    {
        private new static string PackageName = ConfigurationManager.AppSettings["ERPPackageName"].ToString();
        private static bool IsLogging = ConfigurationManager.AppSettings[nameof(IsLogging)].ToString() == "Y";

        public bool WriteLog(string logMesage)
        {
            if (!Logger.IsLogging)
                return false;
            OracleParameter[] oracleParameterArray = new OracleParameter[3]
            {
        new OracleParameter("P_MESSAGE", (object) logMesage),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
        null
            };
            oracleParameterArray[1].Direction = ParameterDirection.Output;
            oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string)null);
            oracleParameterArray[2].Direction = ParameterDirection.Output;
            Logger.ExecuteLogNonQuery(Logger.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
            return true;
        }

        public bool WriteLog(int priority, string logMesage)
        {
            if (!Logger.IsLogging)
                return false;
            OracleParameter[] oracleParameterArray = new OracleParameter[4]
            {
        new OracleParameter("P_MESSAGE", (object) logMesage),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
        null,
        null
            };
            oracleParameterArray[1].Direction = ParameterDirection.Output;
            oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string)null);
            oracleParameterArray[2].Direction = ParameterDirection.Output;
            oracleParameterArray[3] = new OracleParameter("P_Priority", (object)priority);
            Logger.ExecuteLogNonQuery(Logger.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
            return true;
        }

        public bool WriteLog(int priority, string logMesage, string attribute1)
        {
            if (!Logger.IsLogging)
                return false;
            OracleParameter[] oracleParameterArray = new OracleParameter[4]
            {
        new OracleParameter("P_MESSAGE", (object) logMesage),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
        null,
        null
            };
            oracleParameterArray[1].Direction = ParameterDirection.Output;
            oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string)null);
            oracleParameterArray[2].Direction = ParameterDirection.Output;
            oracleParameterArray[3] = new OracleParameter("P_Priority", (object)priority);
            oracleParameterArray[3] = new OracleParameter("P_Priority", (object)attribute1);
            Logger.ExecuteLogNonQuery(Logger.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
            return true;
        }

        public bool WriteLog(int priority, string logMesage, string attribute1, string attribute2)
        {
            if (!Logger.IsLogging)
                return false;
            OracleParameter[] oracleParameterArray = new OracleParameter[5]
            {
        new OracleParameter("P_MESSAGE", (object) logMesage),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
        null,
        null,
        null
            };
            oracleParameterArray[1].Direction = ParameterDirection.Output;
            oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string)null);
            oracleParameterArray[2].Direction = ParameterDirection.Output;
            oracleParameterArray[3] = new OracleParameter("P_Attribute1", (object)attribute1);
            oracleParameterArray[4] = new OracleParameter("P_Attribute2", (object)attribute2);
            Logger.ExecuteLogNonQuery(Logger.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
            return true;
        }

        public bool WriteLog(
          int priority,
          string logMesage,
          string attribute1,
          string attribute2,
          string attribute3)
        {
            if (!Logger.IsLogging)
                return false;
            OracleParameter[] oracleParameterArray = new OracleParameter[6]
            {
        new OracleParameter("P_MESSAGE", (object) logMesage),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
        null,
        null,
        null,
        null
            };
            oracleParameterArray[1].Direction = ParameterDirection.Output;
            oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string)null);
            oracleParameterArray[2].Direction = ParameterDirection.Output;
            oracleParameterArray[3] = new OracleParameter("P_Attribute1", (object)attribute1);
            oracleParameterArray[4] = new OracleParameter("P_Attribute2", (object)attribute2);
            oracleParameterArray[5] = new OracleParameter("P_Attribute3", (object)attribute3);
            Logger.ExecuteLogNonQuery(Logger.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
            return true;
        }

        public bool LogException(string msg)
        {
            if (!Logger.IsLogging)
                return false;
            OracleParameter[] oracleParameterArray = new OracleParameter[3]
            {
        new OracleParameter("P_MESSAGE", (object) msg),
        new OracleParameter("P_STATUS", OracleType.NVarChar, 500, (string) null),
        null
            };
            oracleParameterArray[1].Direction = ParameterDirection.Output;
            oracleParameterArray[2] = new OracleParameter("P_ERROR_MSG", OracleType.NVarChar, 500, (string)null);
            oracleParameterArray[2].Direction = ParameterDirection.Output;
            Logger.ExecuteLogNonQuery(Logger.PackageName + ".EXL_IEXPENSE_LOG", oracleParameterArray);
            return true;
        }

        private static void ExecuteLogNonQuery(
          string commandText,
          params OracleParameter[] commandParameters)
        {
            OrcaleExecutionStatusDetailsModel statusDetailsModel = new OrcaleExecutionStatusDetailsModel();
            using (OracleConnection connection = new OracleConnection(ConfigurationManager.ConnectionStrings["ConnectioniExpnse"].ConnectionString.ToString()))
            {
                using (OracleCommand command = new OracleCommand(commandText, connection))
                {
                    connection.Open();
                    BaseBR<string>.AttachParameters(command, commandParameters);
                    command.CommandTimeout = 100000000;
                    command.CommandType = CommandType.StoredProcedure;
                    command.Transaction = connection.BeginTransaction();
                    command.ExecuteNonQuery();
                    statusDetailsModel.P_STATUS = command.Parameters["P_STATUS"].Value.ToString();
                    statusDetailsModel.P_ERROR_MSG = command.Parameters["P_ERROR_MSG"].Value.ToString();
                    command.Parameters.Clear();
                    command.Dispose();
                }
            }
        }
        public void ManageDateLog(string msg)
        {
            StringBuilder err = new StringBuilder();
            err.Append("------------------------------------------------------------------");
            err.Append("----------------------------------------------------------\n");
            err.Append(DateTime.Now.ToString() + ": \n"+msg);

            StreamWriter sw = null;
            sw = new StreamWriter(AppDomain.CurrentDomain.BaseDirectory + "\\LogFunctionLog.txt", true);
            sw.WriteLine(err.ToString());
            sw.Flush();
            sw.Close();
        }
    }
}