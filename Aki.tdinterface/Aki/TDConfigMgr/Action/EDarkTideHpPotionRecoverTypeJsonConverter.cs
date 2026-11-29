using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDarkTideHpPotionRecoverTypeJsonConverter : JsonConverter<EDarkTideHpPotionRecoverType>
{
	public override EDarkTideHpPotionRecoverType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDarkTideHpPotionRecoverType.RefillFull;
		}
		return EDarkTideHpPotionRecoverTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDarkTideHpPotionRecoverType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
