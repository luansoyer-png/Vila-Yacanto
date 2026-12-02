#if ANDROID
using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace System.Web.Script.Serialization
{
    /// <summary>
    /// Drop-in System.Text.Json replacement for .NET Framework's JavaScriptSerializer on Android.
    /// Keeps CraftingSystem.cs and SaveManager.cs 100% compatible with existing JSON saves & recipes.json!
    /// </summary>
    public class JavaScriptSerializer
    {
        public int MaxJsonLength { get; set; }

        private static readonly JsonSerializerOptions Opts = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            IncludeFields = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString | JsonNumberHandling.AllowNamedFloatingPointLiterals,
            DefaultIgnoreCondition = JsonIgnoreCondition.Never,
            WriteIndented = false
        };

        public string Serialize(object obj)
        {
            if (obj == null) return "null";
            return JsonSerializer.Serialize(obj, obj.GetType(), Opts);
        }

        public T Deserialize<T>(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return default(T);
            return JsonSerializer.Deserialize<T>(input, Opts);
        }
    }
}
#endif
