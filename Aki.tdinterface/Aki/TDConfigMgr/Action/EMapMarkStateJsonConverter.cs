using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EMapMarkStateJsonConverter : JsonConverter<EMapMarkState>
{
	public override EMapMarkState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMapMarkState.Show;
		}
		return EMapMarkStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMapMarkState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
