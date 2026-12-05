using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EHookInteractTypeJsonConverter : JsonConverter<EHookInteractType>
{
	public override EHookInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHookInteractType.FixedPointHook;
		}
		return EHookInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHookInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
