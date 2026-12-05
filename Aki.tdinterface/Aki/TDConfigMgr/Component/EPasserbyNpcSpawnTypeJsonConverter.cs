using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPasserbyNpcSpawnTypeJsonConverter : JsonConverter<EPasserbyNpcSpawnType>
{
	public override EPasserbyNpcSpawnType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPasserbyNpcSpawnType.FixInterval;
		}
		return EPasserbyNpcSpawnTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPasserbyNpcSpawnType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
