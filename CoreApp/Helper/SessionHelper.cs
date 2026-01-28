using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace CoreApp.Helper
{
    public class SessionHelper
    {
        // Menyimpan objek dalam session
        public static void SetObjectAsJson(ISession session, string key, object value)
        {
            session.SetString(key, JsonConvert.SerializeObject(value));
        }

        // Mengambil objek dari session
        public static T GetObjectFromJson<T>(ISession session, string key)
        {
            var value = session.GetString(key);
            return value == null ? default : JsonConvert.DeserializeObject<T>(value);
        }
    }
}
