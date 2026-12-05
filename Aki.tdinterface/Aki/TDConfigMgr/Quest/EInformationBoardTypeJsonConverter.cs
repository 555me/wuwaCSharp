using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EInformationBoardTypeJsonConverter : JsonConverter<EInformationBoardType>
{
	public override EInformationBoardType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInformationBoardType.DangoAbyss;
		}
		return EInformationBoardTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInformationBoardType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
