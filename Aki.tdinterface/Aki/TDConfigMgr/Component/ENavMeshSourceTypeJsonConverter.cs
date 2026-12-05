using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ENavMeshSourceTypeJsonConverter : JsonConverter<ENavMeshSourceType>
{
	public override ENavMeshSourceType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENavMeshSourceType.AkiEntitySource;
		}
		return ENavMeshSourceTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENavMeshSourceType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
