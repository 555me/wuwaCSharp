using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Util.Json;

public class TsBigIntJsonConverter : JsonConverter<long>
{
	public override long Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType == JsonTokenType.Number)
		{
			return reader.GetInt64();
		}
		if (reader.TokenType == JsonTokenType.String)
		{
			string text = reader.GetString();
			if (text != null)
			{
				ReadOnlySpan<char> span = text;
				if (span.StartsWith("__kr_long__"))
				{
					long.TryParse(span.Slice("__kr_long__".Length), out var result);
					return result;
				}
			}
		}
		return 0L;
	}

	public override void Write(Utf8JsonWriter writer, long value, JsonSerializerOptions options)
	{
		writer.WriteStringValue($"{"__kr_long__"}{value}");
	}
}
