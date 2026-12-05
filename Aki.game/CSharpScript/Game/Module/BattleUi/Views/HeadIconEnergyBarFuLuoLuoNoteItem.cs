using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

internal class HeadIconEnergyBarFuLuoLuoNoteItem : UiPanelBase
{
	private enum ENoteChildType
	{
		Item1,
		Item2,
		Item3,
		AniDefault,
		AniExhaust
	}

	private readonly List<UUIItem> ItemList = new List<UUIItem>(3);

	protected BattleUiTweenAnimPlayer? TweenAnimPlayer;

	private int EnergyType = -1;

	private bool IsExhausted;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ItemList.Add(GetItem(0));
		ItemList.Add(GetItem(1));
		ItemList.Add(GetItem(2));
		foreach (UUIItem item in ItemList)
		{
			item.SetUIActive(false);
		}
		InitTweenAnim(3);
		InitTweenAnim(4);
	}

	public void SetEnergyType(int energyType)
	{
		if (energyType == EnergyType)
		{
			return;
		}
		int energyType2 = EnergyType;
		EnergyType = energyType;
		bool flag = (energyType2 == -1 || energyType2 == 0) && energyType != 0;
		bool flag2 = energyType2 != -1 && energyType2 != 0 && energyType == 0;
		for (int i = 0; i < ItemList.Count; i++)
		{
			UUIItem val = ItemList[i];
			if (flag2 && energyType2 == i + 1)
			{
				val.SetUIActive(true);
			}
			else
			{
				val.SetUIActive(energyType == i + 1);
			}
		}
		if (flag)
		{
			if (IsExhausted)
			{
				PlayTweenAnim(3);
			}
			IsExhausted = false;
		}
		else if (flag2)
		{
			PlayTweenAnim(4);
			IsExhausted = true;
		}
	}

	protected void InitTweenAnim(int componentType)
	{
		if (TweenAnimPlayer == null)
		{
			TweenAnimPlayer = new BattleUiTweenAnimPlayer();
		}
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer?.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer?.StopTweenAnim(componentType);
	}

	protected void ClearAllTweenAnim()
	{
		TweenAnimPlayer?.Clear();
	}
}
