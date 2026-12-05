using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActorVisibilityEffectTypeJsonConverter : JsonConverter<EActorVisibilityEffectType>
{
	public override EActorVisibilityEffectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActorVisibilityEffectType.Default;
		}
		return EActorVisibilityEffectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActorVisibilityEffectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
