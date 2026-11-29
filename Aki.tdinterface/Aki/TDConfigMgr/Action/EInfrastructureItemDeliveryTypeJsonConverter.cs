using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInfrastructureItemDeliveryTypeJsonConverter : JsonConverter<EInfrastructureItemDeliveryType>
{
	public override EInfrastructureItemDeliveryType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInfrastructureItemDeliveryType.Observatory;
		}
		return EInfrastructureItemDeliveryTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInfrastructureItemDeliveryType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
