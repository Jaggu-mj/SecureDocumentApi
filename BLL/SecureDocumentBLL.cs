using System;
using SecureDocumentApi.DLL;
using SecureDocumentApi.Models;

namespace SecureDocumentApi.BLL
{
    public class SecureDocumentBLL : ISecureDocumentBLL
    {
        private readonly ISecureDocumentDLL _dll = new SecureDocumentDLL();

        public Guid SaveDocumentBLL(string fileName, string filePath)
        {
            return _dll.SaveDocumentDLL(fileName, filePath);
        }

        public tbl_secure_document GetDocumentBLL(Guid uuid)
        {
            return _dll.GetDocumentDLL(uuid);
        }
    }
}
