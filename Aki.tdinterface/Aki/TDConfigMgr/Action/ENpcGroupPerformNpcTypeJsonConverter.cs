using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ENpcGroupPerformNpcTypeJsonConverter : JsonConverter<ENpcGroupPerformNpcType>
{
	public override ENpcGroupPerformNpcType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcGroupPerformNpcType.LevelBCommonMale;
		}
		return ENpcGroupPerformNpcTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcGroupPerformNpcType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
