using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInteractPointInteractionTypeJsonConverter : JsonConverter<EInteractPointInteractionType>
{
	public override EInteractPointInteractionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInteractPointInteractionType.Drag;
		}
		return EInteractPointInteractionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInteractPointInteractionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
