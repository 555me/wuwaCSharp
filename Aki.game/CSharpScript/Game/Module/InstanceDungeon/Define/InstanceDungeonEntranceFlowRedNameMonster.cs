using System;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowRedNameMonster : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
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
