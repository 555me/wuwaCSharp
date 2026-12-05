using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ENpcGroupSequenceBlendAnimTypeJsonConverter : JsonConverter<ENpcGroupSequenceBlendAnimType>
{
	public override ENpcGroupSequenceBlendAnimType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcGroupSequenceBlendAnimType.AnimSequence;
		}
		return ENpcGroupSequenceBlendAnimTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcGroupSequenceBlendAnimType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
