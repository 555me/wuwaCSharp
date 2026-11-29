using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EAfterTeleportScreenColorJsonConverter : JsonConverter<EAfterTeleportScreenColor>
{
	public override EAfterTeleportScreenColor Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAfterTeleportScreenColor.Black;
		}
		return EAfterTeleportScreenColorExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAfterTeleportScreenColor value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
