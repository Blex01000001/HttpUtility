using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace HttpUtility.Service
{
    public class YouTubeApiService : IYouTubeService
    {
        private readonly HttpClient _httpClient;
        private readonly string _token;

        public YouTubeApiService(HttpClient httpClient, string token)
        {
            _httpClient = httpClient;
            _token = token;
            _httpClient.BaseAddress = new Uri("https://www.googleapis.com/youtube/v3/");
        }

        // 統一處理 GET
        public async Task<T> GetAsync<T>(string endpoint, Dictionary<string, string> parameters)
        {
            var queryString = string.Join("&", parameters.Select(p => $"{p.Key}={Uri.EscapeDataString(p.Value)}"));
            var requestUrl = $"{endpoint}?{queryString}";

            _httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);
            var response = await _httpClient.GetAsync(requestUrl);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }

        // 統一處理 POST/PUT
        public async Task<T> PostAsync<T, TBody>(string endpoint, TBody body, string token)
        {
            // 每次請求前設定該次使用的 Bearer Token
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            var response = await _httpClient.PostAsJsonAsync(endpoint, body);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }

        // 針對不需要 Body 且沒有回傳資料的 POST (例如：按讚)
        public async Task PostAsync(string endpoint, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PostAsync(endpoint, null);

            response.EnsureSuccessStatusCode();
        }

        public async Task<T> PutAsync<T, TBody>(string endpoint, TBody body, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.PutAsJsonAsync(endpoint, body);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<T>();
        }
        public async Task DeleteAsync(string endpoint, string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.DeleteAsync(endpoint);

            response.EnsureSuccessStatusCode();
        }
    }
}
