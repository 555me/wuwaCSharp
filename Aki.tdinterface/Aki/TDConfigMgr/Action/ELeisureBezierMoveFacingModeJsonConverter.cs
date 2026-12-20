using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELeisureBezierMoveFacingModeJsonConverter : JsonConverter<ELeisureBezierMoveFacingMode>
{
	public override ELeisureBezierMoveFacingMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELeisureBezierMoveFacingMode.None;
		}
		return ELeisureBezierMoveFacingModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELeisureBezierMoveFacingMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
