using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EBindingProgressTypeJsonConverter : JsonConverter<EBindingProgressType>
{
	public override EBindingProgressType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBindingProgressType.PlayerHavingItemCount;
		}
		return EBindingProgressTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBindingProgressType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
