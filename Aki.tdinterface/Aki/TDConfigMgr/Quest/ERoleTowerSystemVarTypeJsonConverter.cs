using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ERoleTowerSystemVarTypeJsonConverter : JsonConverter<ERoleTowerSystemVarType>
{
	public override ERoleTowerSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ERoleTowerSystemVarType.Batch;
		}
		return ERoleTowerSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ERoleTowerSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
