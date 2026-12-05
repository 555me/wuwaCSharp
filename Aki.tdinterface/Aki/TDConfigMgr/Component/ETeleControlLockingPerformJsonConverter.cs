using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETeleControlLockingPerformJsonConverter : JsonConverter<ETeleControlLockingPerform>
{
	public override ETeleControlLockingPerform Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETeleControlLockingPerform.RightMatch;
		}
		return ETeleControlLockingPerformExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETeleControlLockingPerform value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
