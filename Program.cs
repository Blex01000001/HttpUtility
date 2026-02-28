using HttpUtility.Models.DTOs;
using HttpUtility.Service;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Json; 
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO; 
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace HttpUtility
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            IConfiguration configuration = builder.Build();

            string accessToken = configuration["YouTubeApi:AccessToken"];

            HttpClient httpClient = new HttpClient();
            IYouTubeService youTubeService = new YouTubeApiService(httpClient, accessToken);


            //// 查詢影片/頻道
            //var parameters = new Dictionary<string, string>
            //{
            //    { "part", "snippet" },
            //    { "q", "2330" },
            //    { "type", "channel" },
            //    { "maxResults", "25" }
            //};
            //var result = await youTubeService.GetAsync<VideoResponse>("search", parameters);

            //// 查詢某一部影片的資訊
            //var parameters = new Dictionary<string, string>
            //{
            //    { "part", "snippet,statistics,contentDetails" },
            //    { "id", "rTRogkQH1Gc" }
            //};
            //var result = await youTubeService.GetAsync<VideoListResponse>("videos", parameters);

            //// 查詢該影片下的所有頻論
            //var parameters = new Dictionary<string, string>
            //{
            //    { "part", "snippet,replies" },
            //    { "videoId", "Hoixgm4-P4M" }
            //};
            //var result = await youTubeService.GetAsync<CommentThreadListResponse>("commentThreads", parameters);

            //// 查詢該影片中某一個評論的子頻論
            //var parameters = new Dictionary<string, string>
            //{
            //    { "part", "snippet" },
            //    { "parentId", "UgzcBaEoaVe1wd3rzNJ4AaABAg" }
            //};
            //var result = await youTubeService.GetAsync<CommentListResponse>("comments", parameters);

            //// 查詢某一個人的播放清單
            //var parameters = new Dictionary<string, string>
            //{
            //    { "part", "snippet,contentDetails" },
            //    { "channelId", "UC5nwNW4KdC0SzrhF9BXEYOQ" }
            //};
            //var result = await youTubeService.GetAsync<PlaylistListResponse>("playlists", parameters);

            //// 查詢頻道訂閱數
            //var parameters = new Dictionary<string, string>
            //{
            //    { "part", "statistics" },
            //    { "id", "UC5nwNW4KdC0SzrhF9BXEYOQ" }
            //};
            //var result = await youTubeService.GetAsync<ChannelListResponse>("channels", parameters);
            //Console.WriteLine($"查詢成功！ subscriber Count: {result.items[0].statistics.subscriberCount}");

            //// 在某個評論下發表子評論
            //string endpoint = "https://www.googleapis.com/youtube/v3/comments?part=snippet";
            //var commentBody = new CommentRequest
            //{
            //    snippet = new CommentSnippet
            //    {
            //        parentId = "UgzcBaEoaVe1wd3rzNJ4AaABAg",
            //        textOriginal = "nice~~~!"
            //    }
            //};
            //var postResult = await youTubeService.PostAsync<CommentResponse, CommentRequest>(endpoint, commentBody, accessToken);
            //Console.WriteLine($"留言成功！留言 ID: {postResult.id}");

            //// 對某一部影片 按讚/倒讚
            //string endpoint = "https://www.googleapis.com/youtube/v3/videos/rate?id=rTRogkQH1Gc&rating=dislike";
            //await youTubeService.PostAsync(endpoint, accessToken);
            //Console.WriteLine("成功為影片按讚！");

            //// 創建播放清單
            //string endpoint = "https://www.googleapis.com/youtube/v3/playlists?part=snippet,status";
            //var commentBody = new AddPlaylistRequest
            //{
            //    snippet = new AddPlaylistRequest.Snippet
            //    {
            //        title = "new 6",
            //        description = "new 6"
            //    },
            //    status = new AddPlaylistRequest.Status
            //    {
            //        privacyStatus = "public"
            //    }
            //};
            //var postResult = await youTubeService.PostAsync<AddPlaylistResponse, AddPlaylistRequest>(endpoint, commentBody, accessToken);
            //Console.WriteLine($"創建成功！ ID: {postResult.id}");

            //// 修改評論
            //string updateEndpoint = "https://www.googleapis.com/youtube/v3/comments?part=snippet";

            //var updateBody = new EditCommentRequest
            //{
            //    id = "UgzcBaEoaVe1wd3rzNJ4AaABAg.9_QY0W4wBszAU4oBZFbbXP",
            //    snippet = new EditCommentRequest.Snippet
            //    {
            //        textOriginal = "修改後的內容6"
            //    }
            //};
            //var updateResult = await youTubeService.PutAsync<EditCommentResponse, EditCommentRequest>(updateEndpoint, updateBody, accessToken);
            //Console.WriteLine($"修改成功！新的內容: {updateResult.snippet.textOriginal}");

            //// 刪除評論
            //string commentIdToDelete = "UgzcBaEoaVe1wd3rzNJ4AaABAg.9_QY0W4wBszAU4oTnmhRdC";
            //string deleteEndpoint = $"https://www.googleapis.com/youtube/v3/comments?id={commentIdToDelete}";
            //await youTubeService.DeleteAsync(deleteEndpoint, accessToken);
            //Console.WriteLine("評論已刪除");

            //// 刪除播放清單
            //string playlistId = "PLFQ-9QsIzeWIQm4pwihjEApYJ62n2BJ6h";
            //string endpoint = $"https://www.googleapis.com/youtube/v3/playlists?id={playlistId}";
            //await youTubeService.DeleteAsync(endpoint, accessToken);
            //Console.WriteLine("播放清單已刪除！");

            //// 上傳影片
            string updateEndpoint = "https://www.googleapis.com/upload/youtube/v3/videos?uploadType=resumable&part=snippet,status";

            var updateBody = new UploadVideoRequest
            {
                snippet = new UploadVideoRequest.Snippet
                {
                    title = "test title",
                    description = "description",
                    categoryId = "22"
                },
                status = new UploadVideoRequest.Status
                {
                    privacyStatus = "private"
                }
            };
            var updateResult = await youTubeService.PutAsync<EditCommentResponse, EditCommentRequest>(updateEndpoint, updateBody, accessToken);
            Console.WriteLine($"修改成功！新的內容: {updateResult.snippet.textOriginal}");




            //for (int i = 0; i < result.items.Length; i++)
            //{
            //    Console.WriteLine($"NO. {i + 1}: {result.items[i]}\n");
            //}

            Console.ReadKey();
        }
    }
}
