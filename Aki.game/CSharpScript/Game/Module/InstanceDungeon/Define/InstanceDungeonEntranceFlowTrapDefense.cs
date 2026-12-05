using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonViewModel;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowTrapDefense : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			BaseInstanceDungeonViewModel param = new BaseInstanceDungeonViewModel();
			UiManager.Instance.OpenView(EUiViewName.InstanceDungeonEntranceView, param);
		});
		AddStep(() =>
		{
			FormationController.Instance.OpenBattleTeamView(InstanceDungeonEntranceModel.Instance.InstanceId);
		});
		AddStep(() =>
		{
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Expected Obj, but got Unknown
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			int instanceId = InstanceDungeonEntranceModel.Instance.InstanceId;
			TrapDefenseLevelData? valueOrDefault = TrapDefenseModel.Instance.LevelDataFromInstIdMap.GetValueOrDefault(instanceId);
			int configId = ((valueOrDefault == null) ? 1 : valueOrDefault.Config.Id);
			InstanceDungeonModel.Instance.InstanceEnterContentText.TrapDefenseCtx = new TrapDefenseCtx
			{
				ConfigId = configId,
				NewChallenge = false
			};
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
		});
	}
}
