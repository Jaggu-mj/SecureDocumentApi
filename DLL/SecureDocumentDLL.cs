using System;
using System.Linq;
using SecureDocumentApi.Models;

namespace SecureDocumentApi.DLL
{
    public class SecureDocumentDLL : ISecureDocumentDLL
    {
        public Guid SaveDocumentDLL(string fileName, string filePath)
        {
            using (var db = new DbConnection())
            {
                var document = new tbl_secure_document
                {
                    sd_uuid = Guid.NewGuid(),
                    sd_file_name = fileName,
                    sd_file_path = filePath,
                    sd_is_active = true,
                    sd_created_on = DateTime.Now
                };
                db.tbl_secure_document.Add(document);
                db.SaveChanges();
                return document.sd_uuid;
            }
        }

        public tbl_secure_document GetDocumentDLL(Guid uuid)
        {
            using (var db = new DbConnection())
            {
                return db.tbl_secure_document.FirstOrDefault(x => x.sd_uuid == uuid && x.sd_is_active);
            }
        }
    }
}
