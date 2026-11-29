using System;
using System.Collections.Generic;
using Aki.Protocol;

public class SnapModifier : IStaticVariableResetter
{
	private static EExtraEffectId[]? _snapModifyEffectIds;

	private static List<Dictionary<EAttributeType, float>>? _resultMapPool;

	private static List<List<SnapModifyBuffEffect>>? _effectListPool;

	private static EExtraEffectId[] SnapModifyEffectIds => _snapModifyEffectIds;

	static SnapModifier()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_snapModifyEffectIds = new EExtraEffectId[2]
		{
			EExtraEffectId.ModifySnapshotBeforeCalculation,
			EExtraEffectId.ShieldModifySnapshot
		};
		_resultMapPool = new List<Dictionary<EAttributeType, float>>();
		_effectListPool = new List<List<SnapModifyBuffEffect>>();
	}

	public static void ResetStaticDefaultValue()
	{
		_snapModifyEffectIds = null;
		_resultMapPool = null;
		_effectListPool = null;
	}

	private static Dictionary<EAttributeType, float> RentResultMap()
	{
		List<Dictionary<EAttributeType, float>> resultMapPool = _resultMapPool;
		if (resultMapPool == null || resultMapPool.Count == 0)
		{
			return new Dictionary<EAttributeType, float>();
		}
		Dictionary<EAttributeType, float> result = resultMapPool[resultMapPool.Count - 1];
		resultMapPool.RemoveAt(resultMapPool.Count - 1);
		return result;
	}

	private static void ReturnResultMap(Dictionary<EAttributeType, float> map)
	{
		map.Clear();
		_resultMapPool?.Add(map);
	}

	private static List<SnapModifyBuffEffect> RentEffectList()
	{
		List<List<SnapModifyBuffEffect>> effectListPool = _effectListPool;
		if (effectListPool == null || effectListPool.Count == 0)
		{
			return new List<SnapModifyBuffEffect>();
		}
		List<SnapModifyBuffEffect> result = effectListPool[effectListPool.Count - 1];
		effectListPool.RemoveAt(effectListPool.Count - 1);
		return result;
	}

	private static void ReturnEffectList(List<SnapModifyBuffEffect> list)
	{
		list.Clear();
		_effectListPool?.Add(list);
	}

	private static void PrepareModify(RequirementPayload requirements, SnapshotPayload snapshots, bool isCheckCritical)
	{
		ExtraEffectManager buffEffectManager = snapshots.Attacker.OwnerBuffComponent.BuffEffectManager;
		ExtraEffectManager buffEffectManager2 = snapshots.Target.OwnerBuffComponent.BuffEffectManager;
		bool flag = buffEffectManager.HasAnyById(SnapModifyEffectIds);
		bool flag2 = buffEffectManager2.HasAnyById(SnapModifyEffectIds);
		if (flag || flag2)
		{
			Dictionary<EAttributeType, float> dictionary = RentResultMap();
			Dictionary<EAttributeType, float> dictionary2 = RentResultMap();
			if (flag)
			{
				CalculateModifyMap(requirements, snapshots, dictionary, buffEffectManager, ESnapTargetType.AttackerToAttacker, isCheckCritical);
				CalculateModifyMap(requirements, snapshots, dictionary2, buffEffectManager, ESnapTargetType.AttackerToTarget, isCheckCritical);
			}
			if (flag2)
			{
				CalculateModifyMap(requirements, snapshots, dictionary, buffEffectManager2, ESnapTargetType.TargetToAttacker, isCheckCritical);
				CalculateModifyMap(requirements, snapshots, dictionary2, buffEffectManager2, ESnapTargetType.TargetToTarget, isCheckCritical);
			}
			ModifySnapshot(dictionary, snapshots.AttackerSnapshot);
			ModifySnapshot(dictionary2, snapshots.TargetSnapshot);
			ReturnResultMap(dictionary);
			ReturnResultMap(dictionary2);
		}
	}

	public static void PreCriticalModify(RequirementPayload requirements, SnapshotPayload snapshots)
	{
		PrepareModify(requirements, snapshots, isCheckCritical: false);
	}

	public static void PostCriticalModify(RequirementPayload requirements, SnapshotPayload snapshots)
	{
		PrepareModify(requirements, snapshots, isCheckCritical: true);
	}

	private static void CalculateModifyMap(RequirementPayload requires, SnapshotPayload snapshots, Dictionary<EAttributeType, float> resultMap, ExtraEffectManager holder, ESnapTargetType targetType, bool isCheckCritical)
	{
		IBuffComponent opponent = null;
		switch (targetType)
		{
		case ESnapTargetType.AttackerToAttacker:
		case ESnapTargetType.AttackerToTarget:
			opponent = snapshots.Target.OwnerBuffComponent;
			break;
		case ESnapTargetType.TargetToAttacker:
		case ESnapTargetType.TargetToTarget:
			opponent = snapshots.Attacker.OwnerBuffComponent;
			break;
		}
		List<SnapModifyBuffEffect> list = RentEffectList();
		holder.CollectById(SnapModifyEffectIds, list);
		foreach (SnapModifyBuffEffect item in list)
		{
			if (item.TargetType == targetType && item.NeedCheckCritical == isCheckCritical)
			{
				item.TryExecuteSnap(requires, opponent, resultMap, snapshots);
			}
		}
		ReturnEffectList(list);
	}

	private static void ModifySnapshot(Dictionary<EAttributeType, float> resultMap, AttributeSnapshot snapshot)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (attrId, num2) in resultMap)
		{
			snapshot.SetCurrentValue(attrId, snapshot.GetCurrentValue(attrId) + num2);
		}
	}
}
