using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ENpcGroupPerformInitiatorTypeJsonConverter : JsonConverter<ENpcGroupPerformInitiatorType>
{
	public override ENpcGroupPerformInitiatorType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcGroupPerformInitiatorType.Player;
		}
		return ENpcGroupPerformInitiatorTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcGroupPerformInitiatorType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
