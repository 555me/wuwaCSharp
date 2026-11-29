using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActionJsonConverter : JsonConverter<EAction>
{
	public override EAction Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAction.Undefined;
		}
		return EActionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAction value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
