# Secure Document API

Uploads and downloads documents without showing the real file path. The client only sees a GUID.

    Before: /Download?filepath=Documents/letter.pdf   (caller can change the path)
    Now:    /Download?file_id=3f2b8c1e-5d0a-4a57-9c55-0d8f1f1f7a10

- **Upload:** the file goes to Scality. The path and a new GUID are saved in `tbl_secure_document`. Only the GUID is returned.
- **Download:** the server finds the path from the GUID and reads the file from Scality.

## Run

1. Open `SecureDocumentApi.csproj` in Visual Studio 2022.
2. In `Web.config`, fill in the four `doc_...` Scality settings.
3. Press F5. The database is created in LocalDB on first use.

The site has no home page, so call the API from Postman or curl:

    curl -F "file=@letter.pdf" http://localhost:5086/api/SecureDocument/Upload
    curl -OJ "http://localhost:5086/api/SecureDocument/Download?file_id={guid}"

In Postman, choose Body > form-data, add a key named `file` and set its type to File.

## Scality service

| Call | Form fields | Response used |
|---|---|---|
| `POST api/upload-document` | `bucket_name`, `document`, `folder_path`, `file_name` | `status`, `content.path` |
| `POST api/retrieve-path` | `bucket_name`, `file_name` | `status`, `content.base64` |

Both use Basic authentication.

## Note

There is no login in this sample. Anyone who has a GUID can download that file, so add login and permission checks before real use.
