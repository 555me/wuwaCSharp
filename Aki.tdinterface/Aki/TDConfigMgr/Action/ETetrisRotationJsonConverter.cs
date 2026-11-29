using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETetrisRotationJsonConverter : JsonConverter<ETetrisRotation>
{
	public override ETetrisRotation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETetrisRotation.Origin;
		}
		return ETetrisRotationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETetrisRotation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
