using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HttpUtility.Service
{
    public interface IYouTubeService
    {
        Task<T> GetAsync<T>(string endpoint, Dictionary<string, string> parameters);
        Task<T> PostAsync<T, TBody>(string endpoint, TBody body, string token);
        Task<HttpResponseMessage> PostAsync<TBody>(string endpoint, TBody body, string token);
        Task<T> PutAsync<T, TBody>(string endpoint, TBody body, string token);
        Task DeleteAsync(string endpoint, string token);
        Task<HttpResponseMessage> PutAsync<TBody>(string endpoint, TBody body, string token);
    }
}
