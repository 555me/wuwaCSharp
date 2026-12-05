using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EExploreSkillInteractTypeJsonConverter : JsonConverter<EExploreSkillInteractType>
{
	public override EExploreSkillInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EExploreSkillInteractType.PullGiant;
		}
		return EExploreSkillInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EExploreSkillInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
