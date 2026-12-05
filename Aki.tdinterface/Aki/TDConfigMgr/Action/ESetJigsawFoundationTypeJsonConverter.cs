using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESetJigsawFoundationTypeJsonConverter : JsonConverter<ESetJigsawFoundationType>
{
	public override ESetJigsawFoundationType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESetJigsawFoundationType.SetPieceState;
		}
		return ESetJigsawFoundationTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESetJigsawFoundationType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
