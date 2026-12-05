using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInteractOptionJsonConverter : JsonConverter<EInteractOption>
{
	public override EInteractOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractOption.Flow;
		}
		return EInteractOptionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractOption value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
