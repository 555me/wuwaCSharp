using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ERoleMotionInteractTypeJsonConverter : JsonConverter<ERoleMotionInteractType>
{
	public override ERoleMotionInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoleMotionInteractType.PetalGrab;
		}
		return ERoleMotionInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoleMotionInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
