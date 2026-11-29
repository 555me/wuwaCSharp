using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EGraph3dTypeJsonConverter : JsonConverter<EGraph3dType>
{
	public override EGraph3dType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGraph3dType.Normal;
		}
		return EGraph3dTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGraph3dType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
