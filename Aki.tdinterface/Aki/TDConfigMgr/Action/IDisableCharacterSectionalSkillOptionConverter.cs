using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aki.TDConfigMgr.Action;

public class IDisableCharacterSectionalSkillOptionConverter : JsonConverter<IDisableCharacterSectionalSkillOption>
{
	public override IDisableCharacterSectionalSkillOption? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		return IDisableCharacterSectionalSkillOption.CreateFromSetValue(JsonSerializer.Deserialize<IDisableCharacterSectionalSkillOption_SetValue>(ref reader, options));
	}

	public override void Write(Utf8JsonWriter writer, IDisableCharacterSectionalSkillOption value, JsonSerializerOptions options)
	{
		JsonSerializer.Serialize(writer, value.ToSetValue(), options);
	}
}
