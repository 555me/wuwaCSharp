using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESwordRiderRailWallJsonConverter : JsonConverter<ESwordRiderRailWall>
{
	public override ESwordRiderRailWall Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESwordRiderRailWall.Inner;
		}
		return ESwordRiderRailWallExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESwordRiderRailWall value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
