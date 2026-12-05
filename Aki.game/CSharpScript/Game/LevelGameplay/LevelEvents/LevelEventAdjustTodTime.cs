using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventAdjustTodTime : LevelEventBase
{
	public LevelEventAdjustTodTime(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		if ((context.Type != EGeneralContextType.GeneralLogicTree || (int)(context as GeneralLogicTreeContext).BtType != 3) && context.Type != EGeneralContextType.GmLevelAction)
		{
			FinishExecute(value: true);
			return;
		}
		AdjustTodTime val = (AdjustTodTime)(object)((inParams is AdjustTodTime) ? inParams : null);
		double setSecond = TodDayTime.ConvertFromHourMinute(val.Hour, val.Min);
		if (setSecond < 0.0)
		{
			FinishExecute(value: false);
			return;
		}
		if (!val.ShowUi)
		{
			TimeOfDayController.Instance.AdjustTime(setSecond, (SceneDateUpdateReason)1);
			FinishExecute(value: true);
			return;
		}
		UiManager.Instance.ResetToBattleView((bool success) =>
		{
			if (success)
			{
				UiManager.Instance.OpenView(EUiViewName.TimeOfDaySecondView, null, (bool result, int _) =>
				{
					if (result)
					{
						EventSystem.Instance.Emit<double, double, Action>(EEventName.AdjustTimeInAnim, TimeOfDayModel.Instance.GameTime.Second, setSecond, () =>
						{
							FinishExecute(value: true);
						});
					}
					else
					{
						TimeOfDayController.Instance.AdjustTime(setSecond, (SceneDateUpdateReason)1);
						FinishExecute(value: true);
					}
				});
			}
			else
			{
				TimeOfDayController.Instance.AdjustTime(setSecond, (SceneDateUpdateReason)1);
				FinishExecute(value: true);
			}
		});
	}
}
