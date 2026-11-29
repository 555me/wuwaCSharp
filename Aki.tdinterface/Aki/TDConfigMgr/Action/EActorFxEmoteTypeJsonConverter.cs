using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActorFxEmoteTypeJsonConverter : JsonConverter<EActorFxEmoteType>
{
	public override EActorFxEmoteType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActorFxEmoteType.Play;
		}
		return EActorFxEmoteTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActorFxEmoteType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
