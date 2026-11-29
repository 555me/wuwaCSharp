using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.LevelGamePlay.Guarantee;

public class EGuaranteeActionJsonConverter : JsonConverter<EGuaranteeAction>
{
	public override EGuaranteeAction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGuaranteeAction.EnablePlayerMoveControl;
		}
		return EGuaranteeActionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGuaranteeAction value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
