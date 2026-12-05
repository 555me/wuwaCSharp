using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EToggleRideFlyingCarUiGameplayTypeJsonConverter : JsonConverter<EToggleRideFlyingCarUiGameplayType>
{
	public override EToggleRideFlyingCarUiGameplayType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EToggleRideFlyingCarUiGameplayType.Enable;
		}
		return EToggleRideFlyingCarUiGameplayTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EToggleRideFlyingCarUiGameplayType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
