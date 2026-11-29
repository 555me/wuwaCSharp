using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EShowUiTypeJsonConverter : JsonConverter<EShowUiType>
{
	public override EShowUiType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EShowUiType.All;
		}
		return EShowUiTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EShowUiType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
