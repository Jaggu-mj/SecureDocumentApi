using System;
using System.Configuration;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

namespace SecureDocumentApi.Models
{
    /// <summary>Uploads documents to, and reads them from, the Scality document service.</summary>
    public static class CloudDocument
    {
        private static readonly HttpClient Client = new HttpClient();

        /// <summary>Uploads a document and returns its Scality path.</summary>
        public static async Task<string> PostCloudDocument(Stream file, string fileName, string folderPath)
        {
            using (var form = new MultipartFormDataContent())
            {
                form.Add(new StringContent(Setting("doc_bucket_name")), "bucket_name");
                form.Add(new StreamContent(file), "document", fileName);
                form.Add(new StringContent(folderPath), "folder_path");
                form.Add(new StringContent(fileName), "file_name");

                var content = await Send("api/upload-document", form);
                return (string)content["path"];
            }
        }

        /// <summary>Reads a document using its Scality path.</summary>
        public static async Task<byte[]> GetCloudDocument(string filePath)
        {
            using (var form = new MultipartFormDataContent())
            {
                form.Add(new StringContent(Setting("doc_bucket_name")), "bucket_name");
                form.Add(new StringContent(filePath.Replace("\\", "/")), "file_name");

                var content = await Send("api/retrieve-path", form);
                return Convert.FromBase64String((string)content["base64"]);
            }
        }

        private static async Task<JObject> Send(string action, HttpContent form)
        {
            using (var request = new HttpRequestMessage(HttpMethod.Post, Setting("doc_upload_url").TrimEnd('/') + "/" + action))
            {
                var login = Setting("doc_upload_username") + ":" + Setting("doc_upload_pwd");
                request.Headers.Authorization = new AuthenticationHeaderValue(
                    "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes(login)));
                request.Content = form;

                using (var response = await Client.SendAsync(request))
                {
                    response.EnsureSuccessStatusCode();
                    var result = JObject.Parse(await response.Content.ReadAsStringAsync());

                    // The service returns "content": [] when it has nothing to return.
                    var content = result["content"] as JObject;
                    if (!(bool)result["status"] || content == null)
                        throw new InvalidOperationException("Scality request failed: " + result["message"]);
                    return content;
                }
            }
        }

        private static string Setting(string key)
        {
            return ConfigurationManager.AppSettings[key];
        }
    }
}
