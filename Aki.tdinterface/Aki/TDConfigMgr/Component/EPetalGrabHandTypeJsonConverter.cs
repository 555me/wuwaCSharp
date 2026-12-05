using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPetalGrabHandTypeJsonConverter : JsonConverter<EPetalGrabHandType>
{
	public override EPetalGrabHandType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPetalGrabHandType.LeftHand;
		}
		return EPetalGrabHandTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPetalGrabHandType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
