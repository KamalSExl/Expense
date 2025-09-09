// Decompiled with JetBrains decompiler
// Type: iExpense.Logging.ILogging
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

namespace iExpense.Logging
{
  internal interface ILogging
  {
    bool WriteLog(string logMesage);

    bool WriteLog(int priority, string logMesage);

    bool WriteLog(int priority, string logMesage, string attribute1);

    bool WriteLog(int priority, string logMesage, string attribute1, string attribute2);

    bool WriteLog(
      int priority,
      string logMesage,
      string attribute1,
      string attribute2,
      string attribute3);

    bool LogException(string Exception);
        void ManageDateLog(string msg);
  }
}
