using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETransitionPopupStyleTypeJsonConverter : JsonConverter<ETransitionPopupStyleType>
{
	public override ETransitionPopupStyleType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETransitionPopupStyleType.LeftTopTip;
		}
		return ETransitionPopupStyleTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETransitionPopupStyleType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
