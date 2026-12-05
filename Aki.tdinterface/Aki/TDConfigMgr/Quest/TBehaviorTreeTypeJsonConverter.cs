using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Quest;

public class TBehaviorTreeTypeJsonConverter : JsonConverter<TBehaviorTreeType>
{
	public override TBehaviorTreeType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return TBehaviorTreeType.BehaviorTreeFragment;
		}
		return TBehaviorTreeTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, TBehaviorTreeType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
