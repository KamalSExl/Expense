// Decompiled with JetBrains decompiler
// Type: iExpense.MessageHandlers.APIKeyHandler
// Assembly: iExpense, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 2EC0B84A-0C2C-4F00-8015-931E9EAD67BF
// Assembly location: C:\Kamal\WEB API\Production backup\iExpenseAPI\bin\iExpense.dll

using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace iExpense.MessageHandlers
{
  public class APIKeyHandler : DelegatingHandler
  {
        //"2A361FD2-9757-4ED3-AABC-EB09B61B50EE"
        private string IncidentManagementKey = ConfigurationManager.AppSettings["APIKey"].ToString();

    protected override async Task<HttpResponseMessage> SendAsync(
      HttpRequestMessage request,
      CancellationToken cancellationToken)
    {
      bool isValidAPIKey = false;
      IEnumerable<string> lsHeaders;
      bool checkApiKeyExists = request.Headers.TryGetValues("API_KEY", out lsHeaders);
      if (checkApiKeyExists && lsHeaders.FirstOrDefault<string>() == IncidentManagementKey)
        isValidAPIKey = true;
      if (!isValidAPIKey)
        return request.CreateResponse<string>(HttpStatusCode.Forbidden, "Bad API Key");
      HttpResponseMessage response = await base.SendAsync(request, cancellationToken);
      return response;
    }
  }
}
