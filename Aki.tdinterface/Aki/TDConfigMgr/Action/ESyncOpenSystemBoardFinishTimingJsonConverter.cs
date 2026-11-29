using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ESyncOpenSystemBoardFinishTimingJsonConverter : JsonConverter<ESyncOpenSystemBoardFinishTiming>
{
	public override ESyncOpenSystemBoardFinishTiming Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ESyncOpenSystemBoardFinishTiming.OpenFinished;
		}
		return ESyncOpenSystemBoardFinishTimingExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ESyncOpenSystemBoardFinishTiming value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
