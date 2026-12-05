using System;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.Module.GenericPrompt;

[Config(0)]
public class GenericPromptConfig : ConfigBase
{
	private static GenericPromptConfig? _Instance;

	public static GenericPromptConfig Instance => _Instance;

	public TableTextArgNew GetPromptTypeMainTextObj(int typeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GenericPromptTypes value = GetPromptTypeInfo(typeId).Value;
		return new TableTextArgNew(value.GeneralText);
	}

	public Nullable GetPromptTypeMainTextColor(int typeId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable promptTypeInfo = GetPromptTypeInfo(typeId);
		object obj;
		if (!promptTypeInfo.HasValue)
		{
			obj = null;
		}
		else
		{
			GenericPromptTypes valueOrDefault = promptTypeInfo.GetValueOrDefault();
			obj = valueOrDefault.TextColor;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			return FColor.FromHex(text);
		}
		return null;
	}

	public TableTextArgNew GetPromptTypeExtraTextObj(int typeId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GenericPromptTypes value = GetPromptTypeInfo(typeId).Value;
		return new TableTextArgNew(value.GeneralExtraText);
	}

	public TableTextArgNew GetPromptMainTextObj(int promptId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GenericPrompt value = GetPromptInfo(promptId).Value;
		return new TableTextArgNew(value.TipsText);
	}

	public TableTextArgNew GetPromptExtraTextObj(int promptId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GenericPrompt value = GetPromptInfo(promptId).Value;
		return new TableTextArgNew(value.ExtraText);
	}

	public Nullable GetPromptInfo(int promptId)
	{
		return ConfigGenericPromptByTipsId.GetConfig(promptId.ToString(), true);
	}

	public Nullable GetPromptInfoByRawId(string promptRawId)
	{
		return ConfigGenericPromptByTipsId.GetConfig(promptRawId, true);
	}

	public TableTextArgNew GetPromptMainTextObjByRawId(string promptRawId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		GenericPrompt value = GetPromptInfoByRawId(promptRawId).Value;
		return new TableTextArgNew(value.TipsText);
	}

	public Nullable GetPromptTypeInfo(int typeId)
	{
		return ConfigGenericPromptTypesByTypeId.GetConfig(typeId, true);
	}

	public int GetPriority(IPromptParamHub prompt)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		GenericPromptTypes value;
		if (!prompt.PromptId.HasValue)
		{
			value = GetPromptTypeInfo(prompt.TypeId).Value;
			return value.Priority;
		}
		GenericPrompt value2 = GetPromptInfo(prompt.PromptId.Value).Value;
		int priority = value2.Priority;
		if (priority == 0)
		{
			value = GetPromptTypeInfo(prompt.TypeId).Value;
			return value.Priority;
		}
		return priority;
	}

	public static GenericPromptConfig GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new GenericPromptConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GenericPromptConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
