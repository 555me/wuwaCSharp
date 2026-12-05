using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class DangoLikeItem : UiPanelBase
{
	private enum ELikeComponent
	{
		LikeButton,
		LikeNumText,
		LikeIcon
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClick));
		BtnBindInfo = list2;
	}

	private void OnClick()
	{
	}

	public void Refresh(int playerId)
	{
		MatchTeamInfo matchTeamInfo = InstanceDungeonModel.Instance.GetMatchTeamInfo();
		int num = 0;
		if (matchTeamInfo != null)
		{
			foreach (MatchPlayerInfo playerInfo in matchTeamInfo.PlayerInfos)
			{
				if (playerInfo.PlayerId == playerId)
				{
					num = playerInfo.AbyssLikeCount;
					break;
				}
			}
		}
		GetText(1).SetText(num.ToString(), true);
	}
}
