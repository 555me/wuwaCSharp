using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EGuestOperateUiAnimationJsonConverter : JsonConverter<EGuestOperateUiAnimation>
{
	public override EGuestOperateUiAnimation Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EGuestOperateUiAnimation.Play;
		}
		return EGuestOperateUiAnimationExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EGuestOperateUiAnimation value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
