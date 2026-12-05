using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ETurntableConnectorDiskJsonConverter : JsonConverter<ETurntableConnectorDisk>
{
	public override ETurntableConnectorDisk Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ETurntableConnectorDisk.Disk0;
		}
		return ETurntableConnectorDiskExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ETurntableConnectorDisk value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
