using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EResetPlayerFocusTypeJsonConverter : JsonConverter<EResetPlayerFocusType>
{
	public override EResetPlayerFocusType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EResetPlayerFocusType.ResetToDefaultDirection;
		}
		return EResetPlayerFocusTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EResetPlayerFocusType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
