using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActorFxEmoteStopSubTypeJsonConverter : JsonConverter<EActorFxEmoteStopSubType>
{
	public override EActorFxEmoteStopSubType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActorFxEmoteStopSubType.StopAll;
		}
		return EActorFxEmoteStopSubTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActorFxEmoteStopSubType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
