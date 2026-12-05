using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientFollowShooterLeisureInteractTypeJsonConverter : JsonConverter<EClientFollowShooterLeisureInteractType>
{
	public override EClientFollowShooterLeisureInteractType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientFollowShooterLeisureInteractType.PlayAnimation;
		}
		return EClientFollowShooterLeisureInteractTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientFollowShooterLeisureInteractType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
