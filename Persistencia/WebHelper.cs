using System;
using System.Net.Http;
using System.Text;

namespace Persistencia
{
    public static class WebHelper
    {
        private static readonly HttpClient httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://uba-cai.onrender.com/")
        };

        public static HttpResponseMessage Post(string recurso, string json)
        {
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return httpClient.PostAsync(recurso, content).Result;
        }

        public static HttpResponseMessage Get(string recurso)
        {
            return httpClient.GetAsync(recurso).Result;
        }

        public static HttpResponseMessage Put(string recurso, string json)
        {
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            return httpClient.PutAsync(recurso, content).Result;
        }

        public static HttpResponseMessage Delete(string recurso)
        {
            return httpClient.DeleteAsync(recurso).Result;
        }
    }
}
