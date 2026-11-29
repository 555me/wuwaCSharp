using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.QuickHack;

public class QuickHackSkillInstance
{
	private Nullable Config;

	private readonly Dictionary<EQuickHackSkillCondition, QuickHackConditionInfo> ConditionMap = new Dictionary<EQuickHackSkillCondition, QuickHackConditionInfo>();

	private readonly List<QuickHackConditionInfo> ConditionInfos = new List<QuickHackConditionInfo>();

	private readonly List<QuickHackConditionInfo> TargetConditionInfos = new List<QuickHackConditionInfo>();

	private int UsageCount = -1;

	private QuickHackSkillConditionResult? CanUseResult;

	private readonly HashSet<Action<QuickHackSkillConditionResult>> OnCheckSkillCanUseSet = new HashSet<Action<QuickHackSkillConditionResult>>();

	private bool IsRegisterConditionListener;

	private List<EntityHandle>? TargetArray;

	public void Init(QuickHackSkill config)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		int usageCount = config.UsageCount;
		if (usageCount > 0)
		{
			UsageCount = usageCount;
			AddCondition(EQuickHackSkillCondition.CheckUsageCountEnough);
		}
		EQuickHackTargetType targetType = (EQuickHackTargetType)config.TargetType;
		if (targetType == EQuickHackTargetType.SceneItem)
		{
			AddCondition(EQuickHackSkillCondition.CheckAnySceneItemCanHack);
		}
		AddCondition(EQuickHackSkillCondition.CheckTargetTypeMatch);
		AddCondition(EQuickHackSkillCondition.CheckRamEnough);
		string extraConditionType = config.ExtraConditionType;
		if (!StringUtils.IsBlank(extraConditionType))
		{
			AddCondition((EQuickHackSkillCondition)Enum.Parse(typeof(EQuickHackSkillCondition), extraConditionType), config.ExtraConditionParamsIter(), config.ExtraConditionParamsLength);
		}
		List<EQuickHackSkillCondition> targetExtraConditions = QuickHackModel.Instance.ConditionHelper.GetTargetExtraConditions(targetType);
		if (targetExtraConditions == null)
		{
			return;
		}
		foreach (EQuickHackSkillCondition item in targetExtraConditions)
		{
			if (ConditionMap.TryGetValue(item, out QuickHackConditionInfo value))
			{
				TargetConditionInfos.Add(value);
			}
		}
	}

	private void AddCondition(EQuickHackSkillCondition type, IEnumerable<string>? extraParams = null, int paramsLength = 0)
	{
		if (!ConditionMap.ContainsKey(type))
		{
			QuickHackConditionInfo quickHackConditionInfo = new QuickHackConditionInfo(type, extraParams, paramsLength);
			ConditionMap[type] = quickHackConditionInfo;
			ConditionInfos.Add(quickHackConditionInfo);
		}
	}

	public void Clear()
	{
		OnCheckSkillCanUseSet.Clear();
		UnRegisterSkillCanUseListener();
	}

	public void RegisterSkillCanUseListener()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		if (!IsRegisterConditionListener)
		{
			IsRegisterConditionListener = true;
			CheckSkillCanUse();
			QuickHackModel.Instance.ConditionHelper.RegisterConditionsListener(ConditionMap.Keys, OnReceiveConditionEvent);
		}
	}

	public void UnRegisterSkillCanUseListener()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Expected Obj, but got Unknown
		if (IsRegisterConditionListener)
		{
			IsRegisterConditionListener = false;
			QuickHackModel.Instance.ConditionHelper.UnRegisterConditionsListener(ConditionMap.Keys, OnReceiveConditionEvent);
		}
	}

	public QuickHackSkill GetConfig()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return Config.Value;
	}

	public int GetUsageCount()
	{
		return UsageCount;
	}

	public void ReduceUsageCount()
	{
		if (UsageCount > 0)
		{
			UsageCount--;
			CheckSkillCanUse();
		}
	}

	public QuickHackSkillConditionResult GetSkillCanUseInfo()
	{
		return CanUseResult;
	}

	public bool CheckTargetExtraConditions(EntityHandle target)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (TargetConditionInfos.Count <= 0)
		{
			return true;
		}
		if (TargetArray != null)
		{
			TargetArray.Clear();
		}
		else
		{
			TargetArray = new List<EntityHandle>();
		}
		TargetArray.Add(target);
		QuickHackSkillConditionHelper? conditionHelper = QuickHackModel.Instance.ConditionHelper;
		List<QuickHackConditionInfo> targetConditionInfos = TargetConditionInfos;
		QuickHackSkill value = Config.Value;
		return conditionHelper.CheckConditions(targetConditionInfos, this, (EQuickHackTargetType)value.TargetType, TargetArray).IsSuccess;
	}

	public void CheckSkillCanUse()
	{
		QuickHackModel instance = QuickHackModel.Instance;
		IQuickHackLockTargetInfo quickHackLockTargetInfo = instance.TargetSelector?.GetLockTargetInfo();
		CanUseResult = instance.ConditionHelper.CheckConditions(ConditionInfos, this, quickHackLockTargetInfo?.HackType, quickHackLockTargetInfo?.Targets);
		foreach (Action<QuickHackSkillConditionResult> item in OnCheckSkillCanUseSet)
		{
			item(CanUseResult);
		}
	}

	private void OnReceiveConditionEvent(params object[] args)
	{
		CheckSkillCanUse();
	}

	public void RegisterOnCheckSkillCanUse(Action<QuickHackSkillConditionResult> onCheckSkillCanUse)
	{
		OnCheckSkillCanUseSet.Add(onCheckSkillCanUse);
	}

	public void UnRegisterOnCheckSkillCanUse(Action<QuickHackSkillConditionResult> onCheckSkillCanUse)
	{
		OnCheckSkillCanUseSet.Remove(onCheckSkillCanUse);
	}
}
