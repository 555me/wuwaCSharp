using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class TPlayModeJsonConverter : JsonConverter<TPlayMode>
{
	public override TPlayMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return TPlayMode.direct;
		}
		return TPlayModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, TPlayMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
