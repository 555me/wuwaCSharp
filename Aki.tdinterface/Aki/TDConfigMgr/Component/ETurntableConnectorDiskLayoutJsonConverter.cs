using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETurntableConnectorDiskLayoutJsonConverter : JsonConverter<ETurntableConnectorDiskLayout>
{
	public override ETurntableConnectorDiskLayout Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETurntableConnectorDiskLayout.Normal;
		}
		return ETurntableConnectorDiskLayoutExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETurntableConnectorDiskLayout value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
