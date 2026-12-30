using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using SecureDocumentApi.BLL;
using SecureDocumentApi.Models;

namespace SecureDocumentApi.Controllers
{
    public class SecureDocumentController : ApiController
    {
        private const string DocumentsFolder = "SecureDocuments/";
        private readonly ISecureDocumentBLL _bll = new SecureDocumentBLL();

        // POST api/SecureDocument/Upload   (form field: file)
        [HttpPost]
        public async Task<IHttpActionResult> Upload()
        {
            var files = HttpContext.Current.Request.Files;
            if (files.Count == 0 || files[0].ContentLength == 0)
                return BadRequest("Please choose a file.");

            var file = files[0];
            string originalName = Path.GetFileName(file.FileName);

            // A new name for every file, so two uploads called "letter.pdf" cannot overwrite each other.
            string storedName = Guid.NewGuid().ToString("N") + Path.GetExtension(originalName);
            string path = await CloudDocument.PostCloudDocument(file.InputStream, storedName, DocumentsFolder);

            Guid uuid = _bll.SaveDocumentBLL(originalName, path);
            return Ok(new { file_id = uuid });
        }

        // GET api/SecureDocument/Download?file_id={guid}
        [HttpGet]
        public async Task<HttpResponseMessage> Download(Guid file_id)
        {
            var document = _bll.GetDocumentBLL(file_id);
            if (document == null)
                return Request.CreateResponse(HttpStatusCode.NotFound);

            byte[] bytes = await CloudDocument.GetCloudDocument(document.sd_file_path);

            var response = new HttpResponseMessage(HttpStatusCode.OK) { Content = new ByteArrayContent(bytes) };
            response.Content.Headers.ContentType =
                new MediaTypeHeaderValue(MimeMapping.GetMimeMapping(document.sd_file_name));
            response.Content.Headers.ContentDisposition =
                new ContentDispositionHeaderValue("attachment") { FileNameStar = document.sd_file_name };
            return response;
        }
    }
}
