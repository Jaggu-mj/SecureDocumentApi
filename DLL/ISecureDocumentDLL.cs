using System;
using SecureDocumentApi.Models;

namespace SecureDocumentApi.DLL
{
    public interface ISecureDocumentDLL
    {
        Guid SaveDocumentDLL(string fileName, string filePath);
        tbl_secure_document GetDocumentDLL(Guid uuid);
    }
}
