using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERadioSystemAdjustTypeJsonConverter : JsonConverter<ERadioSystemAdjustType>
{
	public override ERadioSystemAdjustType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERadioSystemAdjustType.Resume;
		}
		return ERadioSystemAdjustTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERadioSystemAdjustType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
