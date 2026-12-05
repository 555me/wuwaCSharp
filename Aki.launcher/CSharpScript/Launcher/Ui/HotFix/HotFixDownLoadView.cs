using System;
using System.Collections.Generic;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.PlayerInput;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixDownLoadView : LaunchComponentsAction
{
	private static class EComponentDefine
	{
		public const int LayoutItem = 0;

		public const int TabLayout = 1;

		public const int TitleText = 2;

		public const int DesText = 3;

		public const int MemoryText = 4;

		public const int DownLoadBar = 5;

		public const int DownLoadBarTexture = 6;

		public const int SpeedText = 7;

		public const int RightBtnItem = 8;

		public const int LeftBtnItem = 9;

		public const int MainTitleText = 11;

		public const int ScrollView = 12;

		public const int ResTierItem0 = 13;

		public const int ResTierItem1 = 14;
	}

	private const long MB_SIZE = 1048576L;

	private int SelectTabIndex = -1;

	private HotFixLayout<HotFixDownLoadTabItem, IHotFixDownLoadTabItemData>? HotFixTabLayout;

	private UUIExtendToggle? CurrentSelectToggle;

	private UUIExtendToggle? CurrentSelectResTierToggle;

	private bool HasCapturedClearResourceQualityTier;

	private ETier? ClearResourceQualityTier;

	private readonly List<HotFixResTierItem> ResTierItems = new List<HotFixResTierItem>();

	public Action<bool>? SetFreeSpaceTipsPopActiveCallBack;

	public Action<bool, Action?>? SetClearSubPackagePopActiveCallBack;

	public Action<EResUpdateType, ETier, ETier>? ShowChangeTierPopupCallBack;

	protected override void OnStart()
	{
		HotFixBtnUiItem? hotFixBtnUiItem = AttachElement<HotFixBtnUiItem>(8);
		hotFixBtnUiItem.BindClickCallback(() =>
		{
			LauncherLog.Instance.Info("HotFixDownLoadView ClickBtnCallback", ("this.SelectTabIndex", (object)SelectTabIndex));
			ETier localResourceQualityTier = HotFixManager.GetLocalResourceQualityTier();
			ETier selectResourceQualityTier = HotFixManager.SelectResourceQualityTier;
			if (HotFixManager.IsTierEnabled() && localResourceQualityTier != ETier.None && selectResourceQualityTier != localResourceQualityTier)
			{
				ShowChangeTierPopupCallBack?.Invoke((EResUpdateType)SelectTabIndex, localResourceQualityTier, selectResourceQualityTier);
				SetActive(visibility: false);
			}
			else
			{
				HotFixManager.ResDownLoadType = (EResUpdateType)SelectTabIndex;
				long num = (HotFixManager.NeedDownLoadByte = ResourceDiffUpdaterManager.Instance.GetResSize((EResUpdateType)SelectTabIndex, GetSelectTier()));
				if (VideoResUpdate.Instance.GetFreeSpace() >= num)
				{
					HotFixManager.DownLoadViewChoseDoneCallBack?.Invoke();
					HotFixManager.FreeSpaceCheckDoneCallBack?.Invoke();
				}
				else
				{
					SetFreeSpaceTipsPopActive(value: true);
				}
				SetActive(visibility: false);
			}
		});
		hotFixBtnUiItem.SetText("Download_DownLoadBtnText");
		AttachElement<HotFixBtnUiItem>(9).BindClickCallback(() =>
		{
			if (SetClearSubPackagePopActiveCallBack != null)
			{
				SetClearSubPackagePopActiveCallBack(arg1: true, () =>
				{
					SetActive(visibility: true);
				});
			}
			int canCleanUpSpace = (int)(HotFixManager.GetAllCanClearSpace() / 1048576);
			FLoginStruct? loginData = HotFixManager.LoginData;
			new InitialMobileResCleanUpViewStateLog(canCleanUpSpace, ((loginData != null) ? loginData.Uid : null) ?? "", ResourceDiffUpdaterManager.Instance.TraceId.ToString(), 1).Report();
			SetActive(visibility: false);
		});
		UUILayoutBase layout = GetLayout(1);
		AActor owner = ((UActorComponent)GetItem(0)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		HotFixTabLayout = new HotFixLayout<HotFixDownLoadTabItem, IHotFixDownLoadTabItemData>(layout, () => new HotFixDownLoadTabItem
		{
			OnClickExtendToggleCallBack = OnClickToggle
		}, gridActor);
		HotFixManager.SetLocalText(GetText(11), "PrefabTextItem_1851234659_Text");
		InitResTierItems();
	}

	private void InitResTierItems()
	{
		int[] array = new int[2] { 13, 14 };
		if (!HotFixManager.IsTierEnabled() || !CSharpScript.Launcher.Platform.Platform.Instance.IsMobilePlatform() || !HotFixManager.IsMobileHighEndDevice())
		{
			int[] array2 = array;
			foreach (int index in array2)
			{
				UUIItem? item = GetItem(index);
				if (item != null)
				{
					item.SetUIActive(false);
				}
			}
			return;
		}
		ETier localResourceQualityTier = HotFixManager.GetLocalResourceQualityTier();
		ETier recommendTier = HotFixManager.GetRecommendTier();
		List<ETier> list = new List<ETier>(HotFixManager.GetSupportedResourceQualityTiers());
		list.Reverse();
		for (int j = 0; j < array.Length; j++)
		{
			UUIItem item2 = GetItem(array[j]);
			if (j >= list.Count)
			{
				if (item2 != null)
				{
					item2.SetUIActive(false);
				}
				continue;
			}
			ETier eTier = list[j];
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			HotFixResTierItem hotFixResTierItem = AttachElement<HotFixResTierItem>(array[j]);
			hotFixResTierItem.RefreshItem(eTier);
			bool flag = localResourceQualityTier == ETier.None && eTier == recommendTier;
			bool showTag = ((localResourceQualityTier == ETier.None) ? flag : (eTier == localResourceQualityTier));
			hotFixResTierItem.SetCurrentTag(showTag, flag);
			hotFixResTierItem.BindClickCallback((ETier clickedTier, UUIExtendToggle toggle) =>
			{
				OnClickResTierItemToggle(clickedTier, toggle);
			});
			ResTierItems.Add(hotFixResTierItem);
		}
	}

	private int GetDefaultSelectedIndex()
	{
		List<ETier> list = new List<ETier>(HotFixManager.GetSupportedResourceQualityTiers());
		list.Reverse();
		ETier? targetResourceQualityTier = HotFixManager.GetTargetResourceQualityTier();
		if (targetResourceQualityTier.HasValue)
		{
			int num = list.IndexOf(targetResourceQualityTier.Value);
			if (num >= 0)
			{
				return num;
			}
		}
		ETier localResourceQualityTier = HotFixManager.GetLocalResourceQualityTier();
		if (localResourceQualityTier != ETier.None)
		{
			int num2 = list.IndexOf(localResourceQualityTier);
			if (num2 >= 0)
			{
				return num2;
			}
		}
		int num3 = list.IndexOf(HotFixManager.GetRecommendTier());
		if (num3 < 0)
		{
			return 0;
		}
		return num3;
	}

	private void OnClickResTierItemToggle(ETier tier, UUIExtendToggle toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentSelectResTierToggle = CurrentSelectResTierToggle;
		if (currentSelectResTierToggle != null)
		{
			currentSelectResTierToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectResTierToggle = toggle;
		HotFixManager.SelectResourceQualityTier = tier;
		RefreshRightBtnText();
		ResourceDiffUpdaterManager.Instance.SwitchResTier(tier);
		if (SelectTabIndex >= 0)
		{
			RefreshTabContent(SelectTabIndex);
			for (int i = 0; i < 2; i++)
			{
				((HotFixDownLoadTabItem)HotFixTabLayout.GetLayoutItemByIndex(i)).RefreshSpace();
			}
		}
	}

	protected override void OnHide()
	{
		HotPatchInputManager.Instance.UnRegisterInputAxis("手柄右摇杆垂直方向", InputAxis);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左摇杆上", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左摇杆下", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左边上键", InputAction);
		HotPatchInputManager.Instance.UnRegisterInputAction("手柄左边下键", InputAction);
	}

	protected override void OnShow()
	{
		if (!HasCapturedClearResourceQualityTier)
		{
			ETier localResourceQualityTier = HotFixManager.LocalResourceQualityTier;
			ClearResourceQualityTier = ((HotFixManager.IsTierEnabled() && localResourceQualityTier != ETier.None) ? new ETier?(localResourceQualityTier) : ((ETier?)null));
			HasCapturedClearResourceQualityTier = true;
		}
		if (ResTierItems.Count > 0)
		{
			ResTierItems[GetDefaultSelectedIndex()].SetToggleState(isOn: true);
		}
		else
		{
			ResourceDiffUpdaterManager.Instance.SwitchResTier(GetSelectTier());
		}
		List<IHotFixDownLoadTabItemData> list = new List<IHotFixDownLoadTabItemData>();
		for (int i = 1; i <= 2; i++)
		{
			HotFixDownLoadTabItemData item = new HotFixDownLoadTabItemData
			{
				TabId = i
			};
			list.Add(item);
		}
		HotFixTabLayout.RefreshByData(list);
		((HotFixDownLoadTabItem)HotFixTabLayout.GetLayoutItemByIndex(0)).Select();
		long clearSpaceByCapturedTier = GetClearSpaceByCapturedTier();
		((UUISelectableComponent)GetButton(9)).SetSelfInteractive(clearSpaceByCapturedTier > 0);
		HotFixBtnUiItem element = GetElement<HotFixBtnUiItem>(9);
		if (clearSpaceByCapturedTier > 0)
		{
			element.SetText("HotFixSubPackageClearButton_Out", HotFixManager.ByteConverter(clearSpaceByCapturedTier));
		}
		else
		{
			element.SetText("HotFixSubPackageHaveNoSpaceClear");
		}
		HotPatchInputManager.Instance.RegisterInputAxis("手柄右摇杆垂直方向", InputAxis);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左摇杆上", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左摇杆下", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左边上键", InputAction);
		HotPatchInputManager.Instance.RegisterInputAction("手柄左边下键", InputAction);
		LauncherStorageLib.Instance.DeleteDeviceSaved(ELauncherStorageDeviceKey.TargetResourceQualityTier);
	}

	private void OnClickToggle(int tabIndex, UUIExtendToggle toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		RefreshTabContent(tabIndex);
	}

	private void RefreshTabContent(int tabIndex)
	{
		SelectTabIndex = tabIndex;
		LauncherDownLoadConfig downLoadTabConfig = LauncherConfigLib.Instance.GetDownLoadTabConfig(tabIndex.ToString());
		switch (GetSelectTier())
		{
		case ETier.HD:
			HotFixManager.SetLocalText(GetText(2), downLoadTabConfig.ContentTitleHd);
			HotFixManager.SetLocalText(GetText(3), downLoadTabConfig.ContentHd);
			break;
		case ETier.SD:
			HotFixManager.SetLocalText(GetText(2), downLoadTabConfig.ContentTitleSd);
			HotFixManager.SetLocalText(GetText(3), downLoadTabConfig.ContentSd);
			break;
		default:
			HotFixManager.SetLocalText(GetText(2), downLoadTabConfig.ContentTitle);
			HotFixManager.SetLocalText(GetText(3), downLoadTabConfig.Content);
			break;
		}
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		if (freeSpace > ResourceDiffUpdaterManager.Instance.GetResSize((EResUpdateType)SelectTabIndex, GetSelectTier()))
		{
			HotFixManager.SetLocalText(GetText(4), "DownLoadText_LeftSpace", "<color=#36cd33>" + HotFixManager.ByteConverter(freeSpace) + "</color>");
		}
		else
		{
			HotFixManager.SetLocalText(GetText(4), "DownLoadText_LeftSpace", "<color=#c25757>" + HotFixManager.ByteConverter(freeSpace) + "</color>");
		}
		RefreshRightBtnText();
	}

	public void SetFreeSpaceTipsPopActive(bool value)
	{
		SetFreeSpaceTipsPopActiveCallBack?.Invoke(value);
		LauncherLog.Instance.Info("SetHotFixDownLoadFreeSpaceTipsViewActive", ("value", (object)value));
	}

	private void InputAxis(float value, string axisName)
	{
		if (value != 0f && "手柄右摇杆垂直方向" == axisName)
		{
			((UUIScrollViewComponent)GetUiScrollViewWithScrollBar(12)).SetVelocity(value * 800f);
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
		SelectTabIndexToggle(Math.Max(0, SelectTabIndex - 1 - 1));
	}

	private void FocusNext()
	{
		SelectTabIndexToggle(Math.Min(1, SelectTabIndex - 1 + 1));
	}

	private void SelectTabIndexToggle(int index)
	{
		((HotFixDownLoadTabItem)HotFixTabLayout.GetLayoutItemByIndex(index)).Select();
	}

	private static ETier? GetSelectTier()
	{
		if (HotFixManager.SelectResourceQualityTier == ETier.None)
		{
			return null;
		}
		return HotFixManager.SelectResourceQualityTier;
	}

	public ETier? GetClearResourceQualityTier()
	{
		return ClearResourceQualityTier;
	}

	private long GetClearSpaceByCapturedTier()
	{
		if (!ClearResourceQualityTier.HasValue || ClearResourceQualityTier == HotFixManager.LocalResourceQualityTier)
		{
			return HotFixManager.GetAllCanClearSpace();
		}
		ETier localResourceQualityTier = HotFixManager.LocalResourceQualityTier;
		ResourceDiffUpdaterManager.Instance.SwitchResTier(ClearResourceQualityTier);
		long allCanClearSpace = HotFixManager.GetAllCanClearSpace();
		ResourceDiffUpdaterManager.Instance.SwitchResTier(localResourceQualityTier);
		return allCanClearSpace;
	}

	private void RefreshRightBtnText()
	{
		HotFixBtnUiItem element = GetElement<HotFixBtnUiItem>(8);
		ETier localResourceQualityTier = HotFixManager.GetLocalResourceQualityTier();
		ETier selectResourceQualityTier = HotFixManager.SelectResourceQualityTier;
		long num = ((SelectTabIndex >= 0) ? ResourceDiffUpdaterManager.Instance.GetResSize((EResUpdateType)SelectTabIndex, GetSelectTier()) : 0);
		if (HotFixManager.IsTierEnabled() && localResourceQualityTier != ETier.None && selectResourceQualityTier == localResourceQualityTier && num <= 0)
		{
			element.SetText("ResourceQualityTier");
		}
		else
		{
			element.SetText("Download_DownLoadBtnText");
		}
	}
}
