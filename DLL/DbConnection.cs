using System.Data.Entity;
using SecureDocumentApi.Models;

namespace SecureDocumentApi.DLL
{
    public class DbConnection : DbContext
    {
        public DbConnection() : base("name=Dbconnection") { }

        public DbSet<tbl_secure_document> tbl_secure_document { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tbl_secure_document>().ToTable("tbl_secure_document");
        }
    }
}
