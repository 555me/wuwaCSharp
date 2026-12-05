using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAffectionDegreeSourceTypeJsonConverter : JsonConverter<EAffectionDegreeSourceType>
{
	public override EAffectionDegreeSourceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAffectionDegreeSourceType.CyberpunkCollaboration;
		}
		return EAffectionDegreeSourceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAffectionDegreeSourceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
