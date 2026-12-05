using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERogueSelectRoomTypeJsonConverter : JsonConverter<ERogueSelectRoomType>
{
	public override ERogueSelectRoomType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERogueSelectRoomType.Role;
		}
		return ERogueSelectRoomTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERogueSelectRoomType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
