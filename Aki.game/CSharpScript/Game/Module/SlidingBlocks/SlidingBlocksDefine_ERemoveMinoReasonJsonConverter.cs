using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksDefine_ERemoveMinoReasonJsonConverter : JsonConverter<SlidingBlocksDefine.ERemoveMinoReason>
{
	public override SlidingBlocksDefine.ERemoveMinoReason Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return SlidingBlocksDefine.ERemoveMinoReason.LineClearFall;
		}
		return SlidingBlocksDefine_ERemoveMinoReasonExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, SlidingBlocksDefine.ERemoveMinoReason value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
