using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Core.Define.TdConfigExtensions;

public class EPackageJsonConverter : JsonConverter<EPackage>
{
	public override EPackage Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPackage.Message;
		}
		return EPackageExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPackage value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
