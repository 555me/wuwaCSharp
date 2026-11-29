using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESystemFunctionJsonConverter : JsonConverter<ESystemFunction>
{
	public override ESystemFunction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESystemFunction.BuyGoods;
		}
		return ESystemFunctionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESystemFunction value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
