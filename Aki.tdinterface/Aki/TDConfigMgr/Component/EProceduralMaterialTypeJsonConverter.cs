using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EProceduralMaterialTypeJsonConverter : JsonConverter<EProceduralMaterialType>
{
	public override EProceduralMaterialType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EProceduralMaterialType.CustomPrimitiveData;
		}
		return EProceduralMaterialTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EProceduralMaterialType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
