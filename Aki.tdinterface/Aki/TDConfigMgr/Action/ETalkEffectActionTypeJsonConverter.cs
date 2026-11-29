using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETalkEffectActionTypeJsonConverter : JsonConverter<ETalkEffectActionType>
{
	public override ETalkEffectActionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETalkEffectActionType.Play;
		}
		return ETalkEffectActionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETalkEffectActionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
