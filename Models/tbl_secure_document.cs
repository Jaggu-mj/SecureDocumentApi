using System;
using System.ComponentModel.DataAnnotations;

namespace SecureDocumentApi.Models
{
    public class tbl_secure_document
    {
        [Key]
        public int sd_id { get; set; }
        public Guid sd_uuid { get; set; }          // sent to the client instead of the path
        [Required]
        public string sd_file_name { get; set; }   // original name, used when downloading
        [Required]
        public string sd_file_path { get; set; }   // real Scality path, never sent to the client
        public bool sd_is_active { get; set; }
        public DateTime sd_created_on { get; set; }
    }
}
