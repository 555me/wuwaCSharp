using System;
using System.Collections.Generic;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleTokenDetailGridBottom : MediumItemGridComponent
{
	private RogueBattleTokenElement? CommonElementItem;

	protected override string GetResourceId()
	{
		return "UiItem_ItemRogue";
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnActivate()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		CommonElementItem = new RogueBattleTokenElement();
		CommonElementItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(0)).GetOwner());
	}

	protected override void OnRefresh(object data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		List<IRogueBattleElementInfo> tokenSortElementInfo = RogueBattleUtils.GetTokenSortElementInfo((RogueResGainData)data);
		if (tokenSortElementInfo.Count > 0)
		{
			CommonElementItem.Refresh(tokenSortElementInfo[0].ElementId, isSelected: false, 0);
			GetText(1).SetText(tokenSortElementInfo[0].Count.ToString(), true);
		}
	}
}
