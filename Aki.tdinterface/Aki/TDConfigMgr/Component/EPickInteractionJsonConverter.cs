using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPickInteractionJsonConverter : JsonConverter<EPickInteraction>
{
	public override EPickInteraction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPickInteraction.ChessmanInteract;
		}
		return EPickInteractionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPickInteraction value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
