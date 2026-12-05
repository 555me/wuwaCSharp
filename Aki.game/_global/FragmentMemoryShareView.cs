using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FragmentMemoryShareView : UiPanelBase
{
	private class EComponents
	{
		public const int Texture = 0;

		public const int Name = 1;

		public const int Time = 2;

		public const int Desc = 3;
	}

	private FragmentMemoryCollectData? CurrentData;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		CurrentData = OpenParam as FragmentMemoryCollectData;
		RefreshTexture();
		RefreshName();
		RefreshDesc();
		RefreshTime();
	}

	private void RefreshTime()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "FragmentMemoryCollectTime", new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentData.GetTimeText()));
	}

	private void RefreshTexture()
	{
		SetTextureByPath(CurrentData.GetBgResource(), GetTexture(0));
	}

	private void RefreshName()
	{
		GetText(1).ShowTextNew(CurrentData.GetTitle());
	}

	private void RefreshDesc()
	{
		GetText(3).ShowTextNew(CurrentData.GetDesc());
	}
}
