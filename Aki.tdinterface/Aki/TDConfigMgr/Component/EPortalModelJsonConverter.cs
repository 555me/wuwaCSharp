using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class EPortalModelJsonConverter : JsonConverter<EPortalModel>
{
	public override EPortalModel Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EPortalModel.A;
		}
		return EPortalModelExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EPortalModel value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
