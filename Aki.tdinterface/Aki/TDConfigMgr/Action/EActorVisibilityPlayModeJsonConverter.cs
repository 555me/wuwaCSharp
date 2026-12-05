using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActorVisibilityPlayModeJsonConverter : JsonConverter<EActorVisibilityPlayMode>
{
	public override EActorVisibilityPlayMode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActorVisibilityPlayMode.FadeIn;
		}
		return EActorVisibilityPlayModeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActorVisibilityPlayMode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
