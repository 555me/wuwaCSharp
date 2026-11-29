using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.ActivityCommonRootView;

public class ECommonChildViewNameJsonConverter : JsonConverter<ECommonChildViewName>
{
	public override ECommonChildViewName Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECommonChildViewName.SolarSchoolMain;
		}
		return ECommonChildViewNameExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECommonChildViewName value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
