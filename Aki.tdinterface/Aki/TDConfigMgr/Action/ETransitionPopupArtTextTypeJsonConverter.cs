using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ETransitionPopupArtTextTypeJsonConverter : JsonConverter<ETransitionPopupArtTextType>
{
	public override ETransitionPopupArtTextType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETransitionPopupArtTextType.YuanCheng;
		}
		return ETransitionPopupArtTextTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETransitionPopupArtTextType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
