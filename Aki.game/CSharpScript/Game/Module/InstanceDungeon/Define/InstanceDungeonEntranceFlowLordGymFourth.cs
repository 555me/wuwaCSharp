using System;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowLordGymFourth : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			if (LordGymController.Instance.IsInLordGymDungeon())
			{
				LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = 200106,
					LordEntranceId = LordGymModel.Instance.EntranceEntityId,
					IsPlaySpecialSequence = true
				};
				TowerController.Instance.ClearAllHatredInTower();
				UiManager.Instance.OpenView(EUiViewName.LordGymFourthDifficultySelectView, param);
			}
			else if (LordGymModel.Instance.SkipBossSelectInFlow)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = false;
				LordGymDifficultySelectViewParam param2 = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = 200106,
					LordEntranceId = LordGymModel.Instance.EntranceEntityId,
					IsPlaySpecialSequence = true
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymFourthDifficultySelectView, param2);
			}
			else
			{
				LordGymLordEntranceSelectViewParam param3 = new LordGymLordEntranceSelectViewParam
				{
					EntranceSetId = 200106,
					IsPlaySpecialSequence = true,
					NeedBlackScreenAnim = false
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymFourthLittleLoadingView, param3);
			}
		});
		AddStep(() =>
		{
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId, isMulti: false, isNeedEntrance: true, isHideTitle: true);
		});
		AddStep(() =>
		{
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			if (!UiManager.Instance.IsViewOpen(EUiViewName.BattleTeam2DView))
			{
				RevertStep();
			}
			else
			{
				InstanceDungeonModel.Instance.ClearInstanceEnterContentText();
				LordGymEnterCtx val = LordGymEnterCtx.Create();
				val.LordId = LordGymModel.Instance.EntryChallengeId;
				InstanceDungeonModel.Instance.InstanceEnterContentText.LordGymEnterCtx = val;
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.EnterInstanceDungeon(), (Action<bool>)((bool bSuccess) =>
				{
					FormationController.Instance.CloseBattleTeamView();
					if (bSuccess)
					{
						Reset();
						int entryChallengeId = LordGymModel.Instance.EntryChallengeId;
						LordGymController.Instance.OnLordGymBegin(entryChallengeId);
						LordGymModel.Instance.LastChallengeLordEntranceId = entryChallengeId;
					}
					else
					{
						RevertStep();
					}
				}));
			}
		});
	}
}
