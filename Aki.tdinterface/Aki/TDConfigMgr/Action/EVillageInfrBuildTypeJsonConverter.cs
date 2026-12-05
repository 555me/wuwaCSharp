using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EVillageInfrBuildTypeJsonConverter : JsonConverter<EVillageInfrBuildType>
{
	public override EVillageInfrBuildType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EVillageInfrBuildType.Village;
		}
		return EVillageInfrBuildTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EVillageInfrBuildType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
