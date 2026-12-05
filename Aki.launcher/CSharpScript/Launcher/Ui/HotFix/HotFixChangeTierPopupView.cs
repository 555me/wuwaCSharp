using System;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Platform;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using CSharpScript.Launcher.Util;

namespace CSharpScript.Launcher.Ui.HotFix;

public class HotFixChangeTierPopupView : HotFixPopupUiView
{
	public Action<bool>? SetDownLoadActiveCallBack;

	private bool IsCalculatingSize;

	public void ShowChangeTier(EResUpdateType resDownLoadType, ETier oldTier, ETier newTier)
	{
		if (IsCalculatingSize)
		{
			return;
		}
		IsCalculatingSize = true;
		try
		{
			DoShowChangeTier(resDownLoadType, oldTier, newTier);
		}
		catch (Exception ex)
		{
			LauncherLog.Instance.Error("切档弹窗计算/刷新异常，返回下载界面", ("err", (object)ex.ToString()));
			CloseAndBackToDownLoad();
		}
		finally
		{
			IsCalculatingSize = false;
		}
	}

	private void DoShowChangeTier(EResUpdateType resDownLoadType, ETier oldTier, ETier newTier)
	{
		string resourceQualityTierName = HotFixManager.GetResourceQualityTierName(oldTier);
		string resourceQualityTierName2 = HotFixManager.GetResourceQualityTierName(newTier);
		long resourceQualityTierInstalledSize = HotFixManager.GetResourceQualityTierInstalledSize(oldTier);
		long resSize = ResourceDiffUpdaterManager.Instance.GetResSize(resDownLoadType, newTier);
		long num = VideoResUpdate.Instance.GetFreeSpace() + resourceQualityTierInstalledSize;
		SetConfirmationTitle(EHotFixTextId.HotFixTipsTitle.ToString());
		SetConfirmationCloseButtonActive(value: true);
		SetConfirmationCloseButtonCallBack(() =>
		{
			CloseAndBackToDownLoad();
		});
		if (num < resSize)
		{
			string text = HotFixManager.ByteToGbNumber(resSize - resourceQualityTierInstalledSize);
			SetConfirmationContent("ResourceQualityTier_ChangeTierSpaceTips", resourceQualityTierName, resourceQualityTierName2, text);
			SetConfirmationLeftButtonActive(value: false);
			SetConfirmationRightButtonActive(value: false);
			SetConfirmationMiddleButtonActive(value: true);
			SetConfirmationMiddleButtonText("ConfirmText");
			SetConfirmationMiddleButtonCallBack(() =>
			{
				CloseAndBackToDownLoad();
			});
		}
		else
		{
			string text2 = HotFixManager.ByteToGbNumber(resourceQualityTierInstalledSize);
			string text3 = HotFixManager.ByteToGbNumber(resSize);
			SetConfirmationContent("ResourceQualityTier_ChangeTierSpaceTips2", resourceQualityTierName, resourceQualityTierName2, text2, text3);
			SetConfirmationMiddleButtonActive(value: false);
			SetConfirmationLeftButtonActive(value: true);
			SetConfirmationRightButtonActive(value: true);
			SetConfirmationLeftButtonText(EHotFixTextId.HotFixCancel.ToString());
			SetConfirmationRightButtonText("ConfirmText");
			SetConfirmationLeftButtonCallBack(() =>
			{
				CloseAndBackToDownLoad();
			});
			SetConfirmationRightButtonCallBack(() =>
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("oldTier", oldTier);
				buffer[1] = ("newTier", newTier);
				instance.Info("HotFixChangeTierPopupView-确定切换档位", buffer);
				if (CSharpScript.Launcher.Platform.Platform.Instance.IsWindowsOnlyPlatform())
				{
					LauncherLog.Instance.Error("HotFixChangeTierPopupView-Windows不应在游戏内切换资源档位或包体类型", default(ReadOnlySpan<(string, object)>));
				}
				LauncherPackageStateLib.SetSavedPackageType(newTier, resDownLoadType);
				LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.ResourceQualityTier, newTier);
				SetActive(visibility: false);
				HotFixManager.ApplyTierChangeHandler?.Invoke(oldTier, newTier);
			});
		}
		SetActive(visibility: true);
	}

	private void CloseAndBackToDownLoad()
	{
		SetActive(visibility: false);
		SetDownLoadActiveCallBack?.Invoke(obj: true);
	}
}
