using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVehicleControlTypeJsonConverter : JsonConverter<EVehicleControlType>
{
	public override EVehicleControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVehicleControlType.EnterPathMoving;
		}
		return EVehicleControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVehicleControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
