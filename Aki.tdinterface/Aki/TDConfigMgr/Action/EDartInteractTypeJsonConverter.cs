using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDartInteractTypeJsonConverter : JsonConverter<EDartInteractType>
{
	public override EDartInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDartInteractType.Machine;
		}
		return EDartInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDartInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
