using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HttpUtility.Models.DTOs;

namespace HttpUtility.Service
{
    public class SearchService
    {
        private readonly IYouTubeService _apiService;

        public SearchService(IYouTubeService apiService)
        {
            _apiService = apiService;
        }

        public async Task<SearchListResponse> SearchAsync(string query, string type = "video", int maxResults = 25)
        {
            var parameters = new Dictionary<string, string>
            {
                { "part", "snippet" },
                { "q", query },
                { "type", type },
                { "maxResults", maxResults.ToString() }
            };
            return await _apiService.GetAsync<SearchListResponse>("search", parameters);
        }
    }
}
