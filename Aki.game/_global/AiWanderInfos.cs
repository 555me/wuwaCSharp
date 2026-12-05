using System;
using System.Collections.Generic;
using Aki.Config;

public class AiWanderInfos
{
	public Nullable AiWander;

	public List<AiBattleWanderGroup>? AiBattleWanderGroups;

	public int CurrentBattleWanderIndex;

	private float? OverrideBattleWanderTimeMin;

	private float? OverrideBattleWanderTimeMax;

	public float BattleWanderAddTime;

	public void SetOverrideBattleWanderTime(float min, float max)
	{
		OverrideBattleWanderTimeMin = min;
		OverrideBattleWanderTimeMax = max;
	}

	public AiBattleWanderGroup GetCurrentBattleWander()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		return AiBattleWanderGroups[CurrentBattleWanderIndex];
	}

	public double RandomBattleWanderEndTime()
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		if (OverrideBattleWanderTimeMin.HasValue && OverrideBattleWanderTimeMin <= OverrideBattleWanderTimeMax)
		{
			return MathUtils.Instance.GetRandomRange((double)OverrideBattleWanderTimeMin.Value, (double)OverrideBattleWanderTimeMax.Value);
		}
		AiBattleWanderGroup currentBattleWander = GetCurrentBattleWander();
		Nullable sumWanderTime = currentBattleWander.SumWanderTime;
		MathUtils instance = MathUtils.Instance;
		FloatRange value = sumWanderTime.Value;
		double num = value.Min;
		value = sumWanderTime.Value;
		return instance.GetRandomRange(num, (double)value.Max);
	}
}
