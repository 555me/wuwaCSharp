using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class SpecialEnergyBarLuoselaPoint : UiPanelBase
{
	private class EPointChildType
	{
		public const int PnlNor = 0;

		public const int PnlUlt = 1;

		public const int AniIn = 2;
	}

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private bool IsVisible;

	private bool IsUlt;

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

	protected override void OnStart()
	{
		base.OnStart();
		TweenAnimPlayer.InitTweenAnim(2, GetItem(2));
	}

	public void SetVisible(bool b)
	{
		if (IsVisible != b)
		{
			IsVisible = b;
			SetActive(b);
			if (b)
			{
				TweenAnimPlayer.PlayTweenAnim(2);
				GetItem(0).SetUIActive(!IsUlt);
				GetItem(1).SetUIActive(IsUlt);
			}
		}
	}

	public void SetUlt(bool b)
	{
		IsUlt = b;
		GetItem(0).SetUIActive(!b);
		GetItem(1).SetUIActive(b);
	}
}
