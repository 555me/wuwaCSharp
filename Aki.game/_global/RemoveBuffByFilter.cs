using System;
using System.Collections.Generic;

public class RemoveBuffByFilter : PeriodExecution
{
	private ERemoveBuffFilterType FilterType;

	private HashSet<long>? KeepBuffIds;

	public RemoveBuffByFilter(RequireAndLimits requireAndLimits)
		: base(requireAndLimits)
	{
	}

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0)
		{
			FilterType = ERemoveBuffFilterType.OutsideList;
			KeepBuffIds = null;
			return;
		}
		FilterType = (ERemoveBuffFilterType)int.Parse(extraEffectParameters_[0]);
		if (FilterType != ERemoveBuffFilterType.OutsideList)
		{
			return;
		}
		if (extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array = extraEffectParameters_[1].Split('#');
			KeepBuffIds = new HashSet<long>();
			for (int i = 0; i < array.Length; i++)
			{
				KeepBuffIds.Add(long.Parse(array[i]));
			}
		}
		else
		{
			KeepBuffIds = new HashSet<long>();
		}
	}

	public override object? OnExecute(params object[] args)
	{
		if (OwnerBuffComponent == null)
		{
			CombatLog.Instance.Warn(CombatLog.EDebugModule.Buff, OwnerEntity, "buff:RemoveBuffsOutsideList失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		if (FilterType == ERemoveBuffFilterType.OutsideList)
		{
			IActiveBuff[] allBuffs = OwnerBuffComponent.GetAllBuffs();
			foreach (IActiveBuff activeBuff in allBuffs)
			{
				HashSet<long>? keepBuffIds = KeepBuffIds;
				if (keepBuffIds == null || !keepBuffIds.Contains(activeBuff.Id))
				{
					OwnerBuffComponent.RemoveBuff(activeBuff.Id, -1, "RemoveBuffsOutsideList");
				}
			}
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		return $"buff{BuffId} 移除列表外的其他buff{string.Join(",", KeepBuffIds ?? new HashSet<long>())}";
	}
}
