using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELeisureInteractJsonConverter : JsonConverter<ELeisureInteract>
{
	public override ELeisureInteract Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELeisureInteract.CustomSkill;
		}
		return ELeisureInteractExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELeisureInteract value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
