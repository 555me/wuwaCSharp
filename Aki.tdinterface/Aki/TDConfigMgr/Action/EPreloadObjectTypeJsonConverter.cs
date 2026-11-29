using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPreloadObjectTypeJsonConverter : JsonConverter<EPreloadObjectType>
{
	public override EPreloadObjectType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPreloadObjectType.PreloadTrialCharacterForSkill;
		}
		return EPreloadObjectTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPreloadObjectType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
