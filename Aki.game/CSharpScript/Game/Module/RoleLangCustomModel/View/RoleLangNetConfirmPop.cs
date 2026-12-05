using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel.View;

public class RoleLangNetConfirmPop(UiViewInfo info) : UiTickViewBase(info)
{
	private enum EDefine
	{
		SpriteInfoBg,
		TxtDesc,
		TxtValue,
		BtnVersionDel,
		BtnVersionPause,
		BtnVersionStar,
		BtnVersionDownload,
		PanelDone,
		PanelActiveB,
		TxtActivated,
		BtnCancel,
		BtnConfirm,
		PanelAssetInfo
	}

	protected enum EDownloadState
	{
		None,
		Downloading,
		Pause,
		Done,
		NoSpace
	}

	protected ButtonItem? CancelBtn;

	protected ButtonItem? ConfirmBtn;

	protected bool FromSettingAll;

	protected List<IRoleLangCustomLangPackageInfo> NoResourceInfo = new List<IRoleLangCustomLangPackageInfo>();

	protected long TotalSize;

	protected string TotalSizeTxt = "";

	protected bool NeedTick;

	protected EDownloadState DownloadState;

	protected bool HaveStarted;

	protected override void OnRegisterComponent()
	{
		int num = 13;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 4;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickedBtnVersionDel));
		num++;
		span2[num] = (4, new Action(OnClickedBtnVersionPause));
		num++;
		span2[num] = (5, new Action(OnClickedBtnVersionStar));
		num++;
		span2[num] = (6, new Action(OnClickedBtnVersionDownload));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		FromSettingAll = (bool)OpenParam;
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClickedClose);
		ChildPopView?.PopItem.SetMaskResponsibleState(state: false);
		CancelBtn = new ButtonItem(GetItem(10));
		CancelBtn.SetFunction(OnClickedBtnCancel);
		CancelBtn.SetShowText("VoiceDIY_Button_KeepCurrent");
		ConfirmBtn = new ButtonItem(GetItem(11));
		ConfirmBtn.SetFunction(OnClickedBtnConfirm);
		InitData();
		InitBtnState();
	}

	protected override void OnTick(float deltaTime)
	{
		if (NeedTick)
		{
			if (DownloadState == EDownloadState.NoSpace)
			{
				RefreshState();
				return;
			}
			RefreshState();
			RefreshDownloadProgress();
		}
	}

	private void InitData()
	{
		NoResourceInfo = RoleLangCustomModel.Instance.CheckNoResourceInfo();
		if (NoResourceInfo.Count > 0)
		{
			UUIItem? item = GetItem(12);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			GetPackageSize();
			return;
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
	}

	private void InitBtnState()
	{
		bool flag = NoResourceInfo.Count > 0;
		bool flag2 = CheckSpaceEnough();
		if (!flag)
		{
			ConfirmBtn.SetShowText("VoiceDIY_Button_ApplySyncPlan");
			ConfirmBtn.SetEnableClick(state: true);
			return;
		}
		if (!flag2)
		{
			RefreshState(needButtonRefresh: false);
		}
		RefreshButtonState(isInit: true);
	}

	private void RefreshButtonState(bool isInit = false)
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		bool flag = DownloadState == EDownloadState.None;
		bool uIActive = DownloadState == EDownloadState.Downloading;
		bool flag2 = DownloadState == EDownloadState.Pause;
		bool uIActive2 = DownloadState == EDownloadState.Done;
		bool flag3 = DownloadState == EDownloadState.NoSpace;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(uIActive2);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(flag3);
		}
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(!flag);
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive);
		}
		UUIButtonComponent? button3 = GetButton(5);
		if (button3 != null)
		{
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(flag3 ? (!isInit) : flag2);
		}
		UUIButtonComponent? button4 = GetButton(6);
		if (button4 != null)
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(flag3 ? isInit : flag);
		}
		RefreshConfirm();
	}

	private void RefreshConfirm()
	{
		switch (DownloadState)
		{
		case EDownloadState.None:
			ConfirmBtn.SetEnableClick(state: true);
			ConfirmBtn.SetShowText("VoiceDIY_Button_DownloadResources");
			break;
		case EDownloadState.Downloading:
			ConfirmBtn.SetEnableClick(state: false);
			ConfirmBtn.SetShowText("VoiceDIY_Button_Downloading");
			break;
		case EDownloadState.Pause:
			ConfirmBtn.SetEnableClick(state: false);
			ConfirmBtn.SetShowText("VoiceDIY_Button_Downloading");
			break;
		case EDownloadState.Done:
			ConfirmBtn.SetEnableClick(state: true);
			ConfirmBtn.SetShowText("VoiceDIY_Button_ApplySyncPlan");
			break;
		case EDownloadState.NoSpace:
		{
			ConfirmBtn.SetEnableClick(state: true);
			string showText = (HaveStarted ? "VoiceDIY_Button_Downloading" : "VoiceDIY_Button_DownloadResources");
			ConfirmBtn.SetShowText(showText);
			break;
		}
		}
	}

	private void GetPackageSize()
	{
		long num = 0L;
		RoleLangCustomUpdateManager updateManager = RoleLangCustomModel.Instance.GetUpdateManager();
		foreach (IRoleLangCustomLangPackageInfo item2 in NoResourceInfo)
		{
			ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(updateManager.GetPackageName(item2));
			if (roleVoiceInfo != null)
			{
				long item = roleVoiceInfo.CalculateSavedSizeAndTotalSize().Item2;
				num += item;
			}
		}
		TotalSize = num;
		TotalSizeTxt = ((float)TotalSize / 1048576f).ToString("F2");
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(TotalSizeTxt + "MB", true);
		}
	}

	private void RefreshDownloadProgress()
	{
		long num = 0L;
		RoleLangCustomUpdateManager updateManager = RoleLangCustomModel.Instance.GetUpdateManager();
		foreach (IRoleLangCustomLangPackageInfo item2 in NoResourceInfo)
		{
			ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(updateManager.GetPackageName(item2));
			if (roleVoiceInfo != null)
			{
				long item = roleVoiceInfo.CalculateSavedSizeAndTotalSize().Item1;
				num += item;
			}
		}
		string text = ((float)num / 1048576f).ToString("F2");
		if (DownloadState == EDownloadState.Downloading || DownloadState == EDownloadState.Pause)
		{
			UUIText? text2 = GetText(2);
			if (text2 != null)
			{
				text2.SetText(text + "MB/" + TotalSizeTxt + "MB", true);
			}
		}
		else
		{
			UUIText? text3 = GetText(2);
			if (text3 != null)
			{
				text3.SetText(TotalSizeTxt + "MB", true);
			}
		}
	}

	private void RefreshState(bool needButtonRefresh = true)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Invalid comparison between Unknown and I4
		if (NoResourceInfo.Count == 0)
		{
			return;
		}
		EDownloadState downloadState = DownloadState;
		RoleLangCustomUpdateManager updateManager = RoleLangCustomModel.Instance.GetUpdateManager();
		if (!CheckSpaceEnough())
		{
			DownloadState = EDownloadState.NoSpace;
		}
		else if (downloadState == EDownloadState.NoSpace)
		{
			DownloadState = (HaveStarted ? EDownloadState.Pause : EDownloadState.None);
		}
		else
		{
			bool flag = true;
			foreach (IRoleLangCustomLangPackageInfo item in NoResourceInfo)
			{
				if ((int)updateManager.GetDownloadStatus(item) != 2)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				DownloadState = EDownloadState.Done;
			}
			else if (RoleLangCustomModel.Instance.IsListDownloading())
			{
				DownloadState = EDownloadState.Downloading;
			}
			else if (HaveStarted)
			{
				DownloadState = EDownloadState.Pause;
			}
		}
		if (DownloadState == downloadState)
		{
			return;
		}
		if (DownloadState == EDownloadState.NoSpace)
		{
			if (RoleLangCustomModel.Instance.IsListDownloading())
			{
				RoleLangCustomModel.Instance.PauseDownloadingList();
			}
			NeedTick = true;
		}
		else
		{
			NeedTick = DownloadState != EDownloadState.Done;
		}
		if (needButtonRefresh)
		{
			RefreshButtonState();
		}
	}

	private bool CheckSpaceEnough()
	{
		long num = 0L;
		RoleLangCustomUpdateManager updateManager = RoleLangCustomModel.Instance.GetUpdateManager();
		foreach (IRoleLangCustomLangPackageInfo item3 in NoResourceInfo)
		{
			ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(updateManager.GetPackageName(item3));
			if (roleVoiceInfo != null)
			{
				(long, long) tuple = roleVoiceInfo.CalculateSavedSizeAndTotalSize();
				long item = tuple.Item1;
				long item2 = tuple.Item2;
				num += item2 - item;
			}
		}
		string text = UKuroLauncherLibrary.GameSavedDir();
		long num2 = 0L;
		UKuroLauncherLibrary.GetTotalAndFreeSpace(text, ref num2);
		return num2 >= num + 10485760;
	}

	protected void BeforeCloseConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleLangCustomConfirm);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Tips_ExitInterface");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Cancel");
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Confirm");
		confirmBoxDataNew.SetBtnText(0, configTextByKey2);
		confirmBoxDataNew.SetBtnText(1, configTextByKey3);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseMe();
			if (FromSettingAll)
			{
				UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.RoleLangCustomView);
				UiManager.Instance.CloseViewById(viewByName.GetViewId());
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void FinishedCloseConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleLangCustomConfirm);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Tips_ExitInterface");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Cancel");
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Confirm");
		confirmBoxDataNew.SetBtnText(0, configTextByKey2);
		confirmBoxDataNew.SetBtnText(1, configTextByKey3);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			CloseMe();
			if (FromSettingAll)
			{
				UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.RoleLangCustomView);
				UiManager.Instance.CloseViewById(viewByName.GetViewId());
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void DownloadingConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleLangCustomConfirm);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Tips_ExitWhileDownload");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Cancel");
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Confirm");
		confirmBoxDataNew.SetBtnText(0, configTextByKey2);
		confirmBoxDataNew.SetBtnText(1, configTextByKey3);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			if (FromSettingAll)
			{
				UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.RoleLangCustomView);
				UiManager.Instance.CloseViewById(viewByName.GetViewId());
			}
			RoleLangCustomModel.Instance.DeletePackageList(NoResourceInfo);
			CloseMe();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void DeleteConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleLangCustomConfirm);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Tips_DeleteResources");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Cancel");
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Confirm");
		confirmBoxDataNew.SetBtnText(0, configTextByKey2);
		confirmBoxDataNew.SetBtnText(1, configTextByKey3);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RoleLangCustomModel.Instance.DeletePackageList(NoResourceInfo);
			HaveStarted = false;
			NeedTick = false;
			if (CheckSpaceEnough())
			{
				DownloadState = EDownloadState.None;
				RefreshButtonState();
			}
			else
			{
				RefreshState();
			}
			RefreshDownloadProgress();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void AfterDownloadKeepLocalConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleLangCustomConfirm);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Tips_KeepCurrentWhileDownloadCompleted");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Cancel");
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Confirm");
		confirmBoxDataNew.SetBtnText(0, configTextByKey2);
		confirmBoxDataNew.SetBtnText(1, configTextByKey3);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RoleLangCustomModel.Instance.OnClickedConfirmClose();
			CloseMe();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	protected void ApplyLocalWhileDownloadingConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.RoleLangCustomConfirm);
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Tips_KeepCurrentWhileDownload");
		confirmBoxDataNew.SetTextArgs(configTextByKey);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_ContinueDownloading");
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("VoiceDIY_Button_Confirm");
		confirmBoxDataNew.SetBtnText(0, configTextByKey2);
		confirmBoxDataNew.SetBtnText(1, configTextByKey3);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			RoleLangCustomModel.Instance.DeletePackageList(NoResourceInfo);
			RoleLangCustomModel.Instance.OnClickedConfirmClose();
			CloseMe();
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnClickedClose()
	{
		if (!HaveStarted)
		{
			BeforeCloseConfirmBox();
		}
		else if (DownloadState == EDownloadState.Done)
		{
			FinishedCloseConfirmBox();
		}
		else
		{
			DownloadingConfirmBox();
		}
	}

	private void OnClickedBtnVersionDel()
	{
		if (DownloadState == EDownloadState.Downloading)
		{
			OnClickedBtnVersionPause();
		}
		DeleteConfirmBox();
	}

	private void OnClickedBtnVersionPause()
	{
		RoleLangCustomModel.Instance.PauseDownloadingList();
		RefreshState();
	}

	private void OnClickedBtnVersionStar()
	{
		if (!CheckSpaceEnough())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_OutOfMemory");
			return;
		}
		RoleLangCustomModel.Instance.StartDownloadingList(NoResourceInfo);
		DownloadState = EDownloadState.Downloading;
		NeedTick = true;
		RefreshButtonState();
	}

	private void OnClickedBtnVersionDownload()
	{
		if (!CheckSpaceEnough())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_OutOfMemory");
			return;
		}
		RoleLangCustomModel.Instance.StartDownloadingList(NoResourceInfo);
		DownloadState = EDownloadState.Downloading;
		NeedTick = true;
		HaveStarted = true;
		RefreshButtonState();
	}

	private void OnClickedBtnCancel(int data)
	{
		if (!HaveStarted)
		{
			RoleLangCustomModel.Instance.OnClickedConfirmClose();
			CloseMe();
		}
		else if (DownloadState == EDownloadState.Done)
		{
			AfterDownloadKeepLocalConfirmBox();
		}
		else
		{
			ApplyLocalWhileDownloadingConfirmBox();
		}
	}

	private void OnClickedBtnConfirm(int data)
	{
		if (NoResourceInfo.Count == 0)
		{
			RoleLangCustomModel.Instance.OnClickedConfirmConfirm();
			CloseMe();
		}
		else if (DownloadState == EDownloadState.Done)
		{
			RoleLangCustomModel.Instance.OnClickedConfirmConfirm();
			CloseMe();
		}
		else if (!CheckSpaceEnough())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("VoiceDIY_Tips_OutOfMemory");
		}
		else
		{
			OnClickedBtnVersionDownload();
		}
	}
}
