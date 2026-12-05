using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class FloroRanchGameExitState : FloroRanchStateBase
{
	public FloroRanchGameExitState(FloroRanchStageFsm stageFsm)
		: base(stageFsm)
	{
	}

	protected override void OnEnter()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		if (FloroRanchGamePlayModel.Instance.NeedReStart)
		{
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(BlackScreenController.Instance.AddBlackScreenAsync("Start", "FloroRanch Restart"), (Action)(() =>
			{
				CloseView();
			})));
		}
		else
		{
			CloseView();
		}
	}

	private void CloseView()
	{
		int activityId = FloroRanchGamePlayModel.Instance.ActivityId;
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		List<int> races = new List<int>(FloroRanchGamePlayModel.Instance.Races);
		int skillId = FloroRanchGamePlayModel.Instance.SkillId;
		bool needReStart = FloroRanchGamePlayModel.Instance.NeedReStart;
		bool needSettle = FloroRanchGamePlayModel.Instance.NeedSettle;
		UiManager.Instance.CloseView(EUiViewName.FloroRanchGamePlayView, (bool _) =>
		{
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchEntityActionSystem.Exit();
			if (needReStart)
			{
				FloroRanchGamePlayModel.Instance.GameEnd();
				UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(FloroRanchController.Instance.SendFloroRanchReStartRequest(activityId, subInstanceId, races.ToArray(), skillId), (Action)(() =>
				{
					BlackScreenController.Instance.RemoveBlackScreen("Close", "FloroRanch Restart");
				})));
			}
			else if (needSettle)
			{
				FloroRanchController.Instance.SendFloroRanchSettleRequest(activityId, subInstanceId, isSettle: true, (FloroRanchSettleResponse? val) =>
				{
				});
			}
			else
			{
				FloroRanchGamePlayModel.Instance.GameEnd();
			}
		});
	}
}
