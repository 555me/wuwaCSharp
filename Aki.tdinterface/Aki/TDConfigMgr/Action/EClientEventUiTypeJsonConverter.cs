using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientEventUiTypeJsonConverter : JsonConverter<EClientEventUiType>
{
	public override EClientEventUiType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientEventUiType.PlayPiano;
		}
		return EClientEventUiTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientEventUiType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
