using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.NewWorld.Character.Custom.Components;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Explore;

public class MotorcycleHookDetectRestriction : IStaticVariableResetter
{
	public static HashSet<int>? MotorcycleHookSkillIds;

	private static Dictionary<int, EHookInteractType>? MotorcycleHookSkillIdToType;

	private bool Disabled;

	private readonly HashSet<int> DisabledSkillIds = new HashSet<int>();

	private readonly HashSet<EHookInteractType> EnabledTypes;

	private readonly Func<MotorcycleExploreComponent?> GetExploreComponent;

	static MotorcycleHookDetectRestriction()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		MotorcycleHookSkillIds = new HashSet<int> { 10001027, 10001028, 10001029, 10001006, 10002001, 10001035 };
		MotorcycleHookSkillIdToType = new Dictionary<int, EHookInteractType>
		{
			[10001027] = (EHookInteractType)0,
			[10001028] = (EHookInteractType)12,
			[10001029] = (EHookInteractType)10,
			[10001006] = (EHookInteractType)14,
			[10002001] = (EHookInteractType)16,
			[10001035] = (EHookInteractType)3
		};
	}

	public static void ResetStaticDefaultValue()
	{
		MotorcycleHookSkillIds = null;
		MotorcycleHookSkillIdToType = null;
	}

	public MotorcycleHookDetectRestriction(Func<MotorcycleExploreComponent?> getExploreComponent)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EHookInteractType> hashSet = new HashSet<EHookInteractType>();
		foreach (EHookInteractType value in MotorcycleHookSkillIdToType.Values)
		{
			hashSet.Add(value);
		}
		EnabledTypes = hashSet;
		base._002Ector();
		GetExploreComponent = getExploreComponent;
	}

	public bool SetDisabled(bool disabled, string reason)
	{
		if (Disabled == disabled)
		{
			return false;
		}
		Disabled = disabled;
		if (disabled)
		{
			ClearActiveTarget(reason);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Disabled", disabled);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)29, (ELogAuthor)80, "[MotorcycleHookDetectRestriction] 设置钩锁探测禁用状态", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public bool IsDisabled()
	{
		if (!Disabled)
		{
			return AreAllSkillIdsDisabled();
		}
		return true;
	}

	public bool CanHandleSkillId(int skillId)
	{
		return MotorcycleHookSkillIdToType.ContainsKey(skillId);
	}

	public bool SetDisabledBySkillId(int skillId, bool disabled, string reason)
	{
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		if (!MotorcycleHookSkillIdToType.TryGetValue(skillId, out var value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("SkillId", skillId);
			buffer[1] = ("Disabled", disabled);
			buffer[2] = ("Reason", reason);
			instance.Warn((ELogModule)29, (ELogAuthor)80, "[MotorcycleHookDetectRestriction] 设置技能钩锁探测禁用状态失败, 技能Id未映射钩锁类型", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (DisabledSkillIds.Contains(skillId) == disabled)
		{
			return false;
		}
		if (disabled)
		{
			DisabledSkillIds.Add(skillId);
			EnabledTypes.Remove(value);
			if (IsDisabled())
			{
				ClearActiveTarget(reason);
			}
			else
			{
				ClearTargetByType(value, reason);
			}
		}
		else
		{
			DisabledSkillIds.Remove(skillId);
			EnabledTypes.Add(value);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
		buffer2[0] = ("SkillId", skillId);
		buffer2[1] = ("HookType", value);
		buffer2[2] = ("Disabled", disabled);
		buffer2[3] = ("AllDisabled", AreAllSkillIdsDisabled());
		buffer2[4] = ("Reason", reason);
		instance2.Info((ELogModule)29, (ELogAuthor)80, "[MotorcycleHookDetectRestriction] 设置技能钩锁探测禁用状态", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public bool ClearSkillIdRestrictions(string reason)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (DisabledSkillIds.Count == 0)
		{
			return false;
		}
		DisabledSkillIds.Clear();
		foreach (EHookInteractType value in MotorcycleHookSkillIdToType.Values)
		{
			EnabledTypes.Add(value);
		}
		Log.Instance.Info((ELogModule)29, (ELogAuthor)80, "[MotorcycleHookDetectRestriction] 清空局部钩锁探测屏蔽", new ReadOnlySpan<(string, object)>(("Reason", (object)reason)));
		return true;
	}

	public HashSet<EHookInteractType> GetEnabledTypes()
	{
		return EnabledTypes;
	}

	public bool IsTypeDisabled(EHookInteractType hookType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return !EnabledTypes.Contains(hookType);
	}

	private bool AreAllSkillIdsDisabled()
	{
		foreach (int motorcycleHookSkillId in MotorcycleHookSkillIds)
		{
			if (!DisabledSkillIds.Contains(motorcycleHookSkillId))
			{
				return false;
			}
		}
		return true;
	}

	private void ClearActiveTarget(string reason)
	{
		GetExploreComponent()?.ClearDetectedTarget(reason);
	}

	private void ClearTargetByType(EHookInteractType hookType, string reason)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		MotorcycleExploreComponent motorcycleExploreComponent = GetExploreComponent();
		GrapplingHookPointComponent? grapplingHookPointComponent = motorcycleExploreComponent?.FocusTarget;
		if (grapplingHookPointComponent != null && grapplingHookPointComponent.GetHookInteractType() == (Nullable)hookType)
		{
			motorcycleExploreComponent?.ClearDetectedTarget(reason);
		}
	}
}
