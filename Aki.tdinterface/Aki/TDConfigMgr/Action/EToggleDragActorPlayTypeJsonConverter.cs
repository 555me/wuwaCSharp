using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EToggleDragActorPlayTypeJsonConverter : JsonConverter<EToggleDragActorPlayType>
{
	public override EToggleDragActorPlayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EToggleDragActorPlayType.Enable;
		}
		return EToggleDragActorPlayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EToggleDragActorPlayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
