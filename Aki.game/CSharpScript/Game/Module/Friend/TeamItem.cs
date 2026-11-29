using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Friend;

internal class TeamItem : UiPanelBase
{
	private class ETeamItemComponents
	{
		public const int TeamItem = 0;

		public const int TeamSecondItem = 1;

		public const int TeamThirdItem = 2;
	}

	public TeamItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void RefreshView(FriendData data)
	{
		GetItem(1).SetUIActive(false);
		GetItem(2).SetUIActive(false);
		if (data.TeamMemberCount >= 2)
		{
			GetItem(1).SetUIActive(true);
		}
		if (data.TeamMemberCount >= 3)
		{
			GetItem(2).SetUIActive(true);
		}
	}
}
