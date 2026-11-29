using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EBlackScreenWhiteTextStartAnimNameJsonConverter : JsonConverter<EBlackScreenWhiteTextStartAnimName>
{
	public override EBlackScreenWhiteTextStartAnimName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBlackScreenWhiteTextStartAnimName.Start01;
		}
		return EBlackScreenWhiteTextStartAnimNameExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBlackScreenWhiteTextStartAnimName value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
