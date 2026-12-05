using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ELiftMoveTypeJsonConverter : JsonConverter<ELiftMoveType>
{
	public override ELiftMoveType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ELiftMoveType.Default;
		}
		return ELiftMoveTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ELiftMoveType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
