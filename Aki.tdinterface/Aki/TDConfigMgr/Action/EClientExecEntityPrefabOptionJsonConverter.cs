using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EClientExecEntityPrefabOptionJsonConverter : JsonConverter<EClientExecEntityPrefabOption>
{
	public override EClientExecEntityPrefabOption Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EClientExecEntityPrefabOption.ModifyPrefabParams;
		}
		return EClientExecEntityPrefabOptionExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EClientExecEntityPrefabOption value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
