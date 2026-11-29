using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMapMarkTypeJsonConverter : JsonConverter<EMapMarkType>
{
	public override EMapMarkType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMapMarkType.Custom;
		}
		return EMapMarkTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMapMarkType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
