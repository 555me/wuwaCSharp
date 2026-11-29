using System;

public class ModifyBuffDurationOrPeriodByInstigator(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	protected long[] InvolvedBuffIds = Array.Empty<long>();

	protected float DurationRate;

	protected float PeriodRate;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		DurationRate = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters1, Level, 0f);
		PeriodRate = AbilityUtils.GetLevelValue(parameters.ExtraEffectGrowParameters2, Level, 0f);
		if (extraEffectParameters_ != null && extraEffectParameters_.Length != 0)
		{
			string[] array = extraEffectParameters_[0].Split('#');
			InvolvedBuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				InvolvedBuffIds[i] = long.Parse(array[i].Trim());
			}
		}
	}

	public override void OnCreated()
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null && (DurationRate != 0f || PeriodRate != 0f))
		{
			long[] involvedBuffIds = InvolvedBuffIds;
			foreach (long targetBuffId in involvedBuffIds)
			{
				ownerBuffComponent.AddBuffTimeModifier(targetBuffId, ActiveHandleId, PeriodRate, DurationRate, asInstigator: true);
			}
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null)
		{
			long[] involvedBuffIds = InvolvedBuffIds;
			foreach (long targetBuffId in involvedBuffIds)
			{
				ownerBuffComponent.RemoveBuffTimeModifier(targetBuffId, ActiveHandleId, asInstigator: true);
			}
		}
	}

	public override string GetDebugEffectString()
	{
		return string.Concat(string.Concat("修改由该持有者施加的buff" + string.Join(",", InvolvedBuffIds), $" 持续时间{((DurationRate >= 0f) ? "+" : "")}{(double)DurationRate * 0.01:F1}%"), $" 周期{((DurationRate >= 0f) ? "+" : "")}{(double)PeriodRate * 0.01:F1}%");
	}
}
