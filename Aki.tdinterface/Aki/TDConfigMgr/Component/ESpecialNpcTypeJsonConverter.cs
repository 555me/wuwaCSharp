using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ESpecialNpcTypeJsonConverter : JsonConverter<ESpecialNpcType>
{
	public override ESpecialNpcType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESpecialNpcType.BaseRoleNpc;
		}
		return ESpecialNpcTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESpecialNpcType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
