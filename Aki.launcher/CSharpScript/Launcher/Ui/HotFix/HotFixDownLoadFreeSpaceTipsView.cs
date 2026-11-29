using System;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixDownLoadFreeSpaceTipsView : LaunchComponentsAction
{
	private static class EComponentDefine
	{
		public const int NeedSpaceText = 0;

		public const int LeftSpaceText = 1;

		public const int CancelBtn = 2;

		public const int ConfirmBtn = 3;

		public const int BackBtn = 4;

		public const int TitleText = 5;

		public const int DesText = 6;

		public const int CancelText = 7;

		public const int ConfirmText = 8;
	}

	private const long MB_SIZE = 1048576L;

	public Action<bool>? SetDownLoadActiveCallBack;

	public Action<bool, Action?>? SetClearSubPackagePopActiveCallBack;

	private long CanClearSpaceSize;

	protected override void OnStart()
	{
		AttachElement<HotFixBtnUiItem>(2).BindClickCallback(OnCancelBtnClick);
		AttachElement<HotFixBtnUiItem>(3).BindClickCallback(OnConfirmBtnClick);
		HotFixManager.SetLocalText(GetText(5), "Download_NoSpace");
		HotFixManager.SetLocalText(GetText(6), "Download_Retry");
		HotFixManager.SetLocalText(GetText(8), "Download_DownLoadBtnRetry");
	}

	private void OnCancelBtnClick()
	{
		SetActive(visibility: false);
		LauncherLog.Instance.Info("HotFixDownLoadFreeSpaceTipsView CancelBtn", default(ReadOnlySpan<(string, object)>));
		if (CanClearSpaceSize > 0 && ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			if (SetClearSubPackagePopActiveCallBack != null)
			{
				SetClearSubPackagePopActiveCallBack(arg1: true, () =>
				{
					SetActive(visibility: true);
				});
			}
			int canCleanUpSpace = (int)(CanClearSpaceSize / 1048576);
			FLoginStruct? loginData = HotFixManager.LoginData;
			new InitialMobileResCleanUpViewStateLog(canCleanUpSpace, ((loginData != null) ? loginData.Uid : null) ?? "", ResourceDiffUpdaterManager.Instance.TraceId.ToString(), 2).Report();
		}
		else if (SetDownLoadActiveCallBack != null)
		{
			SetDownLoadActiveCallBack(obj: true);
		}
	}

	private void OnConfirmBtnClick()
	{
		LauncherLog.Instance.Info("HotFixDownLoadFreeSpaceTipsView ConfirmBtn", default(ReadOnlySpan<(string, object)>));
		RefreshView();
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		long needDownLoadByte = HotFixManager.NeedDownLoadByte;
		if (freeSpace > needDownLoadByte)
		{
			HotFixManager.DownLoadViewChoseDoneCallBack?.Invoke();
			HotFixManager.FreeSpaceCheckDoneCallBack?.Invoke();
			SetActive(visibility: false);
		}
		else
		{
			RefreshView();
		}
	}

	protected override void OnShow()
	{
		RefreshView();
		CanClearSpaceSize = HotFixManager.GetAllCanClearSpace();
		HotFixBtnUiItem element = GetElement<HotFixBtnUiItem>(2);
		((UUISelectableComponent)GetButton(2)).SetSelfInteractive(CanClearSpaceSize > 0);
		if (CanClearSpaceSize > 0 && ResourceDiffUpdaterManager.Instance.IsGrayBoxHit())
		{
			element.SetText("HotFixSubPackageClearButton_Out", HotFixManager.ByteConverter(CanClearSpaceSize));
			int remainingSpace = (int)(CanClearSpaceSize / 1048576);
			FLoginStruct? loginData = HotFixManager.LoginData;
			new StorageAlertLog(remainingSpace, ((loginData != null) ? loginData.Uid : null) ?? "").Report();
		}
		else
		{
			element.SetText("HotFixSubPackageHaveNoSpaceClear");
		}
	}

	private void RefreshView()
	{
		HotFixManager.SetLocalText(GetText(0), "DownLoadText_NeedSpace", HotFixManager.ByteConverter(HotFixManager.NeedDownLoadByte));
		long freeSpace = VideoResUpdate.Instance.GetFreeSpace();
		HotFixManager.SetLocalText(GetText(1), "DownLoadText_LeftSpace", "<color=#c25757>" + HotFixManager.ByteConverter(freeSpace) + "</color>");
	}
}
