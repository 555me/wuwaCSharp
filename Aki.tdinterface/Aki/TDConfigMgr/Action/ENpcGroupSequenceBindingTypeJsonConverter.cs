using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ENpcGroupSequenceBindingTypeJsonConverter : JsonConverter<ENpcGroupSequenceBindingType>
{
	public override ENpcGroupSequenceBindingType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ENpcGroupSequenceBindingType.StaticEntity;
		}
		return ENpcGroupSequenceBindingTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ENpcGroupSequenceBindingType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
