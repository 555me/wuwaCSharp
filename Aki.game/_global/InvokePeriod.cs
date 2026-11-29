using System;
using System.Collections.Generic;

public class InvokePeriod(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private long[] SourceBuffIds = Array.Empty<long>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null || extraEffectParameters_.Length == 0 || string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			SourceBuffIds = Array.Empty<long>();
			return;
		}
		string[] array = extraEffectParameters_[0].Split('#');
		SourceBuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			SourceBuffIds[i] = long.Parse(array[i]);
		}
	}

	public override object? OnExecute(params object[] args)
	{
		Entity? exactOwnerEntity = ExactOwnerEntity;
		List<BaseBuffComponent> list = ((exactOwnerEntity != null) ? exactOwnerEntity.CheckGetComponent<BaseBuffComponent>() : null)?.GetTargetComponents<BaseBuffComponent>(EComponent.BaseBuffComponent) ?? new List<BaseBuffComponent>();
		for (int i = 0; i < list.Count; i++)
		{
			BaseBuffComponent baseBuffComponent = list[i];
			if (baseBuffComponent == null)
			{
				continue;
			}
			for (int j = 0; j < SourceBuffIds.Length; j++)
			{
				ActiveBuffInternal buffById = baseBuffComponent.GetBuffById(SourceBuffIds[j]);
				if (buffById != null && buffById.IsValid() && buffById.IsActive())
				{
					baseBuffComponent.ApplyPeriodExecution(buffById);
				}
			}
		}
		return null;
	}
}
