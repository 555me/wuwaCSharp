using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EMonsterNpcInteractionTypeJsonConverter : JsonConverter<EMonsterNpcInteractionType>
{
	public override EMonsterNpcInteractionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMonsterNpcInteractionType.WallRun;
		}
		return EMonsterNpcInteractionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMonsterNpcInteractionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
