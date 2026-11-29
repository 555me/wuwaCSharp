using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActorTypeJsonConverter : JsonConverter<EActorType>
{
	public override EActorType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActorType.MeshActor;
		}
		return EActorTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActorType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
