using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class ECenterTextShowAnimJsonConverter : JsonConverter<ECenterTextShowAnim>
{
	public override ECenterTextShowAnim Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return ECenterTextShowAnim.ShowAll;
		}
		return ECenterTextShowAnimExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, ECenterTextShowAnim value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
