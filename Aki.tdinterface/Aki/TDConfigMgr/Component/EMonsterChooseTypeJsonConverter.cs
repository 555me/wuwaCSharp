using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMonsterChooseTypeJsonConverter : JsonConverter<EMonsterChooseType>
{
	public override EMonsterChooseType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMonsterChooseType.RandomPoolChoose;
		}
		return EMonsterChooseTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMonsterChooseType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
