using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ERenderPlayerRoleMontageControlTypeJsonConverter : JsonConverter<ERenderPlayerRoleMontageControlType>
{
	public override ERenderPlayerRoleMontageControlType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERenderPlayerRoleMontageControlType.Play;
		}
		return ERenderPlayerRoleMontageControlTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERenderPlayerRoleMontageControlType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
