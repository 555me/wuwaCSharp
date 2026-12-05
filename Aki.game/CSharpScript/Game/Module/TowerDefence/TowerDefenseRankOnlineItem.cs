using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankOnlineItem : GridProxyAbstract<ITowerDefenseRankPlayerName>
{
	private class EOnlineItemComponent
	{
		public const int PosTexture = 0;

		public const int Name = 1;
	}

	private ITowerDefenseRankPlayerName PlayerName;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	private void RefreshName()
	{
		UUIText text = GetText(1);
		string playerName = PlayerName.PlayerName;
		if (StringUtils.IsBlank(playerName))
		{
			LguiUtil.Instance.SetLocalTextNew(text, "OnlineGymnasium_AnonymityName");
		}
		else
		{
			text.SetText(playerName, true);
		}
	}

	private void RefreshPosTexture()
	{
		UUITexture texture = GetTexture(0);
		string posTexture = TowerDefenseRankItemUtil.Instance.GetPosTexture(GridIndex);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(posTexture);
		SetTextureByPath(resourcePath, texture);
	}

	public override void Refresh(ITowerDefenseRankPlayerName data, bool isSelected, int gridIndex)
	{
		PlayerName = data;
		RefreshName();
		RefreshPosTexture();
	}
}
