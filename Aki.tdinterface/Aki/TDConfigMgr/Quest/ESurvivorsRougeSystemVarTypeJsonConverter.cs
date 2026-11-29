using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ESurvivorsRougeSystemVarTypeJsonConverter : JsonConverter<ESurvivorsRougeSystemVarType>
{
	public override ESurvivorsRougeSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESurvivorsRougeSystemVarType.Gold;
		}
		return ESurvivorsRougeSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESurvivorsRougeSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
