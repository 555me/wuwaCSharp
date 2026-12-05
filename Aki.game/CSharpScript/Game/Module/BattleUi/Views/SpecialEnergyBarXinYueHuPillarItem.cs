using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarXinYueHuPillarItem : UiPanelBase
{
	private protected enum EChildType
	{
		NormalItem,
		LightNodeItem,
		AniStart,
		AniFull
	}

	protected BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InitTweenAnim(2);
		InitTweenAnim(3);
	}

	protected override void OnBeforeDestroy()
	{
		ClearAllTweenAnim();
		base.OnBeforeDestroy();
	}

	public void Reset()
	{
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(false);
	}

	public void PlayStart()
	{
		StopTweenAnim(3);
		GetItem(0).SetUIActive(true);
		GetItem(1).SetUIActive(false);
		PlayTweenAnim(2);
	}

	public void PlayFull()
	{
		StopTweenAnim(2);
		GetItem(0).SetUIActive(false);
		GetItem(1).SetUIActive(true);
		PlayTweenAnim(3);
	}

	public void InitByState(bool isFull)
	{
		if (isFull)
		{
			PlayFull();
		}
		else
		{
			PlayStart();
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

	protected virtual void ClearAllTweenAnim()
	{
		TweenAnimPlayer.Clear();
	}
}
