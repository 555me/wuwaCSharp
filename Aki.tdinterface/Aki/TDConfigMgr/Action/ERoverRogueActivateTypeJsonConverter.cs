using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERoverRogueActivateTypeJsonConverter : JsonConverter<ERoverRogueActivateType>
{
	public override ERoverRogueActivateType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoverRogueActivateType.Shop;
		}
		return ERoverRogueActivateTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoverRogueActivateType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
