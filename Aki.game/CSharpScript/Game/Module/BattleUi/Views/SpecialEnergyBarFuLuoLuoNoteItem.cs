using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarFuLuoLuoNoteItem : UiPanelBase
{
	private enum EChildType
	{
		Item1,
		Item2,
		Item3,
		AniDefault,
		AniLock,
		AniPerform,
		AniCast,
		AniExhaust
	}

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private readonly List<UUIItem> ItemList = new List<UUIItem>();

	private int EnergyType = -1;

	private bool LockState;

	private bool PerformState;

	private int State;

	protected override void OnRegisterComponent()
	{
		int num = 8;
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
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		base.OnStart();
		ItemList.Add(GetItem(0));
		ItemList.Add(GetItem(1));
		ItemList.Add(GetItem(2));
		InitTweenAnim(3);
		InitTweenAnim(4);
		InitTweenAnim(5);
		InitTweenAnim(6);
		InitTweenAnim(7);
		PlayTweenAnim(3);
	}

	public void SetParent(UUIItem parentUiItem)
	{
		if (ParentUiItem != parentUiItem)
		{
			ParentUiItem = parentUiItem;
			UUIItem? rootItem = GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIParent(ParentUiItem, false);
			}
		}
	}

	public void SetEnergyType(int energyType)
	{
		if (energyType != EnergyType)
		{
			int energyType2 = EnergyType;
			EnergyType = energyType;
			for (int i = 0; i < ItemList.Count; i++)
			{
				ItemList[i].SetUIActive(energyType == i + 1);
			}
			RefreshState();
			if (energyType2 == 0 && EnergyType != 0)
			{
				PlayTweenAnim(6);
			}
			else if (energyType2 != 0 && EnergyType == 0 && !PerformState)
			{
				PlayTweenAnim(7);
			}
		}
	}

	public void SetLockState(bool state)
	{
		if (LockState != state)
		{
			LockState = state;
			RefreshState();
		}
	}

	public void SetPerformState(bool state)
	{
		if (PerformState != state)
		{
			PerformState = state;
			RefreshState();
		}
	}

	private void RefreshState()
	{
		int num = 0;
		if (PerformState)
		{
			num = 1;
		}
		else if (LockState && EnergyType > 0)
		{
			num = 2;
		}
		if (State != num)
		{
			if (State == 0)
			{
				StopTweenAnim(3);
			}
			else if (State == 1)
			{
				StopTweenAnim(5);
			}
			else if (State == 2)
			{
				StopTweenAnim(4);
			}
			State = num;
			if (State == 0)
			{
				PlayTweenAnim(3);
			}
			else if (State == 1)
			{
				PlayTweenAnim(5);
			}
			else if (State == 2)
			{
				PlayTweenAnim(4);
			}
		}
	}

	protected void InitTweenAnim(int componentType)
	{
		TweenAnimPlayer.InitTweenAnim(componentType, GetItem(componentType));
	}

	protected void PlayTweenAnim(int componentType)
	{
		TweenAnimPlayer.PlayTweenAnim(componentType);
	}

	protected void StopTweenAnim(int componentType)
	{
		TweenAnimPlayer.StopTweenAnim(componentType);
	}

	protected void ClearAllTweenAnim()
	{
		TweenAnimPlayer.Clear();
	}
}
