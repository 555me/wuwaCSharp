using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EDeliverItemProbeCollectibleViewStyleJsonConverter : JsonConverter<EDeliverItemProbeCollectibleViewStyle>
{
	public override EDeliverItemProbeCollectibleViewStyle Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
		}
		return EDeliverItemProbeCollectibleViewStyleExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EDeliverItemProbeCollectibleViewStyle value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
