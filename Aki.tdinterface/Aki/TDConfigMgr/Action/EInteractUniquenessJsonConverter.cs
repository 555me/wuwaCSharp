using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInteractUniquenessJsonConverter : JsonConverter<EInteractUniqueness>
{
	public override EInteractUniqueness Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractUniqueness.Closest;
		}
		return EInteractUniquenessExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractUniqueness value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
