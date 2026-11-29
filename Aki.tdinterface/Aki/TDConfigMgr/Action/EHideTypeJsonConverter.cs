using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EHideTypeJsonConverter : JsonConverter<EHideType>
{
	public override EHideType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHideType.WorldMonsterAndMonsterTreasure;
		}
		return EHideTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHideType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
