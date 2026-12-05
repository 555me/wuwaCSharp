using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EWaitInteractNpcMontageWaitTypeJsonConverter : JsonConverter<EWaitInteractNpcMontageWaitType>
{
	public override EWaitInteractNpcMontageWaitType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EWaitInteractNpcMontageWaitType.WaitForMontage;
		}
		return EWaitInteractNpcMontageWaitTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EWaitInteractNpcMontageWaitType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
