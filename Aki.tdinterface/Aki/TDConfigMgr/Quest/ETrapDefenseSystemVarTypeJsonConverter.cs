using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETrapDefenseSystemVarTypeJsonConverter : JsonConverter<ETrapDefenseSystemVarType>
{
	public override ETrapDefenseSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETrapDefenseSystemVarType.Health;
		}
		return ETrapDefenseSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETrapDefenseSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
