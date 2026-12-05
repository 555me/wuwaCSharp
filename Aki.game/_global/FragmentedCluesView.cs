using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FragmentedCluesView : UiViewBase
{
	private class EComponents
	{
		public const int PageDotLayout = 0;

		public const int Texture = 1;

		public const int TextContent = 2;

		public const int TextName = 3;

		public const int LeftBtn = 4;

		public const int RightBtn = 5;
	}

	private List<bool> CurrentDotData;

	private FragmentMemoryCollectData? CurrentOpenTopic;

	private GenericLayout<MemoryPageDot, bool>? DotLayout;

	private int CurrentPageIndex;

	private int PageMax;

	public FragmentedCluesView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnLeftBtnClick));
		num++;
		span2[num] = (5, new Action(OnRightBtnClick));
		BtnBindInfo = list2;
	}

	private void RevertCurrentPageSelect()
	{
		CurrentDotData[CurrentPageIndex] = false;
	}

	private void OnLeftBtnClick()
	{
		RevertCurrentPageSelect();
		CurrentPageIndex--;
		if (CurrentPageIndex < 0)
		{
			CurrentPageIndex = 0;
		}
		RefreshView();
	}

	private void OnRightBtnClick()
	{
		RevertCurrentPageSelect();
		CurrentPageIndex++;
		if (CurrentPageIndex > PageMax - 1)
		{
			CurrentPageIndex = PageMax - 1;
		}
		RefreshView();
	}

	protected override void OnStart()
	{
		DotLayout = new GenericLayout<MemoryPageDot, bool>((UUILayoutBase)(object)GetHorizontalLayout(0), CreateDot);
	}

	private MemoryPageDot CreateDot()
	{
		return new MemoryPageDot();
	}

	protected override void OnBeforeShow()
	{
		CurrentOpenTopic = OpenParam as FragmentMemoryCollectData;
		int count = CurrentOpenTopic.GetClueContent().Count;
		CurrentDotData = new List<bool>(count);
		for (int i = 0; i < count; i++)
		{
			CurrentDotData[i] = false;
		}
		PageMax = CurrentDotData.Count;
		CurrentPageIndex = 0;
		CurrentDotData[CurrentPageIndex] = true;
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshPageDotLayout();
		RefreshTexture();
		RefreshName();
		RefreshDescription();
		RefreshRightBtn();
		RefreshLeftBtn();
	}

	private string GetPageIndexTexture(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ClueContent val = CurrentOpenTopic.GetClueContent()[index];
		return val.Texture;
	}

	private string GetPageIndexDescription(int index)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		ClueContent val = CurrentOpenTopic.GetClueContent()[index];
		return val.Desc;
	}

	private void RefreshName()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(3);
		ClueEntrance clueEntrance = CurrentOpenTopic.GetClueEntrance();
		instance.SetLocalTextNew(text, clueEntrance.Title);
	}

	private void RefreshDescription()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(2), GetPageIndexDescription(CurrentPageIndex));
	}

	private void RefreshRightBtn()
	{
		bool selfInteractive = CurrentPageIndex < PageMax - 1;
		UUIButtonComponent? button = GetButton(5);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
		}
	}

	private void RefreshLeftBtn()
	{
		bool selfInteractive = CurrentPageIndex > 0;
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(selfInteractive);
		}
	}

	private void RefreshTexture()
	{
		string pageIndexTexture = GetPageIndexTexture(CurrentPageIndex);
		SetTextureByPath(pageIndexTexture, GetTexture(1));
	}

	private void RefreshPageDotLayout()
	{
		CurrentDotData[CurrentPageIndex] = true;
		DotLayout.RefreshByData(CurrentDotData);
	}
}
