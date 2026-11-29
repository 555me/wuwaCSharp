using System;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowLordGymSecond : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			if (LordGymController.Instance.IsInLordGymDungeon())
			{
				TowerController.Instance.ClearAllHatredInTower();
				LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = 200102,
					LordEntranceId = LordGymModel.Instance.EntranceEntityId,
					IsPlaySpecialSequence = false
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymSecondDifficultySelectView, param);
			}
			else if (LordGymModel.Instance.SkipBossSelectInFlow)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = false;
				LordGymDifficultySelectViewParam param2 = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = 200102,
					LordEntranceId = LordGymModel.Instance.EntranceEntityId,
					IsPlaySpecialSequence = false
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymSecondDifficultySelectView, param2);
			}
			else
			{
				LordGymLordEntranceSelectViewParam param3 = new LordGymLordEntranceSelectViewParam
				{
					EntranceSetId = 200102,
					IsPlaySpecialSequence = false,
					NeedBlackScreenAnim = false
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymSecondBossSelectView, param3);
			}
		});
		AddStep(() =>
		{
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId, isMulti: false, isNeedEntrance: true, isHideTitle: true);
		});
		AddStep(() =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			if (!UiManager.Instance.IsViewOpen(EUiViewName.BattleTeam2DView))
			{
				RevertStep();
			}
			else
			{
				UniTaskExtensions.ContinueWith<bool>(InstanceDungeonEntranceController.Instance.EnterInstanceDungeon(), (Action<bool>)((bool result) =>
				{
					FormationController.Instance.CloseBattleTeamView();
					if (result)
					{
						Reset();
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
