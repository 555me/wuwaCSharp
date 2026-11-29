using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDynamicEntityTypeJsonConverter : JsonConverter<EDynamicEntityType>
{
	public override EDynamicEntityType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDynamicEntityType.VisionDisplay;
		}
		return EDynamicEntityTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDynamicEntityType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
