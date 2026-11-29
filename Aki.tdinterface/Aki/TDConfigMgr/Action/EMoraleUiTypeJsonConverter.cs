using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMoraleUiTypeJsonConverter : JsonConverter<EMoraleUiType>
{
	public override EMoraleUiType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMoraleUiType.MoraleUi24;
		}
		return EMoraleUiTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMoraleUiType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
