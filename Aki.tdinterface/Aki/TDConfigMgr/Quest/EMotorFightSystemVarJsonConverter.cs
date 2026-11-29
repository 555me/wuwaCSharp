using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EMotorFightSystemVarJsonConverter : JsonConverter<EMotorFightSystemVar>
{
	public override EMotorFightSystemVar Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMotorFightSystemVar.LevelProgress;
		}
		return EMotorFightSystemVarExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMotorFightSystemVar value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
