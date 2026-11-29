using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EJigsawPieceStateJsonConverter : JsonConverter<EJigsawPieceState>
{
	public override EJigsawPieceState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EJigsawPieceState.Disable;
		}
		return EJigsawPieceStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EJigsawPieceState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
