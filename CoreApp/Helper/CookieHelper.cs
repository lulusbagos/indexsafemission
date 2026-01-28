using Newtonsoft.Json;
using System.Text.Json;

namespace CoreApp.Helper
{
    public static class CookieHelper
    {
        // Simpan object ke Cookies
        public static void SetObject<T>(HttpResponse response, string key, T value, int expireDays = 1)
        {
            var options = new CookieOptions
            {
                //Expires = DateTimeOffset.UtcNow.AddDays(expireDays),
                Expires = DateTimeOffset.UtcNow.AddDays(expireDays),
                HttpOnly = true,
                IsEssential = true,
                Secure = false // ubah ke true jika pakai HTTPS
            };

            string jsonData = JsonConvert.SerializeObject(value, new JsonSerializerSettings
            {
                Formatting = Formatting.None,
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            });

            response.Cookies.Append(key, jsonData, options);
        }

        // Ambil object dari Cookies
        public static T? GetObject<T>(HttpRequest request, string key)
        {
            if (request.Cookies.TryGetValue(key, out var value))
            {
                return JsonConvert.DeserializeObject<T>(value);
            }
            return default;
        }

        // Hapus Cookies
        public static void Remove(HttpResponse response, string key)
        {
            response.Cookies.Delete(key);
        }
    }
}
