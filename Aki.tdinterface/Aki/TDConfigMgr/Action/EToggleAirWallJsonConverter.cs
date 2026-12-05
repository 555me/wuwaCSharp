using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EToggleAirWallJsonConverter : JsonConverter<EToggleAirWall>
{
	public override EToggleAirWall Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EToggleAirWall.Open;
		}
		return EToggleAirWallExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EToggleAirWall value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
