using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

public class FloroRanchDaySalarySettleTask : FloroRanchDailyTaskBase
{
	private readonly FloroRanchWageSettleTask WageSettleData;

	public FloroRanchDaySalarySettleTask(FloroRanchWageSettleTask wageSettleData)
	{
		WageSettleData = wageSettleData;
	}

	protected override void OnExecute()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(FloroRanchEntityActionSystem.ExecuteWageSettleAction(WageSettleData), (Action)(() =>
		{
			AsyncComplete();
		}));
	}
}
