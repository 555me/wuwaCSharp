using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BattlePassUpLevelView : UiViewBase
{
	private enum EBpUpgradeComponents
	{
		PreLevel,
		NowLevel
	}

	public BattlePassUpLevelView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		int battlePassLevel = BattlePassModel.Instance.BattlePassLevel;
		int increasedLevelToShow = BattlePassModel.Instance.IncreasedLevelToShow;
		BattlePassModel.Instance.IncreasedLevelToShow = 0;
		GetText(1).SetText(battlePassLevel.ToString(), true);
		GetText(0).SetText((battlePassLevel - increasedLevelToShow).ToString(), true);
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			UiManager.Instance.CloseView(ViewInfo.Name);
		}), 2000f, (Stat)null, (string)null, true, 1f);
	}

	protected override void OnAfterHide()
	{
		if (((IBattlePassUpLevelViewData)OpenParam).FirstUnlockPass)
		{
			EventSystem.Instance.Emit(EEventName.BattlePassFirstUnlockAnime);
		}
	}
}
