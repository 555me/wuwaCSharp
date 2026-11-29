using System;
using System.Collections.Generic;

public class ChangeBuffStackCount(RequireAndLimits requireAndLimits) : PeriodExecution(requireAndLimits)
{
	protected long[] BuffIds = Array.Empty<long>();

	protected int[] StackChange = Array.Empty<int>();

	protected EBuffStackDurationOverride[] StackDurationRefreshPolicy = Array.Empty<EBuffStackDurationOverride>();

	protected EBuffStackPeriodResetOverride[] StackPeriodResetPolicy = Array.Empty<EBuffStackPeriodResetOverride>();

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		if (extraEffectParameters_ == null)
		{
			BuffIds = Array.Empty<long>();
			StackChange = Array.Empty<int>();
			StackDurationRefreshPolicy = Array.Empty<EBuffStackDurationOverride>();
			StackPeriodResetPolicy = Array.Empty<EBuffStackPeriodResetOverride>();
			return;
		}
		if (extraEffectParameters_.Length != 0 && !string.IsNullOrEmpty(extraEffectParameters_[0]))
		{
			string[] array = extraEffectParameters_[0].Split('#');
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
		if (extraEffectParameters_.Length > 1 && !string.IsNullOrEmpty(extraEffectParameters_[1]))
		{
			string[] array2 = extraEffectParameters_[1].Split('#');
			StackChange = new int[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				StackChange[j] = int.Parse(array2[j]);
			}
		}
		else
		{
			StackChange = Array.Empty<int>();
		}
		if (extraEffectParameters_.Length > 2 && !string.IsNullOrEmpty(extraEffectParameters_[2]))
		{
			string[] array3 = extraEffectParameters_[2].Split('#');
			StackDurationRefreshPolicy = new EBuffStackDurationOverride[array3.Length];
			for (int k = 0; k < array3.Length; k++)
			{
				StackDurationRefreshPolicy[k] = (EBuffStackDurationOverride)int.Parse(array3[k]);
			}
		}
		else
		{
			StackDurationRefreshPolicy = Array.Empty<EBuffStackDurationOverride>();
		}
		if (extraEffectParameters_.Length > 3 && !string.IsNullOrEmpty(extraEffectParameters_[3]))
		{
			string[] array4 = extraEffectParameters_[3].Split('#');
			StackPeriodResetPolicy = new EBuffStackPeriodResetOverride[array4.Length];
			for (int l = 0; l < array4.Length; l++)
			{
				StackPeriodResetPolicy[l] = (EBuffStackPeriodResetOverride)int.Parse(array4[l]);
			}
		}
		else
		{
			StackPeriodResetPolicy = Array.Empty<EBuffStackPeriodResetOverride>();
		}
	}

	public override object? OnExecute(params object[] args)
	{
		for (int i = 0; i < BuffIds.Length; i++)
		{
			int stackChange = ((i < StackChange.Length) ? StackChange[i] : 0);
			EBuffStackDurationOverride stackDurationRefreshPolicy = ((i < StackDurationRefreshPolicy.Length) ? StackDurationRefreshPolicy[i] : EBuffStackDurationOverride.Default);
			EBuffStackPeriodResetOverride stackPeriodResetPolicy = ((i < StackPeriodResetPolicy.Length) ? StackPeriodResetPolicy[i] : EBuffStackPeriodResetOverride.Default);
			OwnerBuffComponent?.ChangeBuffStack(BuffIds[i], stackDurationRefreshPolicy, stackPeriodResetPolicy, stackChange, "buff 79号额外效果", Buff?.InstigatorId);
		}
		return null;
	}

	public override string GetDebugEffectString()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < BuffIds.Length; i++)
		{
			int value = ((i < StackChange.Length) ? StackChange[i] : 0);
			EBuffStackDurationOverride eBuffStackDurationOverride = ((i < StackDurationRefreshPolicy.Length) ? StackDurationRefreshPolicy[i] : EBuffStackDurationOverride.Default);
			EBuffStackPeriodResetOverride eBuffStackPeriodResetOverride = ((i < StackPeriodResetPolicy.Length) ? StackPeriodResetPolicy[i] : EBuffStackPeriodResetOverride.Default);
			string item = $"buff{BuffIds[i]} 层数更改{value} 持续时间是否刷新:{((eBuffStackDurationOverride != EBuffStackDurationOverride.Default) ? "不刷新" : "读取buff配置")} 周期是否刷新: {((eBuffStackPeriodResetOverride != EBuffStackPeriodResetOverride.Default) ? "不刷新" : "读取buff配置")}";
			list.Add(item);
		}
		return string.Join("\n", list);
	}
}
