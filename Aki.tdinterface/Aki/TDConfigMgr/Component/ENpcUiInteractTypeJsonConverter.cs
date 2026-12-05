using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENpcUiInteractTypeJsonConverter : JsonConverter<ENpcUiInteractType>
{
	public override ENpcUiInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcUiInteractType.HandInItem;
		}
		return ENpcUiInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcUiInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
