using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERegionConfigTypeJsonConverter : JsonConverter<ERegionConfigType>
{
	public override ERegionConfigType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERegionConfigType.Mpc;
		}
		return ERegionConfigTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERegionConfigType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
