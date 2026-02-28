using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HttpUtility.Service
{
    public interface IYouTubeService
    {
        Task<T> GetAsync<T>(string endpoint, Dictionary<string, string> parameters);
        Task<T> PostAsync<T, TBody>(string endpoint, TBody body, string token);
        Task PostAsync(string endpoint, string token);
        Task<T> PutAsync<T, TBody>(string endpoint, TBody body, string token);
        Task DeleteAsync(string endpoint, string token);
    }
}
