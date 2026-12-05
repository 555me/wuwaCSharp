using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class EModifyActorMaterialTypeJsonConverter : JsonConverter<EModifyActorMaterialType>
{
	public override EModifyActorMaterialType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EModifyActorMaterialType.ChangeMaterialData;
		}
		return EModifyActorMaterialTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EModifyActorMaterialType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
