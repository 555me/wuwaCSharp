using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDoInteractJsonConverter : JsonConverter<EDoInteract>
{
	public override EDoInteract Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDoInteract.Direct;
		}
		return EDoInteractExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDoInteract value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
