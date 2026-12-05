using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarRuibeikaDot : UiPanelBase
{
	private class EDotChildType
	{
		public const int AniBrightG = 0;

		public const int AniUse = 1;

		public const int AniBrightR = 2;
	}

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	public int Mode;

	public int Index;

	private bool IsVisible;

	public SpecialEnergyBarRuibeikaDot(int mode = 0)
	{
		Mode = mode;
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		if (Mode == 1)
		{
			ComponentRegisterInfos.Add((2, typeof(UUIItem)));
		}
	}

	protected override void OnStart()
	{
		base.OnStart();
		TweenAnimPlayer.InitTweenAnim(0, GetItem(0));
		TweenAnimPlayer.InitTweenAnim(1, GetItem(1));
		if (Mode == 1)
		{
			TweenAnimPlayer.InitTweenAnim(2, GetItem(2));
		}
	}

	public void SetVisible(bool b, bool gun, bool force = false)
	{
		if (IsVisible == b && !force)
		{
			return;
		}
		if (b)
		{
			SetUiActive(visibility: true);
			if (Mode == 1)
			{
				TweenAnimPlayer.PlayTweenAnim((!gun) ? 2 : 0);
			}
			else
			{
				TweenAnimPlayer.PlayTweenAnim(0);
			}
		}
		else if (force)
		{
			SetUiActive(visibility: false);
		}
		else
		{
			TweenAnimPlayer.PlayTweenAnim(1);
		}
		IsVisible = b;
	}

	public float GetAniUseDuration()
	{
		return TweenAnimPlayer.GetDuration(1);
	}
}
