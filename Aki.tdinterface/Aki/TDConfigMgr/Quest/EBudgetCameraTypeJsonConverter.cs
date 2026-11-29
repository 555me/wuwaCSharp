using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class EBudgetCameraTypeJsonConverter : JsonConverter<EBudgetCameraType>
{
	public override EBudgetCameraType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EBudgetCameraType.Role;
		}
		return EBudgetCameraTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EBudgetCameraType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
