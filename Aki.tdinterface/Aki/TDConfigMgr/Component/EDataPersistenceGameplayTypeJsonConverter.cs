using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EDataPersistenceGameplayTypeJsonConverter : JsonConverter<EDataPersistenceGameplayType>
{
	public override EDataPersistenceGameplayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDataPersistenceGameplayType.TetrisBoardGame;
		}
		return EDataPersistenceGameplayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDataPersistenceGameplayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
