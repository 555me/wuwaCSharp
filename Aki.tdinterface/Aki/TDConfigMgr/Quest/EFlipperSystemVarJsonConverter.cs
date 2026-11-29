using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EFlipperSystemVarJsonConverter : JsonConverter<EFlipperSystemVar>
{
	public override EFlipperSystemVar Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFlipperSystemVar.LifeRemain;
		}
		return EFlipperSystemVarExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFlipperSystemVar value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
