using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EPlayerRoleMontageControlTypeJsonConverter : JsonConverter<EPlayerRoleMontageControlType>
{
	public override EPlayerRoleMontageControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPlayerRoleMontageControlType.Play;
		}
		return EPlayerRoleMontageControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPlayerRoleMontageControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
