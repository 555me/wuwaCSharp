using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class ETakePhoto2SuccessCameraBehaviorJsonConverter : JsonConverter<ETakePhoto2SuccessCameraBehavior>
{
	public override ETakePhoto2SuccessCameraBehavior Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETakePhoto2SuccessCameraBehavior.KeepOpen;
		}
		return ETakePhoto2SuccessCameraBehaviorExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETakePhoto2SuccessCameraBehavior value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
