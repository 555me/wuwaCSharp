using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EScreenTypeJsonConverter : JsonConverter<EScreenType>
{
	public override EScreenType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EScreenType.Main;
		}
		return EScreenTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EScreenType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
