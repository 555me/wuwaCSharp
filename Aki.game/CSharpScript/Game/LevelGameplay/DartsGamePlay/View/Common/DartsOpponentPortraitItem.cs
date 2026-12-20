using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Common;

public class DartsOpponentPortraitItem : UiPanelBase
{
	private enum EComponent
	{
		Portrait,
		Name,
		Locked
	}

	private string OpponentIdInternal = "";

	public string OpponentId => OpponentIdInternal;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void Refresh(DartsOpponentDisplayData data)
	{
		OpponentIdInternal = data.OpponentId;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.NameTextId);
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnlocked);
		}
		UUITexture? texture = GetTexture(0);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
	}

	public void Clear()
	{
		OpponentIdInternal = "";
	}
}
