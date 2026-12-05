using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EUnlockCookSystemTypeJsonConverter : JsonConverter<EUnlockCookSystemType>
{
	public override EUnlockCookSystemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUnlockCookSystemType.UnlockCookBook;
		}
		return EUnlockCookSystemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUnlockCookSystemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
