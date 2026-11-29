using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EGradingSystemVarTypeJsonConverter : JsonConverter<EGradingSystemVarType>
{
	public override EGradingSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGradingSystemVarType.Score;
		}
		return EGradingSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGradingSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
