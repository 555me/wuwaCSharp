using System;
using System.Buffers;
using System.Collections.Generic;
using System.Text.Json;
using Aki.TDConfigMgr.Component;

public class TdUtils : IStaticVariableResetter
{
	private static Dictionary<ELevelPrefabBpType, string>? _levelPrefabBpPathConfig;

	public static Dictionary<ELevelPrefabBpType, string> LevelPrefabBpPathConfig => _levelPrefabBpPathConfig;

	static TdUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static T? GetComponent<T>(Dictionary<EConfigComponent, IComponentBase?> componentsData, EConfigComponent componentType) where T : IComponentBase
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (componentsData == null)
		{
			return default;
		}
		if (!componentsData.TryGetValue(componentType, out IComponentBase value))
		{
			return default;
		}
		if (value != null && value.Disabled == true)
		{
			return default;
		}
		return (T)(object)((value is T) ? value : null);
	}

	public static void CreateStaticDefaultValue()
	{
		_levelPrefabBpPathConfig = new Dictionary<ELevelPrefabBpType, string>
		{
			{
				(ELevelPrefabBpType)0,
				"/Game/Aki/Character/Item/BP_BaseItem.BP_BaseItem_C"
			},
			{
				(ELevelPrefabBpType)1,
				"/Game/Aki/GamePlay/InteractiveObject/BP_InteractedBox.BP_InteractedBox_C"
			},
			{
				(ELevelPrefabBpType)2,
				"/Game/Aki/GamePlay/InteractiveObject/BP_PhysicsItem.BP_PhysicsItem_C"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		_levelPrefabBpPathConfig = null;
	}

	public static bool IgnoreUnderScore(string key)
	{
		return key.StartsWith('_');
	}

	public static bool IsGuid(string key)
	{
		if (!(key == "Guid"))
		{
			return key == "ActionGuid";
		}
		return true;
	}

	public static bool isTemplateOnly(string key)
	{
		return key == "EdIsLocked";
	}

	public static bool EntityDataSerializeIgnoreFunc(string key)
	{
		if (!IgnoreUnderScore(key) && !IsGuid(key))
		{
			return isTemplateOnly(key);
		}
		return true;
	}

	public static void Merge(JsonElement jElement1, JsonElement jElement2, ArrayBufferWriter<byte> outputBuffer)
	{
		outputBuffer.Clear();
		using Utf8JsonWriter jsonWriter = new Utf8JsonWriter(outputBuffer);
		if (jElement1.ValueKind != JsonValueKind.Object)
		{
			throw new InvalidOperationException($"The original JSON document to merge new content into must be a container type. Instead it is {jElement1.ValueKind}.");
		}
		if (jElement1.ValueKind != jElement2.ValueKind)
		{
			throw new InvalidOperationException($"The json ValueKind is different {jElement1.ValueKind} {jElement2.ValueKind}");
		}
		if (jElement1.ValueKind == JsonValueKind.Object)
		{
			MergeObjects(jsonWriter, jElement1, jElement2);
		}
	}

	private static void MergeObjects(Utf8JsonWriter jsonWriter, JsonElement jObject1, JsonElement jObject2)
	{
		jsonWriter.WriteStartObject();
		foreach (JsonProperty item in jObject1.EnumerateObject())
		{
			string name = item.Name;
			if (jObject2.TryGetProperty(name, out var value))
			{
				JsonValueKind valueKind = value.ValueKind;
				if (valueKind != JsonValueKind.Null)
				{
					jsonWriter.WritePropertyName(name);
					JsonElement value2 = item.Value;
					JsonValueKind valueKind2 = value2.ValueKind;
					if (valueKind == JsonValueKind.Object && valueKind2 == JsonValueKind.Object)
					{
						MergeObjects(jsonWriter, value2, value);
					}
					else
					{
						value.WriteTo(jsonWriter);
					}
				}
			}
			else
			{
				item.WriteTo(jsonWriter);
			}
		}
		foreach (JsonProperty item2 in jObject2.EnumerateObject())
		{
			if (!jObject1.TryGetProperty(item2.Name, out var value3))
			{
				value3 = item2.Value;
				if (value3.ValueKind != JsonValueKind.Null)
				{
					item2.WriteTo(jsonWriter);
				}
			}
		}
		jsonWriter.WriteEndObject();
	}
}
