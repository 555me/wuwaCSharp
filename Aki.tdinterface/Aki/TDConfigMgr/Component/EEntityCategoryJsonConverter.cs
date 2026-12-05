using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EEntityCategoryJsonConverter : JsonConverter<EEntityCategory>
{
	public override EEntityCategory Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEntityCategory.MonsterMatchType;
		}
		return EEntityCategoryExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEntityCategory value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
