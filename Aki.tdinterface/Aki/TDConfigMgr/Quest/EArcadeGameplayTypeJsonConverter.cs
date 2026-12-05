using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EArcadeGameplayTypeJsonConverter : JsonConverter<EArcadeGameplayType>
{
	public override EArcadeGameplayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EArcadeGameplayType.DropCatch;
		}
		return EArcadeGameplayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EArcadeGameplayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
