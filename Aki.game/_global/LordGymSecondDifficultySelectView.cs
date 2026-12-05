using System;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks.CompilerServices;

public class LordGymSecondDifficultySelectView : LordGymDifficultySelectView
{
	public LordGymSecondDifficultySelectView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnStart()
	{
		AddHomeBtnExitDungeonCallback();
	}

	private void AddHomeBtnExitDungeonCallback()
	{
		UiBehaviourHomeBtn?.AddExtraAsyncCallback([AsyncStateMachine(typeof(_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__2_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__2_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CAddHomeBtnExitDungeonCallback_003Eb__2_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		});
	}

	protected override void OnStartChallenge()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		if (!LordGymModel.Instance.LastChallengeEntryFromGuide)
		{
			base.OnStartChallenge();
			return;
		}
		if (!LordGymController.Instance.IsInEntranceEntity())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("LordGymOpen_ErrorTipText");
			return;
		}
		int selectedGridIndex = LordDifficultyScrollView.GetSelectedGridIndex();
		int entryChallengeId = LordList[selectedGridIndex];
		LordGymModel.Instance.EntryChallengeId = entryChallengeId;
		Nullable config = ConfigLordGymEntranceSetById.GetConfig(LordEntranceSetId, true);
		if (config.HasValue)
		{
			InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
			LordGymEntranceSet value = config.Value;
			instance.InstanceId = value.DungeonId;
			if (LordGymController.Instance.IsInLordGymDungeon())
			{
				InstanceDungeonEntranceController.Instance.RestartEntranceFlow();
			}
			InstanceDungeonEntranceController.Instance.ContinueEntranceFlow();
		}
	}

	protected override void OnCloseBtnClick()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.LordGymSecondBossSelectView) || UiManager.Instance.IsViewHide(EUiViewName.LordGymSecondBossSelectView))
		{
			CloseMe();
			return;
		}
		LordGymLordEntranceSelectViewParam param = new LordGymLordEntranceSelectViewParam
		{
			EntranceSetId = LordEntranceSetId,
			IsPlaySpecialSequence = false,
			NeedBlackScreenAnim = false
		};
		UiManager.Instance.OpenView(EUiViewName.LordGymSecondBossSelectView, param, (bool _, int _) =>
		{
			UiManager.Instance.CloseView(EUiViewName.LordGymSecondDifficultySelectView);
		});
	}
}
