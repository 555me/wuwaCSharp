using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EHighlightExploreSkillIconTypeJsonConverter : JsonConverter<EHighlightExploreSkillIconType>
{
	public override EHighlightExploreSkillIconType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EHighlightExploreSkillIconType.Show;
		}
		return EHighlightExploreSkillIconTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EHighlightExploreSkillIconType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
