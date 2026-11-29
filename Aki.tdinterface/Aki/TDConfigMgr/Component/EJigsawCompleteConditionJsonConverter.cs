using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EJigsawCompleteConditionJsonConverter : JsonConverter<EJigsawCompleteCondition>
{
	public override EJigsawCompleteCondition Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EJigsawCompleteCondition.ActivateAllCorrectPiece;
		}
		return EJigsawCompleteConditionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EJigsawCompleteCondition value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
