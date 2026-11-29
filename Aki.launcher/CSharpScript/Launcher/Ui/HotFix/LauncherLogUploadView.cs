using System;
using CSharpScript.Launcher.LogUpload;
using CSharpScript.Launcher.NetworkDetection;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.Ui.HotFix;

public class LauncherLogUploadView : LaunchComponentsAction
{
	private static class EComponents
	{
		public const int TextDescription = 0;

		public const int ProgressBar = 1;

		public const int SpriteBar = 2;

		public const int ButtonContact = 3;

		public const int ButtonConfirm = 4;

		public const int SpriteIcon = 5;

		public const int ToggleConfirm = 6;

		public const int ButtonClose = 7;

		public const int TxtConsent = 8;

		public const int ConfirmTxt = 9;
	}

	private enum EUploadState
	{
		Wait,
		Uploading,
		FinishAndSuccess,
		FinishAndFailed
	}

	private bool IsConfirmUpload;

	private EUploadState InnerUploadState;

	private float Rate;

	private FOnProgress? UploadDelegate;

	private ESendState? UploadSendState;

	private const string ICON_UPLOAD = "/Game/Aki/UI/Module/HotFix/Image/T_UpLoadA.T_UpLoadA";

	private const string ICON_UPLOADING = "/Game/Aki/UI/Module/HotFix/Image/T_UpLoadB.T_UpLoadB";

	private const string ICON_SUCCESS = "/Game/Aki/UI/Module/HotFix/Image/T_UpLoadC.T_UpLoadC";

	private UUITexture? _progressBarTexture;

	public int? ErrorCode { get; set; }

	public bool AutoStartUpload { get; set; }

	private UUITexture? ProgressBarTexture
	{
		get
		{
			if (_progressBarTexture == null)
			{
				_progressBarTexture = GetTexture(2);
			}
			return _progressBarTexture;
		}
	}

	private EUploadState UploadState
	{
		get
		{
			return InnerUploadState;
		}
		set
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
			InnerUploadState = value;
			UUIExtendToggle extendToggle = GetExtendToggle(6);
			UUIItem item = GetItem(1);
			UUIText text = GetText(9);
			UUIText text2 = GetText(0);
			switch (InnerUploadState)
			{
			case EUploadState.Wait:
				SetIcon("/Game/Aki/UI/Module/HotFix/Image/T_UpLoadA.T_UpLoadA");
				if (text != null)
				{
					HotFixManager.SetLocalText(text, "LogUpload_Upload");
				}
				if (text2 != null)
				{
					HotFixManager.SetLocalText(text2, "LogUpload_ConfirmDesc");
					((UUIItem)text2).SetUIActive(true);
				}
				if (extendToggle != null)
				{
					UUIItem val3 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
					if (val3 != null)
					{
						val3.SetUIActive(!AutoStartUpload);
					}
				}
				if (item != null)
				{
					item.SetUIActive(false);
				}
				break;
			case EUploadState.Uploading:
				SetIcon("/Game/Aki/UI/Module/HotFix/Image/T_UpLoadB.T_UpLoadB");
				if (text != null)
				{
					HotFixManager.SetLocalText(text, "LogUpload_Cancel");
				}
				if (text2 != null)
				{
					text2.SetText("", true);
					((UUIItem)text2).SetUIActive(true);
				}
				if (extendToggle != null)
				{
					UUIItem val4 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
					if (val4 != null)
					{
						val4.SetUIActive(false);
					}
				}
				if (item != null)
				{
					item.SetUIActive(true);
				}
				break;
			case EUploadState.FinishAndSuccess:
				SetIcon("/Game/Aki/UI/Module/HotFix/Image/T_UpLoadC.T_UpLoadC");
				if (text != null)
				{
					HotFixManager.SetLocalText(text, "LogUpload_Confirm");
				}
				if (text2 != null)
				{
					HotFixManager.SetLocalText(text2, "LogUpload_Success");
					((UUIItem)text2).SetUIActive(true);
				}
				if (extendToggle != null)
				{
					UUIItem val2 = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
					if (val2 != null)
					{
						val2.SetUIActive(false);
					}
				}
				if (item != null)
				{
					item.SetUIActive(false);
				}
				break;
			case EUploadState.FinishAndFailed:
				SetIcon("/Game/Aki/UI/Module/HotFix/Image/T_UpLoadA.T_UpLoadA");
				if (text != null)
				{
					HotFixManager.SetLocalText(text, "LogUpload_Retry");
				}
				if (text2 != null)
				{
					int allFileNumNeedToSend = UKuroTencentCOSLibrary.GetAllFileNumNeedToSend();
					int sendedFileNum = UKuroTencentCOSLibrary.GetSendedFileNum();
					int num = allFileNumNeedToSend - sendedFileNum;
					HotFixManager.SetLocalText(text2, "LogUpload_Failed", num.ToString(), allFileNumNeedToSend.ToString());
					((UUIItem)text2).SetUIActive(true);
				}
				if (extendToggle != null)
				{
					UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
					if (val != null)
					{
						val.SetUIActive(false);
					}
				}
				if (item != null)
				{
					item.SetUIActive(false);
				}
				break;
			}
		}
	}

	private void SetIcon(string path)
	{
		UUITexture texture = GetTexture(5);
		if (texture != null)
		{
			UTexture2D val = LauncherResourceLib.Instance.Load<UTexture2D>(path, 0, "js_call_launch");
			if (val != null)
			{
				((UUITextureBase)texture).SetTexture((UTexture)(object)val);
			}
		}
	}

	protected override void OnStart()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(4);
		if (button != null)
		{
			button.OnClickCallBack.Bind((Action)OnConfirm);
		}
		UUIButtonComponent button2 = GetButton(3);
		if (button2 != null)
		{
			UUIItem val = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIButtonComponent button3 = GetButton(7);
		if (button3 != null)
		{
			button3.OnClickCallBack.Bind((Action)OnClose);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnUploadConfirmToggleClick);
		}
		UploadState = EUploadState.Wait;
	}

	protected override void OnShow()
	{
		base.OnShow();
		RefreshConsentText();
		if (AutoStartUpload)
		{
			IsConfirmUpload = true;
			ClearDelegate();
			Rate = 0f;
			UploadSendState = null;
			UploadState = EUploadState.Uploading;
			StartUploadLog();
		}
	}

	private void RefreshConsentText()
	{
		UUIText text = GetText(8);
		if (text != null)
		{
			HotFixManager.SetLocalText(text, "CustomerDescText");
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelegate();
		UUIButtonComponent button = GetButton(4);
		if (button != null)
		{
			((FScriptDelegate)button.OnClickCallBack).Unbind();
		}
		UUIButtonComponent button2 = GetButton(3);
		if (button2 != null)
		{
			((FScriptDelegate)button2.OnClickCallBack).Unbind();
		}
		UUIButtonComponent button3 = GetButton(7);
		if (button3 != null)
		{
			((FScriptDelegate)button3.OnClickCallBack).Unbind();
		}
		UUIExtendToggle extendToggle = GetExtendToggle(6);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnUploadConfirmToggleClick);
		}
	}

	private void OnUploadConfirmToggleClick(EToggleState state)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if (!AutoStartUpload)
		{
			IsConfirmUpload = (int)state == 1;
		}
	}

	private void OnClose()
	{
		SetActive(visibility: false);
	}

	private void OnConfirm()
	{
		switch (UploadState)
		{
		case EUploadState.Wait:
			if (!IsConfirmUpload)
			{
				LauncherLog.Instance.Info("[LauncherLogUpload] Please confirm upload first", default(ReadOnlySpan<(string, object)>));
				break;
			}
			UploadState = EUploadState.Uploading;
			StartUploadLog();
			break;
		case EUploadState.Uploading:
			if (InterruptUploadLog())
			{
				UploadState = EUploadState.Wait;
				ClearDelegate();
				Rate = 0f;
				UploadSendState = null;
			}
			break;
		case EUploadState.FinishAndSuccess:
			SetActive(visibility: false);
			break;
		case EUploadState.FinishAndFailed:
			UploadState = EUploadState.Uploading;
			StartUploadLog();
			break;
		}
	}

	private void StartUploadLog()
	{
		Rate = 0f;
		UUITexture? progressBarTexture = ProgressBarTexture;
		if (progressBarTexture != null)
		{
			progressBarTexture.SetFillAmount(0f);
		}
		ClearDelegate();
		if (UploadDelegate == null)
		{
			UploadDelegate = DelegateUtils.ToManualReleaseDelegate<FOnProgress>((Delegate)new Action<ESendState, float>(UploadEventCallBack));
		}
		if (ErrorCode.HasValue)
		{
			LauncherLogUpload.Instance.SendLog(UploadDelegate, new SendLogReason
			{
				Reason = ELauncherLogUploadReason.ErrorPopupWithCode,
				Info = ErrorCode.Value.ToString()
			});
		}
		else if (AutoStartUpload)
		{
			LauncherLogUpload.Instance.SendLog(UploadDelegate, new SendLogReason
			{
				Reason = ELauncherLogUploadReason.ErrorPopup
			});
		}
		else
		{
			LauncherLogUpload.Instance.SendLog(UploadDelegate, new SendLogReason
			{
				Reason = ELauncherLogUploadReason.Manual
			});
		}
	}

	private bool InterruptUploadLog()
	{
		if (UploadSendState == ESendState.ESS_Compressing)
		{
			LauncherLog.Instance.Info("[LauncherLogUpload] Cannot interrupt during compression", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (UKuroTencentCOSLibrary.IsSending())
		{
			UKuroTencentCOSLibrary.InterruptSending();
			LauncherLog.Instance.Info("[LauncherLogUpload] Upload interrupted", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		return false;
	}

	private void FinishUploadLog()
	{
		ClearDelegate();
		bool flag = UploadSendState == ESendState.ESS_Done;
		UploadState = (flag ? EUploadState.FinishAndSuccess : EUploadState.FinishAndFailed);
		LauncherLog.Instance.Info("[LauncherLogUpload] Upload finished", ("Success", (object)flag));
	}

	private void UploadEventCallBack(ESendState state, float rate)
	{
		if (UploadState != EUploadState.Uploading)
		{
			return;
		}
		UploadSendState = state;
		if (UploadSendState == ESendState.ESS_Done || UploadSendState == ESendState.ESS_Fail)
		{
			FinishUploadLog();
		}
		else
		{
			if (Rate == rate || (UploadSendState != ESendState.ESS_Compressing && UploadSendState != ESendState.ESS_Sending))
			{
				return;
			}
			int value = (int)(rate * 100f);
			string text = $"{value}%";
			UUIText text2 = GetText(0);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(true);
				if (UploadSendState == ESendState.ESS_Compressing)
				{
					HotFixManager.SetLocalText(text2, "LogUpload_Compressing", text);
				}
				else
				{
					HotFixManager.SetLocalText(text2, "LogUpload_Uploading", text);
				}
			}
			UUITexture? progressBarTexture = ProgressBarTexture;
			if (progressBarTexture != null)
			{
				progressBarTexture.SetFillAmount(rate);
			}
			Rate = rate;
		}
	}

	private void ClearDelegate()
	{
		UKuroTencentCOSLibrary.ClearAllProgressCallback();
		if (UploadDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<ESendState, float>(UploadEventCallBack));
			UploadDelegate = null;
		}
	}
}
