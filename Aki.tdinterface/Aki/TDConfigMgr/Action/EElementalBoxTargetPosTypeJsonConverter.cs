using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EElementalBoxTargetPosTypeJsonConverter : JsonConverter<EElementalBoxTargetPosType>
{
	public override EElementalBoxTargetPosType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
		}
		return EElementalBoxTargetPosTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EElementalBoxTargetPosType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
