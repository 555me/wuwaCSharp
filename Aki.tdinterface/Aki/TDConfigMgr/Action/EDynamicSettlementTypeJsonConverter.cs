using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDynamicSettlementTypeJsonConverter : JsonConverter<EDynamicSettlementType>
{
	public override EDynamicSettlementType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDynamicSettlementType.Battle;
		}
		return EDynamicSettlementTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDynamicSettlementType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
