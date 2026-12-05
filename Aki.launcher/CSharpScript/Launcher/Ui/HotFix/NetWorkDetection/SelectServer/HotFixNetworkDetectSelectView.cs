using System;
using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.PlayerInput;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix.NetWorkDetection.SelectServer;

public class HotFixNetworkDetectSelectView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int BtnMask = 0;

		public const int BtnBack = 1;

		public const int TxtTitle = 2;

		public const int ScrollView = 3;

		public const int ServerItem = 4;

		public const int LeftBtn = 5;

		public const int RightBtn = 6;

		public const int Content = 7;
	}

	private HotFixLayout<HotFixNetworkDetectSelectItem, IHotFixNetworkDetectSelectData> HotFixNetworkDetectSelectLayout;

	public TOnSelectServerCallback? OnSelectServerCallBack;

	private int CurrentSelectIndex = -1;

	private bool RegisteredInput;

	protected override void OnStart()
	{
		GetButton(1).OnClickCallBack.Bind((Action)OnBackBtnClick);
		HotFixManager.SetLocalText(GetText(2), "NetworkDetection_Select");
		AttachElement<HotFixButtonItem>(6).BindClickCallback(OnRightBtnClick);
		HotFixButtonItem? hotFixButtonItem = AttachElement<HotFixButtonItem>(5);
		hotFixButtonItem.BindClickCallback(OnLeftBtnClick);
		hotFixButtonItem.SetLocalText("NetworkDetection_Cancel");
		UUILayoutBase layout = GetLayout(7);
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		HotFixNetworkDetectSelectLayout = new HotFixLayout<HotFixNetworkDetectSelectItem, IHotFixNetworkDetectSelectData>(layout, () => new HotFixNetworkDetectSelectItem(), gridActor);
		HotPatchInputManager.Instance.RegisterInputAxis("手柄右摇杆垂直方向", InputAxis);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左摇杆上", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左摇杆下", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左边上键", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左边下键", InputAction);
		RegisteredInput = true;
	}

	protected override void OnShow()
	{
		List<IHotFixNetworkDetectSelectData> loginServersLayoutItemData = HotFixNetworkDetectionModel.Instance.GetLoginServersLayoutItemData();
		HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData = HotFixNetworkDetectionModel.Instance.CurrentSelectServerData;
		int recommendedServerIndex = GetRecommendedServerIndex(loginServersLayoutItemData);
		CurrentSelectIndex = ((HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData != null) ? recommendedServerIndex : (-1));
		HotFixNetworkDetectSelectLayout.RefreshByData(loginServersLayoutItemData);
		BindToggleGroupChanged();
		TryMoveToItem(loginServersLayoutItemData);
	}

	private void BindToggleGroupChanged()
	{
		IReadOnlyList<IHotFixLayoutItem> layoutItemList = HotFixNetworkDetectSelectLayout.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			((HotFixNetworkDetectSelectItem)layoutItemList[i]).OnToggleStateChange = RefreshToggleGroupState;
		}
	}

	private void RefreshToggleGroupState()
	{
		IReadOnlyList<IHotFixLayoutItem> layoutItemList = HotFixNetworkDetectSelectLayout.GetLayoutItemList();
		for (int i = 0; i < layoutItemList.Count; i++)
		{
			((HotFixNetworkDetectSelectItem)layoutItemList[i]).RefreshToggleState();
		}
	}

	protected override void OnBeforeDestroy()
	{
		HotFixNetworkDetectSelectLayout.ClearChildren();
		if (RegisteredInput)
		{
			HotPatchInputManager.Instance.UnRegisterInputAxis("手柄右摇杆垂直方向", InputAxis);
			HotPatchInputManager.Instance.UnRegisterInputAction("手柄左摇杆上", InputAction);
			HotPatchInputManager.Instance.UnRegisterInputAction("手柄左摇杆下", InputAction);
			HotPatchInputManager.Instance.UnRegisterInputAction("手柄左边上键", InputAction);
			HotPatchInputManager.Instance.UnRegisterInputAction("手柄左边下键", InputAction);
			RegisteredInput = false;
		}
	}

	private void OnBackBtnClick()
	{
		CloseMe();
	}

	private void OnLeftBtnClick()
	{
		CloseMe();
	}

	private void OnRightBtnClick()
	{
		ILoginServersData currentUiSelectSeverData = HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData;
		HotFixNetworkDetectionModel.Instance.CurrentSelectServerData = currentUiSelectSeverData;
		OnSelectServerCallBack?.Invoke();
		CloseMe();
	}

	private void CloseMe()
	{
		SetActive(visibility: false);
	}

	private void TryMoveToItem(IReadOnlyList<IHotFixNetworkDetectSelectData> dataList)
	{
		int recommendedServerIndex = GetRecommendedServerIndex(dataList);
		UUIItem gridItemByIndex = HotFixNetworkDetectSelectLayout.GetGridItemByIndex(recommendedServerIndex);
		GetUiScrollViewWithScrollBar(3).ScrollTo(gridItemByIndex, false);
	}

	private int GetRecommendedServerIndex(IReadOnlyList<IHotFixNetworkDetectSelectData> dataList)
	{
		int result = 0;
		int count = dataList.Count;
		for (int i = 0; i < count; i++)
		{
			if (HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData == dataList[i].LoginServersData)
			{
				result = i;
				break;
			}
		}
		return result;
	}

	private void InputAxis(float value, string axisName)
	{
		if (value == 0f)
		{
			return;
		}
		if ("手柄右摇杆垂直方向" == axisName)
		{
			((UUIScrollViewComponent)GetUiScrollViewWithScrollBar(3)).SetVelocity(value * 800f);
		}
		if ("手柄左摇杆垂直方向" == axisName)
		{
			if (value < 0f)
			{
				FocusNext();
			}
			if (value > 0f)
			{
				FocusPrev();
			}
		}
	}

	private void InputAction(bool bPress, string actionName)
	{
		if (bPress)
		{
			if ("手柄左边上键" == actionName || "手柄左摇杆上" == actionName)
			{
				FocusPrev();
			}
			if ("手柄左边下键" == actionName || "手柄左摇杆下" == actionName)
			{
				FocusNext();
			}
		}
	}

	private void FocusPrev()
	{
		CurrentSelectIndex = Math.Max(0, --CurrentSelectIndex);
		HandleFocusScrollItem();
	}

	private void FocusNext()
	{
		CurrentSelectIndex = Math.Min(HotFixNetworkDetectSelectLayout.GetDataList().Count - 1, ++CurrentSelectIndex);
		HandleFocusScrollItem();
	}

	private void HandleFocusScrollItem()
	{
		if (HotFixNetworkDetectSelectLayout.GetLayoutItemByIndex(CurrentSelectIndex) is HotFixNetworkDetectSelectItem hotFixNetworkDetectSelectItem)
		{
			HotFixNetworkDetectionModel.Instance.CurrentUiSelectSeverData = hotFixNetworkDetectSelectItem.Data?.LoginServersData;
			GetUiScrollViewWithScrollBar(3).ScrollToSelectableComponent((UUISelectableComponent)(object)hotFixNetworkDetectSelectItem.GetToggle());
			RefreshToggleGroupState();
		}
	}
}
