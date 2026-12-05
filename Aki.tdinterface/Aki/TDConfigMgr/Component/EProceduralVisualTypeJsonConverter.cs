using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EProceduralVisualTypeJsonConverter : JsonConverter<EProceduralVisualType>
{
	public override EProceduralVisualType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EProceduralVisualType.LookAt;
		}
		return EProceduralVisualTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EProceduralVisualType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
