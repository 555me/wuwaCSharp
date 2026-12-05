using System;
using System.Text.Json;
using System.Text.Json.Serialization;

public class EMapExploreToolUseTipIdJsonConverter : JsonConverter<EMapExploreToolUseTipId>
{
	public override EMapExploreToolUseTipId Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EMapExploreToolUseTipId.MapExploreToolDeploySuccess;
		}
		return EMapExploreToolUseTipIdExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EMapExploreToolUseTipId value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
