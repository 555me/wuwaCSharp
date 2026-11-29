using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon.Define.InstanceDungeonExitHandler;

public class TowerDefenseExitHandler : InstanceDungeonExitHandlerBase
{
	public override bool Checker()
	{
		return TowerDefenseController.Instance.CheckInInstanceDungeon();
	}

	public override void HandleExit(InstanceDungeonExitHandlerData? data)
	{
		bool flag = TowerDefenseController.Instance.CheckInBossRushInstance();
		TowerDefensePopupViewArgs towerDefensePopupViewArgs = new TowerDefensePopupViewArgs
		{
			TextTitle = "TowerDefence_ExitTitle",
			TextTips = (flag ? "TowerDefence_ExitTipsMulti" : "TowerDefence_ExitTipsSingle")
		};
		object obj;
		if (!flag)
		{
			obj = null;
		}
		else
		{
			int num = 1;
			obj = new List<object>(num);
			CollectionsMarshal.SetCount((List<object>)obj, num);
			Span<object> span = CollectionsMarshal.AsSpan((List<object>?)obj);
			int index = 0;
			span[index] = BattleScoreModel.Instance.GetCurScore();
		}
		towerDefensePopupViewArgs.TextTipsArgs = (List<object>?)obj;
		towerDefensePopupViewArgs.TextContent = "TowerDefence_ExitContent";
		towerDefensePopupViewArgs.ConfirmBack = () =>
		{
			TowerDefenseController.Instance.RequestChallengeQuit();
		};
		TowerDefensePopupViewArgs param = towerDefensePopupViewArgs;
		UiManager.Instance.OpenView(EUiViewName.TowerDefensePopupView, param);
	}
}
