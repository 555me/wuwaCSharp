using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Update;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class ResDownLoadView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private enum EComponentDefine
	{
		LayoutItem,
		TabLayout,
		TitleText,
		DesText,
		MemoryText,
		DownLoadBarItem,
		DownLoadBarTexture,
		SpeedText,
		LeftBtn,
		LeftBtnText,
		RightBtn,
		RightBtnText,
		DownLoadStateText,
		DoneItem
	}

	private enum EDownLoadTab
	{
		Same = 3,
		Change
	}

	private int SelectResType = -1;

	private EVideoDownloadStatus DownloadState;

	private GenericLayout<ResDownLoadViewTabItem, int> DownLoadTabLayout;

	private UUIExtendToggle CurrentSelectToggle;

	private TimerHandle? TimerHandle;

	private VideoResourceUpdateProxy? UpdateProxy;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickLeftBtn));
		num++;
		span2[num] = (10, new Action(OnClickRightBtn));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EVideoDownloadStatus>(EEventName.ResDownLoadStateRefresh, ResDownLoadStateRefresh);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ResDownLoadStateRefresh, (Delegate)new Action<EVideoDownloadStatus>(ResDownLoadStateRefresh));
	}

	protected override void OnStart()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		ChildPopView?.PopItem?.SetMaskResponsibleState(state: false);
		DownLoadTabLayout = new GenericLayout<ResDownLoadViewTabItem, int>((UUILayoutBase)(object)GetVerticalLayout(1), () => new ResDownLoadViewTabItem
		{
			OnClickExtendToggleCallBack = OnClickToggle
		});
		DownloadState = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).GetDownLoadState();
		if (UpdateProxy == null)
		{
			UpdateProxy = new VideoResourceUpdateProxy();
		}
		TimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			RefreshDownLoadState();
		}), (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
		((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (TimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(TimerHandle);
			TimerHandle = null;
		}
		if (UpdateProxy != null)
		{
			UpdateProxy = null;
		}
	}

	protected override void OnBeforeShow()
	{
		QuestResourceModel.Instance?.CalcPrepareResource();
		List<int> list = new List<int>();
		list.Add(3);
		list.Add(4);
		DownLoadTabLayout.RefreshByData(list, () =>
		{
			if (ResDownLoadModel.Instance.CurrentDownLoadVideo > 0)
			{
				EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
				if ((playerGender == EPlayerGender.Male && ResDownLoadModel.Instance.CurrentDownLoadVideo == 3) || (playerGender == EPlayerGender.Female && ResDownLoadModel.Instance.CurrentDownLoadVideo == 4))
				{
					DownLoadTabLayout.GetLayoutItemByIndex(1).SelectToggle();
				}
				else
				{
					DownLoadTabLayout.GetLayoutItemByIndex(0).SelectToggle();
				}
			}
			else
			{
				DownLoadTabLayout.GetLayoutItemByIndex(0).SelectToggle();
			}
		});
		RefreshDownLoadState();
	}

	private void ResDownLoadStateRefresh(EVideoDownloadStatus state)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		DownloadState = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).GetDownLoadState();
		RefreshDownLoadState();
	}

	private void OnClickLeftBtn()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)DownloadState == 2)
		{
			ResDownLoadModel.Instance.CurrentDownLoadVideo = -1;
			VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).CancelDownload();
		}
	}

	private void OnClickRightBtn()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Invalid comparison between Unknown and I4
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Invalid comparison between Unknown and I4
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		if (ResDownLoadModel.Instance.CurrentDownLoadVideo > 0 && SelectResType != ResDownLoadModel.Instance.CurrentDownLoadVideo)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DownLoadTips_WaitOtherDown");
		}
		else if ((int)DownloadState == 0)
		{
			long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
			if (VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)SelectResType) <= 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HaveDownLoadResTips");
				return;
			}
			if (freeSpace < VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)SelectResType))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("DownLoadTips_NotEnough");
				return;
			}
			QuestNewController.Instance.SetIsReportDownloadNotEnoughSpace(result: false);
			UniTaskExtensions.Forget<bool>(VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).Update((EVideoResSizeType)SelectResType, (IResourceUpdateView)(object)UpdateProxy));
			ResDownLoadModel.Instance.CurrentDownLoadVideo = SelectResType;
		}
		else if ((int)DownloadState == 1)
		{
			VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).Pause();
			QuestResourceModel.Instance.CalcPrepareResource();
			ResDownLoadModel.Instance.CurrentDownLoadVideo = -1;
		}
		else if ((int)DownloadState == 2)
		{
			QuestNewController.Instance.SetIsReportDownloadNotEnoughSpace(result: false);
			UniTaskExtensions.Forget<bool>(VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).Update((EVideoResSizeType)SelectResType, (IResourceUpdateView)(object)UpdateProxy));
			ResDownLoadModel.Instance.CurrentDownLoadVideo = SelectResType;
		}
	}

	private void RefreshDownLoadState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected I4, but got Unknown
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		EVideoDownloadStatus downloadState = DownloadState;
		switch ((int)downloadState)
		{
		case 0:
			ShowNoneState();
			break;
		case 3:
			GetItem(13).SetUIActive(true);
			((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(false);
			((UUIItem)GetText(4)).SetUIActive(false);
			GetItem(5).SetUIActive(false);
			break;
		case 1:
		{
			(long, long, long, long) downLoadProgress2 = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).GetDownLoadProgress();
			if (downLoadProgress2.Item3 == 0L)
			{
				GetTexture(6).SetFillAmount(0f);
				break;
			}
			((UUIItem)GetText(7)).SetUIActive(true);
			((UUIItem)GetText(4)).SetUIActive(false);
			GetItem(5).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "DownLoadText_Downing");
			float num2 = (float)downLoadProgress2.Item2 / (float)downLoadProgress2.Item3;
			string text3 = HotFixManager.ByteConverter(downLoadProgress2.Item4) + "/s ";
			string text4 = "(" + HotFixManager.ByteConverter(downLoadProgress2.Item2) + "/" + HotFixManager.ByteConverter(downLoadProgress2.Item3) + ") ";
			GetTexture(6).SetFillAmount(num2);
			string text5 = (num2 * 100f).ToString("F2").TrimEnd('0').TrimEnd('.') + "%";
			GetText(7).SetText(text3 + text4 + text5, true);
			((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(true);
			GetItem(13).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "DownLoadButton_Pause");
			break;
		}
		case 2:
		{
			((UUIItem)GetText(4)).SetUIActive(false);
			GetItem(5).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "DownLoadText_Pause");
			((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(true);
			GetItem(13).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(9), "DownLoadButton_Cancel");
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "DownLoadButton_Continue");
			(long, long, long, long) downLoadProgress = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).GetDownLoadProgress();
			if (downLoadProgress.Item3 != 0L)
			{
				float num = (float)downLoadProgress.Item2 / (float)downLoadProgress.Item3;
				string text = "(" + HotFixManager.ByteConverter(downLoadProgress.Item2) + "/" + HotFixManager.ByteConverter(downLoadProgress.Item3) + ") ";
				GetTexture(6).SetFillAmount(num);
				string text2 = (num * 100f).ToString("F2").TrimEnd('0').TrimEnd('.') + "%";
				((UUIItem)GetText(7)).SetUIActive(true);
				GetText(7).SetText(text + text2, true);
			}
			else
			{
				((UUIItem)GetText(7)).SetUIActive(false);
			}
			break;
		}
		}
	}

	private void ShowNoneState()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		if (freeSpace > VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)SelectResType))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "DownLoadText_LeftSpace", new _003C_003Ez__ReadOnlySingleElementList<object>("<color=#36cd33>" + HotFixManager.ByteConverter(freeSpace) + "</color>"));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "DownLoadText_LeftSpace", new _003C_003Ez__ReadOnlySingleElementList<object>("<color=#c25757>" + HotFixManager.ByteConverter(freeSpace) + "</color>"));
		}
		((UUIItem)GetText(4)).SetUIActive(true);
		GetItem(5).SetUIActive(false);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(true);
		GetItem(13).SetUIActive(false);
		LguiUtil.Instance.SetLocalTextNew(GetText(11), "DownLoadButton_Down");
	}

	private void OnClickToggle(int tabIndex, int resType, UUIExtendToggle toggle)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle currentSelectToggle = CurrentSelectToggle;
		if (currentSelectToggle != null)
		{
			currentSelectToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectToggle = toggle;
		SelectResType = resType;
		RefreshTabContent(tabIndex);
	}

	private void RefreshTabContent(int tabIndex)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDownLoadTabById.GetConfig(tabIndex, true);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(2);
		DownLoadTab value = config.Value;
		instance.SetLocalTextNew(text, value.ContentTitle);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text2 = GetText(3);
		value = config.Value;
		instance2.SetLocalTextNew(text2, value.Content);
		DownloadState = VideoUpdateManager.Instance.GetVideoUpdater((EVideoResSizeType)SelectResType).GetDownLoadState();
		if ((int)DownloadState == 0)
		{
			if (VideoResUpdate.Instance.GetIsResPakDownloading((EVideoResSizeType)SelectResType))
			{
				DownloadState = (EVideoDownloadStatus)2;
			}
			else if (VideoResUpdate.Instance.GetVideoResSize((EVideoResSizeType)SelectResType) == VideoResUpdate.Instance.GetVideoResSavedSize((EVideoResSizeType)SelectResType))
			{
				DownloadState = (EVideoDownloadStatus)3;
			}
		}
		RefreshDownLoadState();
	}

	protected override void OnBeforeHide()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)DownloadState == 1)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("DownLoadTips_Downing");
		}
	}
}
