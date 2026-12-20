using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAbilityTransferRoleJsonConverter : JsonConverter<EAbilityTransferRole>
{
	public override EAbilityTransferRole Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAbilityTransferRole.Producer;
		}
		return EAbilityTransferRoleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAbilityTransferRole value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
