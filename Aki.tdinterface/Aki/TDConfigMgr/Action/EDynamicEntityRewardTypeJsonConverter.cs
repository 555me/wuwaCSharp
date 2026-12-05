using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDynamicEntityRewardTypeJsonConverter : JsonConverter<EDynamicEntityRewardType>
{
	public override EDynamicEntityRewardType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDynamicEntityRewardType.Traffic;
		}
		return EDynamicEntityRewardTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDynamicEntityRewardType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
