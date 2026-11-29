using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EActorFaceExpressionTypeJsonConverter : JsonConverter<EActorFaceExpressionType>
{
	public override EActorFaceExpressionType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EActorFaceExpressionType.Play;
		}
		return EActorFaceExpressionTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EActorFaceExpressionType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
