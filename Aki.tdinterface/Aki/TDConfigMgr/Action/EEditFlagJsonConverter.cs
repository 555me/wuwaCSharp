using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EEditFlagJsonConverter : JsonConverter<EEditFlag>
{
	public override EEditFlag Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EEditFlag.Add;
		}
		return EEditFlagExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EEditFlag value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
