using System;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowTowerDefense : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			TowerDefenseController.Instance.SetIsUiFlowOpen(value: true);
			UiManager.Instance.OpenView(EUiViewName.TowerDefenseLevelView);
		});
		AddStep(() =>
		{
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId);
			TowerDefenseController.Instance.SetPhantomViewOpened(value: false);
		});
		AddStep(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			UniTaskExtensions.ContinueWith<bool>(TowerDefenseController.Instance.EnterTowerDefense(), (Action<bool>)((bool result) =>
			{
				FormationController.Instance.CloseBattleTeamView();
				if (result)
				{
					Reset();
					TowerDefenseController.Instance.SetIsUiFlowOpen(value: false);
				}
				else
				{
					RevertStep();
				}
			}));
		});
	}
}
