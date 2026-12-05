using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAirWallSpawnStyleJsonConverter : JsonConverter<EAirWallSpawnStyle>
{
	public override EAirWallSpawnStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAirWallSpawnStyle.AlongSpline;
		}
		return EAirWallSpawnStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAirWallSpawnStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
