using System;
using System.Collections.Generic;
using Aki.Protocol;
using Cysharp.Threading.Tasks;

public class FloroRanchDayActionSettleTask : FloroRanchDailyTaskBase
{
	private readonly FRUnitActions DayActionData;

	public FloroRanchDayActionSettleTask(FRUnitActions dayActionData)
	{
		DayActionData = dayActionData;
	}

	protected override void OnExecute()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith(FloroRanchEntityActionSystem.ExecuteActionList(new List<FloroRanchUnitActionMsg>((IEnumerable<FloroRanchUnitActionMsg>)DayActionData.UnitActions)), (Action)(() =>
		{
			AsyncComplete();
		}));
	}
}
