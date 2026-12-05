using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMechHookInteractTypeJsonConverter : JsonConverter<EMechHookInteractType>
{
	public override EMechHookInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMechHookInteractType.FixedPointHook;
		}
		return EMechHookInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMechHookInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
