using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EKeepMovementStateJsonConverter : JsonConverter<EKeepMovementState>
{
	public override EKeepMovementState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EKeepMovementState.Kite;
		}
		return EKeepMovementStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EKeepMovementState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
