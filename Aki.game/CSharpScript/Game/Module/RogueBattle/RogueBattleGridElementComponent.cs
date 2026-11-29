using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleGridElementComponent : MediumItemGridComponent
{
	private GenericLayout<RogueBattleTokenElement, int>? GenericLayout;

	protected override string GetResourceId()
	{
		return "UiItem_ItemRogueElement";
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIVerticalLayout)) };
	}

	protected override void OnActivate()
	{
		GenericLayout = new GenericLayout<RogueBattleTokenElement, int>((UUILayoutBase)(object)GetVerticalLayout(0), CreateElement);
	}

	private RogueBattleTokenElement CreateElement()
	{
		return new RogueBattleTokenElement();
	}

	protected override void OnRefresh(object data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		int[] tokenSortElementInfoByCount = RogueBattleUtils.GetTokenSortElementInfoByCount((RogueResGainData)data);
		GenericLayout?.RefreshByData(tokenSortElementInfoByCount);
	}
}
