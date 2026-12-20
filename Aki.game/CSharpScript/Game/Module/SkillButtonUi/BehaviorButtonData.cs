using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Module.SkillButtonUi;

public class BehaviorButtonData
{
	private static readonly IReadOnlyDictionary<EBehaviorType, string> MotorcycleActionNames = new Dictionary<EBehaviorType, string>
	{
		[EBehaviorType.Aim] = "载具视角切换",
		[EBehaviorType.LockTarget] = "载具锁定目标"
	};

	[StaticVariableRuleIgnore]
	private static readonly IReadOnlyDictionary<EBehaviorType, string> MechaActionNames = new Dictionary<EBehaviorType, string>
	{
		[EBehaviorType.ChangePhantom] = "机甲探索工具",
		[EBehaviorType.MechaStunt] = "机甲特技"
	};

	public EntityHandle? EntityHandle;

	public Nullable Config;

	private CreatureDataComponent? CreatureDataComponent;

	private BaseTagComponent? GameplayTagComponent;

	private BaseSkillComponent? CharacterSkillComponent;

	public bool IsCurEntity;

	public int ButtonType;

	public string ActionName = "";

	public EInputAction InputAction = EInputAction.None;

	public Nullable RoleConfig;

	private SSkillInfo? SkillConfig;

	public int SkillId;

	public int DefaultSkillId;

	public Dictionary<int, int>? SkillIdTagMap = new Dictionary<int, int>();

	private int SkillIdTagId;

	public int[]? SkillIconTagIds;

	private int SkillIconTagId;

	public string? SkillTexturePath = "";

	public string? SkillIconName = "";

	public Dictionary<int, int> DynamicEffectTagIdMap = new Dictionary<int, int>();

	public int DynamicEffectId;

	public int State;

	public List<string>? SkillIconPathList;

	public readonly List<int> DisableTagIds = new List<int>();

	public readonly Dictionary<int, HashSet<int>> DisableSkillIdTagIds = new Dictionary<int, HashSet<int>>();

	public readonly List<int> VisibleTagIds = new List<int>();

	public readonly List<int> HiddenTagIds = new List<int>();

	public bool IsEnableInternal;

	public bool IsVisibleInternal;

	public void Refresh(EntityHandle entityHandle, BehaviorCommonButton config)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle = entityHandle;
		Config = config;
		WorldEntity entity = entityHandle.Entity;
		InputAction = (EInputAction)(byte)config.ActionType;
		ButtonType = config.ButtonType;
		ActionName = InputAction.Name;
		DefaultSkillId = config.SkillId;
		GameplayTagComponent = ((Entity)entity).GetComponent<BaseTagComponent>();
		CreatureDataComponent = ((Entity)entity).GetComponent<CreatureDataComponent>();
		CharacterSkillComponent = ((Entity)entity).GetComponent<BaseSkillComponent>();
		State = 0;
		SkillIconPathList = new List<string>();
		if (config.SkillIconsLength > 0)
		{
			foreach (string item in config.SkillIconsIter())
			{
				SkillIconPathList.Add(item);
			}
		}
		RoleConfig = CreatureDataComponent?.GetRoleConfig();
		RefreshTag();
		RefreshSkillId();
		RefreshDynamicEffect();
		RefreshIsEnable();
		RefreshIsVisible();
		RefreshSkillTexturePath();
	}

	private void RefreshTag()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		DisableTagIds.Clear();
		DisableSkillIdTagIds.Clear();
		VisibleTagIds.Clear();
		HiddenTagIds.Clear();
		BehaviorCommonButton value = Config.Value;
		int[] array = value.HiddenTags();
		foreach (int item in array)
		{
			HiddenTagIds.Add(item);
		}
		value = Config.Value;
		array = value.VisibleTags();
		foreach (int item2 in array)
		{
			VisibleTagIds.Add(item2);
		}
		value = Config.Value;
		array = value.DisableTags();
		foreach (int item3 in array)
		{
			DisableTagIds.Add(item3);
		}
		value = Config.Value;
		foreach (KeyValuePair<int, IntArray> item6 in value.DisableSkillIdTags())
		{
			int key = item6.Key;
			IntArray value2 = item6.Value;
			if (value2.ArrayIntLength > 0)
			{
				if (!DisableSkillIdTagIds.TryGetValue(key, out HashSet<int> value3))
				{
					value3 = new HashSet<int>();
					DisableSkillIdTagIds[key] = value3;
				}
				for (int j = 0; j < value2.ArrayIntLength; j++)
				{
					int item4 = value2.ArrayInt(j);
					value3.Add(item4);
				}
			}
		}
		List<int> list = new List<int>();
		value = Config.Value;
		array = value.SkillIconTags();
		foreach (int item5 in array)
		{
			list.Add(item5);
		}
		SkillIconTagIds = list.ToArray();
		SkillIdTagMap.Clear();
		value = Config.Value;
		foreach (KeyValuePair<int, int> item7 in value.SkillIdTagMap())
		{
			SkillIdTagMap[item7.Key] = item7.Value;
		}
		DynamicEffectTagIdMap.Clear();
		value = Config.Value;
		foreach (KeyValuePair<int, int> item8 in value.DynamicEffectTagMap())
		{
			DynamicEffectTagIdMap[item8.Key] = item8.Value;
		}
	}

	public void RefreshSkillId()
	{
		int skillId = SkillId;
		SkillId = DefaultSkillId;
		SkillIdTagId = 0;
		foreach (KeyValuePair<int, int> item in SkillIdTagMap)
		{
			int key = item.Key;
			int value = item.Value;
			if (ContainTagId(key))
			{
				SkillId = value;
				SkillIdTagId = key;
				break;
			}
		}
		if (skillId != SkillId)
		{
			RefreshSkillInfo();
		}
	}

	private void RefreshSkillInfo()
	{
		if (SkillId == 0)
		{
			SkillConfig = null;
		}
		else
		{
			SkillConfig = CharacterSkillComponent.GetSkillInfo(SkillId);
		}
	}

	public void RefreshIsEnable()
	{
		foreach (int disableTagId in DisableTagIds)
		{
			if (ContainTagId(disableTagId))
			{
				IsEnableInternal = false;
				return;
			}
		}
		if (SkillId != 0)
		{
			foreach (KeyValuePair<int, HashSet<int>> disableSkillIdTagId in DisableSkillIdTagIds)
			{
				int key = disableSkillIdTagId.Key;
				HashSet<int> value = disableSkillIdTagId.Value;
				if (ContainTagId(key) && value.Contains(SkillId))
				{
					IsEnableInternal = false;
					return;
				}
			}
		}
		IsEnableInternal = true;
	}

	public void RefreshIsVisible()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (VisibleTagIds.Count > 0)
		{
			foreach (int visibleTagId in VisibleTagIds)
			{
				if (ContainTagId(visibleTagId))
				{
					IsVisibleInternal = true;
					return;
				}
			}
		}
		if (ButtonType == 101)
		{
			ref Nullable roleConfig = ref RoleConfig;
			if (roleConfig.HasValue)
			{
				RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
				if (valueOrDefault.IsAim)
				{
					goto IL_00a3;
				}
			}
			BattleUiMotorcycleData? motorcycleData = BattleUiModel.Instance.MotorcycleData;
			if (motorcycleData == null || !motorcycleData.IsDriving)
			{
				IsVisibleInternal = false;
				return;
			}
		}
		goto IL_00a3;
		IL_00a3:
		foreach (int hiddenTagId in HiddenTagIds)
		{
			if (ContainTagId(hiddenTagId))
			{
				IsVisibleInternal = false;
				return;
			}
		}
		IsVisibleInternal = true;
	}

	public void RefreshSkillTexturePath()
	{
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		SkillIconTagId = 0;
		if (SkillIconTagIds != null && SkillIconTagIds.Length != 0)
		{
			int[] skillIconTagIds = SkillIconTagIds;
			foreach (int tagId in skillIconTagIds)
			{
				if (ContainTagId(tagId) && RefreshSkillTexturePathBySkillIconTagInner(tagId))
				{
					return;
				}
			}
		}
		SkillIconName = null;
		if (SkillId == 0 && SkillIconPathList != null)
		{
			SkillTexturePath = ListExtensions.GetValueOrDefault<string>((IReadOnlyList<string>)SkillIconPathList, State);
			return;
		}
		SSkillInfo skillConfig = SkillConfig;
		if ((UnrealScriptStructProxy)(object)skillConfig == (UnrealScriptStructProxy)null)
		{
			SkillTexturePath = null;
			return;
		}
		FSoftObjectPath skillIcon = skillConfig.SkillIcon;
		if ((UnrealScriptStructProxy)(object)skillIcon == (UnrealScriptStructProxy)null)
		{
			SkillTexturePath = null;
			return;
		}
		FName assetPathName = skillIcon.AssetPathName;
		if (FNameUtil.IsNothing(assetPathName))
		{
			SkillTexturePath = null;
		}
		else
		{
			SkillTexturePath = ((object)assetPathName/*cast due to constrained. prefix*/).ToString();
		}
	}

	public void RefreshDynamicEffect()
	{
		foreach (KeyValuePair<int, int> item in DynamicEffectTagIdMap)
		{
			int key = item.Key;
			int value = item.Value;
			if (ContainTagId(key))
			{
				DynamicEffectId = value;
				return;
			}
		}
		DynamicEffectId = 0;
	}

	private bool ContainTagId(int tagId)
	{
		if (GameplayTagComponent == null)
		{
			return false;
		}
		return GameplayTagComponent.HasTag(tagId);
	}

	public void RefreshSkillTexturePathBySkillIconTag(int tagId)
	{
		if (SkillIconTagId != 0)
		{
			RefreshSkillTexturePath();
		}
		else
		{
			RefreshSkillTexturePathBySkillIconTagInner(tagId);
		}
	}

	private bool RefreshSkillTexturePathBySkillIconTagInner(int tagId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable skillIconConfigByTag = SkillButtonConfig.Instance.GetSkillIconConfigByTag(tagId);
		if (!skillIconConfigByTag.HasValue)
		{
			return false;
		}
		SkillIcon value = skillIconConfigByTag.Value;
		string iconPath = value.IconPath;
		value = skillIconConfigByTag.Value;
		SkillIconName = value.Name;
		if (StringUtils.IsEmpty(iconPath))
		{
			return false;
		}
		SkillTexturePath = iconPath;
		SkillIconTagId = tagId;
		return true;
	}

	public bool IsEnable()
	{
		return IsEnableInternal;
	}

	public int? GetSkillId()
	{
		return SkillId;
	}

	public Dictionary<int, HashSet<int>> GetDisableSkillIdTagIds()
	{
		return DisableSkillIdTagIds;
	}

	public void SetEnable(bool bEnable)
	{
		IsEnableInternal = bEnable;
	}

	public int GetButtonType()
	{
		return ButtonType;
	}

	public bool IsVisible()
	{
		return IsVisibleInternal;
	}

	public string? GetSkillTexturePath()
	{
		return SkillTexturePath;
	}

	public bool IsSkillIdChangeByTag()
	{
		return SkillIdTagId != 0;
	}

	public Nullable GetDynamicEffectConfig()
	{
		if (DynamicEffectId == 0)
		{
			return null;
		}
		return SkillButtonConfig.Instance.GetSkillButtonEffectConfig(DynamicEffectId);
	}

	public string? GetActionName()
	{
		if (MechaFunctionUtils.CurrentIsOnMecha() && MechaActionNames.TryGetValue((EBehaviorType)ButtonType, out string value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		if (BattleUiModel.Instance.MotorcycleData.IsDriving && MotorcycleActionNames.TryGetValue((EBehaviorType)ButtonType, out string value2) && !string.IsNullOrEmpty(value2))
		{
			return value2;
		}
		return ActionName;
	}
}
