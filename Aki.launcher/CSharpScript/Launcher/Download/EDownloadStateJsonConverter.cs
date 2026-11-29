using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Download;

public class EDownloadStateJsonConverter : JsonConverter<EDownloadState>
{
	public override EDownloadState Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDownloadState.None;
		}
		return EDownloadStateExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDownloadState value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
