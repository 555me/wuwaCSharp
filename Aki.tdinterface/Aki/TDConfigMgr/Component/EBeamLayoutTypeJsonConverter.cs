using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EBeamLayoutTypeJsonConverter : JsonConverter<EBeamLayoutType>
{
	public override EBeamLayoutType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBeamLayoutType.BeamWall;
		}
		return EBeamLayoutTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBeamLayoutType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
