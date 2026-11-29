using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEnableClientFunctionTypeJsonConverter : JsonConverter<EEnableClientFunctionType>
{
	public override EEnableClientFunctionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEnableClientFunctionType.HealthBarDisplay;
		}
		return EEnableClientFunctionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEnableClientFunctionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
