using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGuestUiAnimationTypeJsonConverter : JsonConverter<EGuestUiAnimationType>
{
	public override EGuestUiAnimationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGuestUiAnimationType.GuestCartethyia;
		}
		return EGuestUiAnimationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGuestUiAnimationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
