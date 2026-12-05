using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Game.Module.Kurotato;

public class EKurotatoSystemVarTypeJsonConverter : JsonConverter<EKurotatoSystemVarType>
{
	public override EKurotatoSystemVarType Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		string text = reader.GetString();
		if (string.IsNullOrEmpty(text))
		{
			return EKurotatoSystemVarType.Gold;
		}
		return EKurotatoSystemVarTypeExtensions.FromString(text);
	}

	public override void Write(Utf8JsonWriter writer, EKurotatoSystemVarType value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value.ToEnumString());
	}
}
