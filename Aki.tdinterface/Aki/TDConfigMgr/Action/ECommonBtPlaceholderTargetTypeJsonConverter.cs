using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECommonBtPlaceholderTargetTypeJsonConverter : JsonConverter<ECommonBtPlaceholderTargetType>
{
	public override ECommonBtPlaceholderTargetType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECommonBtPlaceholderTargetType.Action;
		}
		return ECommonBtPlaceholderTargetTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECommonBtPlaceholderTargetType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
