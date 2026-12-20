using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EAbilityTransferGameplayJsonConverter : JsonConverter<EAbilityTransferGameplay>
{
	public override EAbilityTransferGameplay Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EAbilityTransferGameplay.BlackRockGun;
		}
		return EAbilityTransferGameplayExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EAbilityTransferGameplay value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
