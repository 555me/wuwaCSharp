using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Component;

public class ECustomBulletLogicJsonConverter : JsonConverter<ECustomBulletLogic>
{
	public override ECustomBulletLogic Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECustomBulletLogic.TrafficBullet;
		}
		return ECustomBulletLogicExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECustomBulletLogic value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
