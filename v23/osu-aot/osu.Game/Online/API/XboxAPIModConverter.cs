#if XBOX
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace osu.Game.Online.API
{
    public sealed class XboxAPIModConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
            => objectType == typeof(APIMod);

        public override bool CanWrite => false;

        public override object? ReadJson(
            JsonReader reader,
            Type objectType,
            object? existingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            if (reader.TokenType == JsonToken.String)
                return new APIMod
                {
                    Acronym = (string)reader.Value!
                };

            var obj = JObject.Load(reader);

            var mod = new APIMod
            {
                Acronym = obj.Value<string>("acronym")
                    ?? string.Empty
            };

            if (obj["settings"] is JObject settings)
            {
                mod.Settings =
                    settings.ToObject<Dictionary<string, object>>(
                        serializer)
                    ?? new Dictionary<string, object>();
            }

            return mod;
        }

        public override void WriteJson(
            JsonWriter writer,
            object? value,
            JsonSerializer serializer)
            => throw new NotSupportedException();
    }
}
#endif
