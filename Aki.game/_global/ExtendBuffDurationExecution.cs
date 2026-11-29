using System;

public class ExtendBuffDurationExecution(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	private long[] BuffIds = Array.Empty<long>();

	private float[]? ExtendRatio;

	private float[]? ExtendMagnitude;

	private float[]? DurationLimit;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			return;
		}
		if (extraEffectParameters_.Length != 0 && !string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			TargetType = (EExecutionTargetType)int.Parse(extraEffectParameters_[0]);
		}
		if (extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array = extraEffectParameters_[1].Split('#');
			BuffIds = new long[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				BuffIds[i] = long.Parse(array[i]);
			}
		}
		else
		{
			BuffIds = Array.Empty<long>();
		}
		if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array2 = extraEffectParameters_[2].Split('#');
			DurationLimit = new float[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				DurationLimit[j] = float.Parse(array2[j]);
			}
		}
		else
		{
			DurationLimit = null;
		}
		ExtendRatio = parameters.ExtraEffectGrowParameters1;
		ExtendMagnitude = parameters.ExtraEffectGrowParameters2;
	}

	public override object? OnExecute(params object[] args)
	{
		IBuffComponent effectTarget = GetEffectTarget();
		if (effectTarget == null || !effectTarget.HasBuffAuthority())
		{
			return null;
		}
		float num = AbilityUtils.GetLevelValue(ExtendRatio, Level, 0f) * 0.0001f;
		float num2 = AbilityUtils.GetLevelValue(ExtendMagnitude, Level, 0f) * (float)TimeUtil.Instance.Millisecond;
		long[] buffIds = BuffIds;
		foreach (long buffId in buffIds)
		{
			ActiveBuffInternal buffById = effectTarget.GetBuffById(buffId);
			if (buffById == null)
			{
				continue;
			}
			float remainDuration = buffById.GetRemainDuration();
			if (remainDuration > 0f)
			{
				float num3 = Math.Max(remainDuration * (1f + num) + num2, 0.0001f);
				if (DurationLimit != null && DurationLimit.Length != 0 && DurationLimit[0] > 0f)
				{
					num3 = Math.Max(num3, DurationLimit[0] * (float)TimeUtil.Instance.Millisecond);
				}
				if (DurationLimit != null && DurationLimit.Length > 1 && DurationLimit[1] > 0f)
				{
					num3 = Math.Min(num3, DurationLimit[1] * (float)TimeUtil.Instance.Millisecond);
				}
				buffById.SetDuration(num3);
			}
		}
		return null;
	}
}
