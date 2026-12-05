using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class InfluenceReputationView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EInfluenceReputationView
	{
		CloseButton,
		InfluenceScrollView,
		LeftArrow,
		RightArrow,
		InfluenceSwitch,
		InfluenceSearch,
		CharacterTexture,
		CountryName,
		InfluenceUnLockText,
		InfluenceAllText,
		ContentDisActiveButton,
		SwitchRedDot
	}

	private GenericScrollView<InfluenceDisplayItem>? ScrollView;

	private int CurrentCountryId;

	private int? SelectedIndex = 0;

	private float ScrollValueX;

	private bool IsExpand;

	private bool LeftArrowActive;

	private bool RightArrowActive;

	private UUIItem? LeftArrow;

	private UUIItem? RightArrow;

	private int[] InfluenceList = new int[0];

	private bool ScrollToDirty;

	private bool RefreshArrowDirty;

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 6;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(CloseClick));
		num++;
		span2[num] = (5, new Action(SearchClick));
		num++;
		span2[num] = (4, new Action(SwitchClick));
		num++;
		span2[num] = (2, new Action(LeftArrowClick));
		num++;
		span2[num] = (3, new Action(RightArrowClick));
		num++;
		span2[num] = (10, new Action(DisActiveClick));
		BtnBindInfo = list2;
	}

	private void CloseClick()
	{
		CloseMe();
	}

	private void SearchClick()
	{
		UiManager.Instance.OpenView(EUiViewName.InfluenceSearchView, CurrentCountryId);
	}

	private void SwitchClick()
	{
		UiManager.Instance.OpenView(EUiViewName.InfluenceAreaSelectView, CurrentCountryId);
	}

	private void LeftArrowClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ScrollView.ContentItem.Get();
		float width = val.GetWidth();
		float num = Math.Abs(val.GetAnchorOffsetX()) + ScrollView.ScrollWidth;
		int num2 = InfluenceList.Length;
		if (num > width)
		{
			ScrollView.ScrollToRight(num2 - 2);
			return;
		}
		float num3 = width / (float)num2;
		int num4 = 0;
		num4 = ((!(num % num3 < 10f)) ? ((int)Math.Floor(num / num3) - 1) : ((int)Math.Floor(num / num3) - 1 - 1));
		ScrollView.ScrollToRight(num4);
	}

	private void RightArrowClick()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		UUIItem val = ScrollView.ContentItem.Get();
		float width = val.GetWidth();
		float num = Math.Abs(val.GetAnchorOffsetX());
		if (num < 0f)
		{
			ScrollView.ScrollToLeft(1);
		}
		int num2 = InfluenceList.Length;
		float num3 = width / (float)num2;
		int num4 = 0;
		float num5 = num % num3;
		num4 = ((!(num3 - num5 < 10f)) ? ((int)Math.Floor(num / num3) + 1) : ((int)Math.Floor(num / num3) + 1 + 1));
		ScrollView.ScrollToLeft(num4);
	}

	private void DisActiveClick()
	{
		ShowHideContentDisActiveButton(bShow: false);
		if (SelectedIndex.HasValue)
		{
			ScrollView.GetScrollItemByKey(SelectedIndex.Value).SetDisActiveToggleState();
			SelectedIndex = null;
		}
	}

	protected override void OnBeforeCreate()
	{
		CurrentCountryId = (int)OpenParam;
	}

	protected override void OnStart()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		ScrollView = new GenericScrollView<InfluenceDisplayItem>(GetScrollViewWithScrollbar(1), InitItem);
		ScrollView.BindScrollValueChange(ScrollValueChange);
		ScrollView.BindLateUpdate(LateUpdate);
		string playerStand = PlayerInfoModel.Instance.GetPlayerStand();
		SetTextureByPath(playerStand, GetTexture(6));
		LeftArrow = ((ULGUIBehaviour)GetButton(2)).RootUIComp.Get();
		RightArrow = ((ULGUIBehaviour)GetButton(3)).RootUIComp.Get();
		LeftArrow.SetUIActive(false);
		RightArrow.SetUIActive(false);
		LeftArrowActive = false;
		RightArrowActive = false;
	}

	private ILayoutItem<InfluenceDisplayItem> InitItem(object influenceId, UUIItem uiItem, int index)
	{
		InfluenceDisplayItem influenceDisplayItem = new InfluenceDisplayItem(uiItem);
		influenceDisplayItem.UpdateItem((int)influenceId, CurrentCountryId);
		influenceDisplayItem.SetToggleFunction(ToggleCallBack);
		influenceDisplayItem.SetIndex(index);
		return new LayoutItem<InfluenceDisplayItem>
		{
			Key = index,
			Value = influenceDisplayItem
		};
	}

	private void ToggleCallBack(EToggleState state, int index)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state == 0)
		{
			if (SelectedIndex == index)
			{
				SelectedIndex = null;
				RefreshArrow();
				ShowHideContentDisActiveButton(bShow: false);
			}
			return;
		}
		int? selectedIndex = SelectedIndex;
		SelectedIndex = index;
		if (selectedIndex.HasValue)
		{
			ScrollView.GetScrollItemByKey(selectedIndex.Value).SetDisActiveToggleState();
		}
		else
		{
			RefreshArrow();
		}
		ScrollToDirty = true;
		ShowHideContentDisActiveButton(bShow: true);
	}

	private void ScrollValueChange(FVector2D progress)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (IsExpand)
		{
			float num = MathUtils.Instance.Clamp(progress.X, 0f, 1f);
			if (ScrollValueX != num)
			{
				ScrollValueX = num;
				RefreshArrow();
			}
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshInfluencePanel, RefreshPanel);
		EventSystem.Instance.Add<int, int>(EEventName.SearchInfluence, SearchInfluence);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshInfluencePanel, (Delegate)new Action<int>(RefreshPanel));
		EventSystem.Instance.Remove(EEventName.SearchInfluence, (Delegate)new Action<int, int>(SearchInfluence));
	}

	private void RefreshPanel(int countryId)
	{
		CurrentCountryId = countryId;
		RefreshView();
	}

	private void SearchInfluence(int influenceId, int countryId)
	{
		CurrentCountryId = countryId;
		RefreshView();
		SelectInfluence(influenceId);
	}

	protected override void OnAfterShow()
	{
		RefreshView();
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView.ClearChildren();
		ScrollView = null;
		RightArrow = null;
		LeftArrow = null;
	}

	private void RefreshView()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(CurrentCountryId);
		if (!countryConfig.HasValue)
		{
			return;
		}
		Country value = countryConfig.Value;
		List<int> list = new List<int>();
		int[] array = value.Influences();
		foreach (int num in array)
		{
			if (num != 0)
			{
				list.Add(num);
			}
		}
		InfluenceList = list.ToArray();
		RefreshScrollView();
		RefreshCountryName(value.Title);
		RefreshUnLock();
		RefreshSwitchRedDot();
		ShowHideContentDisActiveButton(bShow: false);
	}

	private void SelectInfluence(int influenceId)
	{
		int num = Array.IndexOf(InfluenceList, influenceId);
		ScrollView.GetScrollItemByKey(num).SetToggleState((EToggleState)1, bFire: true);
	}

	private void RefreshScrollView()
	{
		SelectedIndex = null;
		ScrollView.RefreshByData(InfluenceList);
		RefreshArrowDirty = true;
	}

	private void RefreshCountryName(string title)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(7), title);
	}

	private void RefreshUnLock()
	{
		int num = 0;
		foreach (InfluenceDisplayItem value in ScrollView.GetScrollItemMap().Values)
		{
			if (value.IsUnLock())
			{
				num++;
			}
		}
		GetText(8).SetText(num.ToString(), true);
		GetText(9).SetText(InfluenceList.Length.ToString(), true);
	}

	private void RefreshSwitchRedDot()
	{
		bool uIActive = InfluenceReputationModel.Instance.HasRedDotExcludeCurrentCountry(CurrentCountryId);
		GetItem(11).SetUIActive(uIActive);
	}

	private void RefreshArrow()
	{
		if (!IsExpand || SelectedIndex.HasValue)
		{
			if (LeftArrowActive)
			{
				LeftArrowActive = false;
				LeftArrow.SetUIActive(false);
			}
			if (RightArrowActive)
			{
				RightArrowActive = false;
				RightArrow.SetUIActive(false);
			}
			return;
		}
		bool flag = ScrollValueX < 0.95f;
		if (LeftArrowActive != flag)
		{
			LeftArrowActive = flag;
			LeftArrow.SetUIActive(flag);
		}
		bool flag2 = ScrollValueX > 0.05f;
		if (RightArrowActive != flag2)
		{
			RightArrowActive = flag2;
			RightArrow.SetUIActive(flag2);
		}
	}

	private void ShowHideContentDisActiveButton(bool bShow)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(bShow);
	}

	private void ScrollTo()
	{
		int count = ScrollView.GetScrollItemMap().Count;
		if (SelectedIndex == count - 1)
		{
			ScrollView.ScrollToLeft(SelectedIndex.Value - 1);
		}
		else
		{
			ScrollView.ScrollToLeft(SelectedIndex.Value);
		}
	}

	private void LateUpdate(float deltaTime)
	{
		if (ScrollToDirty)
		{
			ScrollToDirty = false;
			ScrollTo();
		}
		if (RefreshArrowDirty)
		{
			RefreshArrowDirty = false;
			IsExpand = ScrollView.IsExpand;
			RefreshArrow();
		}
	}
}
