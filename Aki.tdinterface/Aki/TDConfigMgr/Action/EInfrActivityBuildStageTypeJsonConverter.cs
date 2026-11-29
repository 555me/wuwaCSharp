using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EInfrActivityBuildStageTypeJsonConverter : JsonConverter<EInfrActivityBuildStageType>
{
	public override EInfrActivityBuildStageType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EInfrActivityBuildStageType.Infrastructure;
		}
		return EInfrActivityBuildStageTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EInfrActivityBuildStageType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
