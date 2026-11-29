using System;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

public class FloroRanchDayStartTask : FloroRanchDailyTaskBase
{
	private readonly FloroRanchDayStart DayStartData;

	public FloroRanchDayStartTask(FloroRanchDayStart dayStartData)
	{
		DayStartData = dayStartData;
	}

	protected override void OnExecute()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(FloroRanchEntityActionSystem.DayStart(DayStartData), (Action)(() =>
		{
			AsyncComplete();
		}));
	}
}
