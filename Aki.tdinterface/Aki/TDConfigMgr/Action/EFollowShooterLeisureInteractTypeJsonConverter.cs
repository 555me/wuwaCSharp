using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EFollowShooterLeisureInteractTypeJsonConverter : JsonConverter<EFollowShooterLeisureInteractType>
{
	public override EFollowShooterLeisureInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EFollowShooterLeisureInteractType.ResetToPlayer;
		}
		return EFollowShooterLeisureInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EFollowShooterLeisureInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
