using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EUnlockSystemItemTypeJsonConverter : JsonConverter<EUnlockSystemItemType>
{
	public override EUnlockSystemItemType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EUnlockSystemItemType.CookSystem;
		}
		return EUnlockSystemItemTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EUnlockSystemItemType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
