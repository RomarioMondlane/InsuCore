using Newtonsoft.Json;
namespace InsuCore.Shared.Utils
{
    public class JsonUtil
    {
        public static T DeserializeObject<T>(string response)
        {
            return    JsonConvert.DeserializeObject<T>(response);

        }

        public static string Serialize<T>(T obj)
        {
            return JsonConvert.SerializeObject(obj, Formatting.Indented);
        }
    }
}
