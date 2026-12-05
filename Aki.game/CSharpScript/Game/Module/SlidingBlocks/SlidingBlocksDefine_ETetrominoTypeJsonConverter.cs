using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksDefine_ETetrominoTypeJsonConverter : JsonConverter<SlidingBlocksDefine.ETetrominoType>
{
	public override SlidingBlocksDefine.ETetrominoType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return SlidingBlocksDefine.ETetrominoType.I块;
		}
		return SlidingBlocksDefine_ETetrominoTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, SlidingBlocksDefine.ETetrominoType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
