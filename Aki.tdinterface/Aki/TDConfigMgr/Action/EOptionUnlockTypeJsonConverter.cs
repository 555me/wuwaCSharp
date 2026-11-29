using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EOptionUnlockTypeJsonConverter : JsonConverter<EOptionUnlockType>
{
	public override EOptionUnlockType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EOptionUnlockType.OnMecha;
		}
		return EOptionUnlockTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EOptionUnlockType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
