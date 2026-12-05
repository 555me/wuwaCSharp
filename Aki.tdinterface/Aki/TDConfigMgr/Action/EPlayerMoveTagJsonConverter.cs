using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayerMoveTagJsonConverter : JsonConverter<EPlayerMoveTag>
{
	public override EPlayerMoveTag Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerMoveTag.VehicleMotorHighSpeed;
		}
		return EPlayerMoveTagExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerMoveTag value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
