using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace FIM.MessageHandlers
{
    public class APIKeyHandler : DelegatingHandler
    {
        //set a default API key 
        private const string IncidentManagementKey = "64C68A43-E315-49AA-8F60-E9A46590648F";
        // {64C68A43-E315-49AA-8F60-E9A46590648F}
        //DEFINE_GUID(<<name>>, 
        //0x64c68a43, 0xe315, 0x49aa, 0x8f, 0x60, 0xe9, 0xa4, 0x65, 0x90, 0x64, 0x8f);

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            bool isValidAPIKey = false;
            IEnumerable<string> lsHeaders;
            //Validate that the api key exists

            var checkApiKeyExists = request.Headers.TryGetValues("API_KEY", out lsHeaders);

            if (checkApiKeyExists)
            {
                if (lsHeaders.FirstOrDefault().Equals(IncidentManagementKey))
                {
                    isValidAPIKey = true;
                }
            }

            // If the key is not valid, return an http status code.
            if (!isValidAPIKey)
                return request.CreateResponse(HttpStatusCode.Forbidden, "Bad API Key");

            //Allow the request to process further down the pipeline
            var response = await base.SendAsync(request, cancellationToken);

            //Return the response back up the chain
            return response;
        }
    }

}