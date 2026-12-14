#if XBOX
using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace osu.Game.Online.API.Requests
{
    public sealed class XboxCursorConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
            => objectType == typeof(Cursor);

        public override object ReadJson(
            JsonReader reader,
            Type objectType,
            object existingValue,
            JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return null;

            var data = JObject.Load(reader);
            var cursor = new Cursor();

            foreach (var property in data.Properties())
                cursor.Properties[property.Name] = property.Value;

            return cursor;
        }

        public override void WriteJson(
            JsonWriter writer,
            object value,
            JsonSerializer serializer)
        {
            if (value is not Cursor cursor)
            {
                writer.WriteNull();
                return;
            }

            writer.WriteStartObject();

            foreach (var property in cursor.Properties)
            {
                writer.WritePropertyName(property.Key);

                if (property.Value == null)
                    writer.WriteNull();
                else
                    property.Value.WriteTo(writer);
            }

            writer.WriteEndObject();
        }
    }
}
#endif
