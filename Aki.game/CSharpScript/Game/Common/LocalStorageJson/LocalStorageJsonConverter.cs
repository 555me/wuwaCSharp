using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Common.LocalStorageJson;

public class LocalStorageJsonConverter<T> : JsonConverter<T>
{
	public override bool HandleNull => true;

	public override T? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return LocalStorageJsonDecoder.Decode<T>(ref reader, options);
	}

	public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
		LocalStorageJsonEncoder.Encode(writer, value, options);
	}
}
