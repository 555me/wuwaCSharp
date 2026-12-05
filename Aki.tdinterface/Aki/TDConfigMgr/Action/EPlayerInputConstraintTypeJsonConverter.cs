using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayerInputConstraintTypeJsonConverter : JsonConverter<EPlayerInputConstraintType>
{
	public override EPlayerInputConstraintType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerInputConstraintType.Left;
		}
		return EPlayerInputConstraintTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerInputConstraintType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
