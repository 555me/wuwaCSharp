using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EStopSceneItemMoveTypeJsonConverter : JsonConverter<EStopSceneItemMoveType>
{
	public override EStopSceneItemMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EStopSceneItemMoveType.StopAtCurrentPos;
		}
		return EStopSceneItemMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EStopSceneItemMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
