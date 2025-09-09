// Decompiled with JetBrains decompiler
// Type: iExpense.MessageHandlers.HideServerHeaderModule
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System;
using System.Web;

namespace iExpense.MessageHandlers
{
  public sealed class HideServerHeaderModule : IHttpModule
  {
    public void Dispose()
    {
    }

    public void Init(HttpApplication context)
    {
      context.PreSendRequestHeaders += (EventHandler) ((sender, e) => HttpContext.Current.Response.Headers.Remove("Server"));
      context.PreSendRequestHeaders += (EventHandler) ((sender, e) => HttpContext.Current.Response.Headers.Remove("X-SourceFiles"));
      context.PreSendRequestHeaders += (EventHandler) ((sender, e) => HttpContext.Current.Response.Headers.Remove("X-AspNet-Version"));
    }
  }
}
