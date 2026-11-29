using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public class EPreWarmTxtJsonConverter : JsonConverter<EPreWarmTxt>
{
	public override EPreWarmTxt Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPreWarmTxt.RewardTxtUnFinish;
		}
		return EPreWarmTxtExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPreWarmTxt value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
