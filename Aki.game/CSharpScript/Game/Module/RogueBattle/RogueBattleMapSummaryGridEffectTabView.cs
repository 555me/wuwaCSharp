using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleMapSummaryGridEffectTabView : UiTabViewBase
{
	private GenericLayout<RogueBattleMapGridEffectTabItem, IRogueBattleMapGridEffectInfo>? Layout;

	private const int MORE_HELPID = 260;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnClickedMore)) };
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<RogueBattleMapGridEffectTabItem, IRogueBattleMapGridEffectInfo>((UUILayoutBase)(object)GetVerticalLayout(5), InitItem);
	}

	protected override void OnBeforeShow()
	{
		OnClickedTeam();
	}

	protected override void OnAfterShow()
	{
		UiViewSequence.PlaySequence("Start");
	}

	protected override void OnBeforeDestroy()
	{
		Layout = null;
	}

	private void OnClickedTeam()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		List<IRogueBattleMapGridEffectInfo> effectList = RogueBattleModel.Instance.GetEffectList();
		Layout?.RefreshByData(effectList, null, playGridAnim: true);
		int teamLv = MapRogueModel.Instance.GameInfo.TeamLv;
		string text = ((teamLv > 10) ? teamLv.ToString() : $"0{teamLv}");
		GetArtText(1).SetText(text);
	}

	private RogueBattleMapGridEffectTabItem InitItem()
	{
		return new RogueBattleMapGridEffectTabItem();
	}

	private void OnClickedMore()
	{
		HelpController.Instance.OpenHelpById(260);
	}
}
