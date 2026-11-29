using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class OneOfJsonConvertor : JsonConverter<IOneOfObject>
{
	public override bool CanConvert(Type typeToConvert)
	{
		return true;
	}

	public override IOneOfObject Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		throw new NotSupportedException();
	}

	public override void Write(Utf8JsonWriter writer, IOneOfObject value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToString());
	}
}
