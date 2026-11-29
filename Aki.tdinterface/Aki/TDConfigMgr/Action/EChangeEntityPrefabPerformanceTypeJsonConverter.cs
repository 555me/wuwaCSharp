using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EChangeEntityPrefabPerformanceTypeJsonConverter : JsonConverter<EChangeEntityPrefabPerformanceType>
{
	public override EChangeEntityPrefabPerformanceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EChangeEntityPrefabPerformanceType.Target;
		}
		return EChangeEntityPrefabPerformanceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EChangeEntityPrefabPerformanceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
