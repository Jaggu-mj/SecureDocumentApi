using System;
using SecureDocumentApi.Models;

namespace SecureDocumentApi.BLL
{
    public interface ISecureDocumentBLL
    {
        Guid SaveDocumentBLL(string fileName, string filePath);
        tbl_secure_document GetDocumentBLL(Guid uuid);
    }
}
