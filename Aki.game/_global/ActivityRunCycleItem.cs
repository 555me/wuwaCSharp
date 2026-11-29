using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRunCycleItem : UiPanelBase, IGridProxy<int>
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

	private int CurrentChallengeId;

	private ActivityRunData? CurrentChallengeData;

	private bool IsRedDotBind;

	private const string ROME_ICON_PATH = "/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}";

	public IScrollViewDelegate<IGridProxy<int>, int>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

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

	public void TryBindRedDot()
	{
		if (!IsRedDotBind)
		{
			IsRedDotBind = true;
			RedDotController.Instance.BindRedDot(ERedDotName.ActivityRun, GetItem(10), null, CurrentChallengeId);
			RedDotController.Instance.BindRedDot(ERedDotName.ActivityRun, GetItem(6), null, CurrentChallengeId);
		}
	}

	private void OnClickItem(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
		EventSystem.Instance.Emit(EEventName.OnClickActivityRunChallenge, this);
	}

	protected override void OnStart()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRun, GetItem(10), CurrentChallengeId);
		RedDotController.Instance.UnBindGivenUi(ERedDotName.ActivityRun, GetItem(6), CurrentChallengeId);
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUISpriteBase)sprite).SetSprite((ULGUISpriteData_BaseObject)null, true);
		}
	}

	private void RefreshView()
	{
		CurrentChallengeData = ActivityRunModel.Instance.GetActivityRunData(CurrentChallengeId);
		SetTextureByPath(CurrentChallengeData.GetBackgroundTexturePath(), GetTexture(11));
		RefreshTitle();
		RefreshFinishedItem();
		RefreshLockItem();
	}

	private void RefreshTitle()
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(CurrentChallengeData.GetTitle(), true);
		}
	}

	private void RefreshFinishedItem()
	{
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(CurrentChallengeData.GetIfRewardAllFinished());
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(CurrentChallengeData.GetIfRewardAllFinished());
		}
		UUISprite? sprite3 = GetSprite(2);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetUIActive(false);
		}
		string text = (GridIndex + 1).ToString();
		SetSpriteByPath(StringUtils.Format("/Game/Aki/UI/UIResources/Common/Atlas/SP_ComRomeText_0{0}.SP_ComRomeText_0{1}", new string[2] { text, text }), GetSprite(7), setSize: false);
	}

	private void RefreshLockItem()
	{
		UUIItem? item = GetItem(9);
		if (item != null)
		{
			item.SetUIActive(!CurrentChallengeData.GetIsShow());
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!CurrentChallengeData.GetIsShow());
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(!CurrentChallengeData.GetIsShow());
		}
	}

	public void Refresh(int data, bool isSelected, int gridIndex)
	{
		CurrentChallengeId = data;
		TryBindRedDot();
		RefreshView();
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
		ActivityRunModel.Instance.CurrentSelectChallengeId = CurrentChallengeId;
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(CurrentChallengeData.GetActivityId());
		if (activityById != null)
		{
			(activityById as ActivityRun).SetActivityContentIndex(GridIndex);
			if (CurrentChallengeData.GetIsShow() && CurrentChallengeData.GetChallengeNewLocalRedPoint())
			{
				CurrentChallengeData.SetChallengeLocalRedPointState(state: false);
			}
			EventSystem.Instance.Emit(EEventName.OnSelectActivityRunChallengeItem);
		}
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}

	public object GetKey(int data, int gridIndex)
	{
		return GridIndex;
	}
}
