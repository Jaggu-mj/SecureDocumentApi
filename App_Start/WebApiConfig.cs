using System.Web.Http;

namespace SecureDocumentApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            config.Routes.MapHttpRoute("DefaultApi", "api/{controller}/{action}");
            config.Formatters.Remove(config.Formatters.XmlFormatter); // always return JSON
        }
    }
}
