using System;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowLordGym : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			if (LordGymController.Instance.IsInLordGymDungeon())
			{
				LordGymDifficultySelectViewParam param = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = 200103,
					LordEntranceId = LordGymModel.Instance.EntranceEntityId,
					IsPlaySpecialSequence = true
				};
				TowerController.Instance.ClearAllHatredInTower();
				UiManager.Instance.OpenView(EUiViewName.LordGymThirdDifficultySelectView, param);
			}
			else if (LordGymModel.Instance.SkipBossSelectInFlow)
			{
				LordGymModel.Instance.SkipBossSelectInFlow = false;
				LordGymDifficultySelectViewParam param2 = new LordGymDifficultySelectViewParam
				{
					LordEntranceSetId = 200103,
					LordEntranceId = LordGymModel.Instance.EntranceEntityId,
					IsPlaySpecialSequence = true
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymThirdDifficultySelectView, param2);
			}
			else
			{
				LordGymLordEntranceSelectViewParam param3 = new LordGymLordEntranceSelectViewParam
				{
					EntranceSetId = 200103,
					IsPlaySpecialSequence = true,
					NeedBlackScreenAnim = false
				};
				UiManager.Instance.OpenView(EUiViewName.LordGymThirdBossSelectView, param3);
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
