using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELogicProgramSpecialProcessJsonConverter : JsonConverter<ELogicProgramSpecialProcess>
{
	public override ELogicProgramSpecialProcess Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELogicProgramSpecialProcess.ChangeTeamOptimization;
		}
		return ELogicProgramSpecialProcessExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELogicProgramSpecialProcess value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
