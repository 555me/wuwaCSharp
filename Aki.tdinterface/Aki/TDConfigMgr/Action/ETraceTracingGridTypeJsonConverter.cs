using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETraceTracingGridTypeJsonConverter : JsonConverter<ETraceTracingGridType>
{
	public override ETraceTracingGridType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETraceTracingGridType.Block;
		}
		return ETraceTracingGridTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETraceTracingGridType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
