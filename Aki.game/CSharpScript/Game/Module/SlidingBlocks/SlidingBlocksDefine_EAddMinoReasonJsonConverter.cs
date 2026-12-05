using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksDefine_EAddMinoReasonJsonConverter : JsonConverter<SlidingBlocksDefine.EAddMinoReason>
{
	public override SlidingBlocksDefine.EAddMinoReason Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return SlidingBlocksDefine.EAddMinoReason.LineClearFall;
		}
		return SlidingBlocksDefine_EAddMinoReasonExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, SlidingBlocksDefine.EAddMinoReason value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
