using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EBtNodeJsonConverter : JsonConverter<EBtNode>
{
	public override EBtNode Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBtNode.Start;
		}
		return EBtNodeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBtNode value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
