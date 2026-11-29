using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EInformationViewTypeJsonConverter : JsonConverter<EInformationViewType>
{
	public override EInformationViewType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInformationViewType.LevelPlay;
		}
		return EInformationViewTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInformationViewType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
