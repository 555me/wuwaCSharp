using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityCorniceMeetingTabItem : UiPanelBase, IGridProxy<int>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int Title = 1;

		public const int SprRome = 2;

		public const int SprDone = 3;

		public const int LockItemSelected = 4;

		public const int LockMask = 5;

		public const int RedPointSelected = 6;

		public const int SprRomeIcon = 7;

		public const int SprDoneSelected = 8;

		public const int LockItem = 9;

		public const int RedPoint = 10;

		public const int TexBg = 11;
	}

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}";

	private bool IsRedDotBind;

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public int LevelPlayId { get; set; }

	public void Refresh(int data, bool isSelected, int gridIndex)
	{
		LevelPlayId = data;
		GridIndex = gridIndex;
		RefreshView();
		if (isSelected)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
		TryBindRedDot();
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
	}

	private void OnClickItem(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
		EventSystem.Instance.Emit(EEventName.OnClickActivityCorniceMeetingTab, LevelPlayId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, LevelPlayId);
	}

	public void TryBindRedDot()
	{
		if (!IsRedDotBind)
		{
			IsRedDotBind = true;
			RedDotController.Instance.BindRedDot(ERedDotName.ActivityCorniceMeeting, GetItem(10), (bool toState, int _) =>
			{
				GetItem(10).SetUIActive(toState);
			}, LevelPlayId);
			RedDotController.Instance.BindRedDot(ERedDotName.ActivityCorniceMeeting, GetItem(6), (bool toState, int _) =>
			{
				GetItem(6).SetUIActive(toState);
			}, LevelPlayId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityCorniceMeeting, GetItem(10), LevelPlayId);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityCorniceMeeting, GetItem(6), LevelPlayId);
		((UUISpriteBase)GetSprite(7)).SetSprite((ULGUISpriteData_BaseObject)null, true);
	}

	private void RefreshView()
	{
		ActivityCorniceMeetingLevelEntryData levelEntryData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData().GetLevelEntryData(LevelPlayId);
		SetTextureByPath(levelEntryData.GetBackgroundPath(), GetTexture(11));
		RefreshTitle();
		RefreshFinishedItem();
		RefreshLockItem();
	}

	private void RefreshTitle()
	{
		ActivityCorniceMeetingLevelEntryData levelEntryData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData().GetLevelEntryData(LevelPlayId);
		LguiUtil.Instance.SetLocalTextNew(GetText(1), levelEntryData.GetTitle());
	}

	private void RefreshFinishedItem()
	{
		ActivityCorniceMeetingLevelEntryData levelEntryData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData().GetLevelEntryData(LevelPlayId);
		((UUIItem)GetSprite(3)).SetUIActive(levelEntryData.IsRewardAllFinished());
		((UUIItem)GetSprite(8)).SetUIActive(levelEntryData.IsRewardAllFinished());
		((UUIItem)GetSprite(2)).SetUIActive(false);
		string text = (GridIndex + 1).ToString();
		SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}", new string[2] { text, text }), GetSprite(7), setSize: false);
	}

	private void RefreshLockItem()
	{
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		GetItem(9).SetUIActive(!currentActivityData.GetIsShow(LevelPlayId));
		GetItem(5).SetUIActive(!currentActivityData.GetIsShow(LevelPlayId));
		GetItem(4).SetUIActive(!currentActivityData.GetIsShow(LevelPlayId));
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
		ActivityCorniceMeetingData? currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		currentActivityData.CurrentSelectLevelPlayId = LevelPlayId;
		ActivityCorniceMeetingLevelEntryData levelEntryData = currentActivityData.GetLevelEntryData(LevelPlayId);
		if (currentActivityData.GetIsShow(LevelPlayId))
		{
			if (levelEntryData.GetChallengeNewLocalRedDot())
			{
				levelEntryData.SetChallengeLocalRedDot(state: false);
				EventSystem.Instance.Emit(EEventName.RefreshCorniceMeetingRedDot, LevelPlayId);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.RefreshCorniceMeetingRedDot, LevelPlayId);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, LevelPlayId);
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	public object GetKey(int data, int gridIndex)
	{
		return LevelPlayId;
	}
}
