using System;
using Aki.Protocol;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class RoguelikeExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		if (!RoguelikeModel.Instance.CheckInRoguelike())
		{
			return WeeklyRogueModel.Instance.CheckIsInWeeklyRogue();
		}
		return true;
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		if (RoguelikeModel.Instance.CheckInRoguelike())
		{
			Nullable rogueModeType = RoguelikeModel.Instance.RogueModeType;
			if ((int)rogueModeType.GetValueOrDefault() == 1)
			{
				RoguelikeNormalExit();
			}
			else if ((int)rogueModeType.GetValueOrDefault() == 2)
			{
				RoguelikeTowerTrialExit();
			}
		}
		else if (WeeklyRogueModel.Instance.CheckIsInWeeklyRogue())
		{
			WeeklyRogueExit();
		}
		else
		{
			InstanceDungeonEntranceController.Instance.LeaveInstanceDungeonRequest((LeaveInstWay)0);
		}
	}

	private void RoguelikeNormalExit()
	{
		UiManager.Instance.OpenView(EUiViewName.RoguelikeExitTips);
	}

	private void RoguelikeTowerTrialExit()
	{
		int instId = InstanceDungeonEntranceModel.Instance.InstanceId;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoguelikeBossChallengeExitConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[1] = () =>
		{
			RoguelikeController.Instance.RoguelikeBossChallengeResultRequest(instId);
		};
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RoguelikeController.Instance.RoguelikeQuitRequest();
		};
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void WeeklyRogueExit()
	{
		UiManager.Instance.OpenView(EUiViewName.WeeklyRogueExitTips);
	}
}
