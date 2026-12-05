using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlLevelDetailView : UiViewBase
{
	private enum EComponent
	{
		BtnCloseMask,
		BtnClosePopup,
		TxtWinConditionTitle,
		WinCupLayout,
		WinCupItem,
		TxtRetryCountTitle,
		RetryCountLayout,
		RetryCountItem,
		TxtEnviromentTitle,
		TxtEnviromentDesc
	}

	private int LevelId;

	private int RetryCount;

	private Action? OnCloseCallback;

	private GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>? RetryCountLayout;

	private GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>? WinCupLayout;

	private DangoBrawlOutGameData OutGameData => ActivityDangoBrawlController.Instance.MyActivityData.GetOutGameData();

	public DangoBrawlLevelDetailView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnClose));
		num++;
		span2[num] = (1, new Action(OnClickBtnClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		if (OpenParam is DangoBrawlLevelDetailViewOpenData dangoBrawlLevelDetailViewOpenData)
		{
			LevelId = dangoBrawlLevelDetailViewOpenData.LevelId;
			RetryCount = dangoBrawlLevelDetailViewOpenData.RetryCount;
			OnCloseCallback = dangoBrawlLevelDetailViewOpenData.OnCloseCallback;
		}
		else if (OpenParam is int levelId)
		{
			LevelId = levelId;
		}
		RetryCountLayout = new GenericLayout<DangoBrawlRetryCountItem, DangoBrawlRetryCountInfo>((UUILayoutBase)(object)GetHorizontalLayout(6), CreateRetryCountItem);
		WinCupLayout = new GenericLayout<DangoBrawlProgressItem, DangoBrawlProgressItemData>((UUILayoutBase)(object)GetHorizontalLayout(3), CreateWinCupItem);
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		OnCloseCallback?.Invoke();
	}

	private void RefreshView()
	{
		DangoBrawlLevelData levelData = OutGameData.GetLevelData(LevelId);
		if (levelData != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "DangoBrawlBattleUIText_052", new _003C_003Ez__ReadOnlySingleElementList<object>(levelData.WinCount));
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "DangoBrawlBattleUIText_053", new _003C_003Ez__ReadOnlySingleElementList<object>(levelData.MaxRetryCount));
			LguiUtil.Instance.SetLocalTextNew(GetText(9), levelData.EnvironmentDesc);
			RetryCountLayout.RefreshByData(DangoBrawlUtil.BuildRetryHeartList(levelData.MaxRetryCount, RetryCount));
			WinCupLayout?.RefreshByData(BuildWinCupList(levelData.WinCount));
		}
	}

	private List<DangoBrawlProgressItemData> BuildWinCupList(int totalCount)
	{
		List<DangoBrawlProgressItemData> list = new List<DangoBrawlProgressItemData>(totalCount);
		for (int i = 0; i < totalCount; i++)
		{
			list.Add(new DangoBrawlProgressItemData(i)
			{
				IsWin = true,
				IsLast = (i == totalCount - 1)
			});
		}
		return list;
	}

	private DangoBrawlRetryCountItem CreateRetryCountItem()
	{
		return new DangoBrawlRetryCountItem();
	}

	private DangoBrawlProgressItem CreateWinCupItem()
	{
		return new DangoBrawlProgressItem();
	}

	private void OnClickBtnClose()
	{
		CloseMe();
	}
}
