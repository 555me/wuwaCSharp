using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.LogUpload;
using CSharpScript.Launcher.NetworkDetection;
using UnrealEngine;

namespace CSharpScript.Game.Module.Menu.SubViews;

public class LogUploadView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private bool IsConfirmUpload;

	private EUploadState InnerUploadState;

	private float Rate;

	private UUIText? TextDescription;

	private UUISprite? SpriteProgress;

	private ButtonItem? ContactButton;

	private ButtonItem? ConfirmButton;

	protected FOnProgress? UploadDelegate;

	private Nullable UploadSendState;

	private EKuroSdkOpenCustomerServerType OpenSourceType = EKuroSdkOpenCustomerServerType.Login;

	private bool AutoStartUpload;

	private int? ErrorCode;

	private EUploadState UploadState
	{
		get
		{
			return InnerUploadState;
		}
		set
		{
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			InnerUploadState = value;
			UUIExtendToggle extendToggle = GetExtendToggle(6);
			UUIItem item = GetItem(1);
			UUISprite sprite = GetSprite(5);
			switch (InnerUploadState)
			{
			case EUploadState.Wait:
			{
				TrySetContactButtonVisible(bVisible: true);
				ConfirmButton.SetShowText("Text_LogUpload_Text");
				TextDescription.ShowTextNew("Text_LogUploadConfirm_Text");
				((UUIItem)TextDescription).SetUIActive(true);
				string resourcePath4 = UiResourceConfig.Instance.GetResourcePath("SP_UploadState1");
				SetSpriteByPath(resourcePath4, sprite, setSize: false);
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(!AutoStartUpload);
				item.SetUIActive(false);
				break;
			}
			case EUploadState.Uploading:
			{
				TrySetContactButtonVisible(bVisible: false);
				ConfirmButton.SetShowText("Text_LogUploadCancel_Text");
				TextDescription.SetText("", true);
				string resourcePath3 = UiResourceConfig.Instance.GetResourcePath("SP_UploadState2");
				SetSpriteByPath(resourcePath3, sprite, setSize: false);
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
				item.SetUIActive(true);
				break;
			}
			case EUploadState.FinishAndSuccess:
			{
				TrySetContactButtonVisible(bVisible: true);
				ConfirmButton.SetShowText("Text_LogUploadYes_Text");
				TextDescription.ShowTextNew("Text_LogUploadSuccess_Text");
				string resourcePath2 = UiResourceConfig.Instance.GetResourcePath("SP_UploadState3");
				SetSpriteByPath(resourcePath2, sprite, setSize: false);
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
				item.SetUIActive(false);
				break;
			}
			case EUploadState.FinishAndFailed:
			{
				TrySetContactButtonVisible(bVisible: true);
				ConfirmButton.SetShowText("Text_LogUploadRetry_Text");
				int allFileNumNeedToSend = UKuroTencentCOSLibrary.GetAllFileNumNeedToSend();
				int sendedFileNum = UKuroTencentCOSLibrary.GetSendedFileNum();
				int num = allFileNumNeedToSend - sendedFileNum;
				LguiUtil.Instance.SetLocalTextNew(TextDescription, "Text_LogUploadFail_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, allFileNumNeedToSend }));
				string resourcePath = UiResourceConfig.Instance.GetResourcePath("SP_UploadState1");
				SetSpriteByPath(resourcePath, sprite, setSize: false);
				((ULGUIBehaviour)extendToggle).RootUIComp.Get().SetUIActive(false);
				item.SetUIActive(false);
				break;
			}
			}
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action<EToggleState>(OnUploadConfirmToggleClick)) };
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.SdkCustomerRedPointRefresh, (Action)RefreshRedDot);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.SdkCustomerRedPointRefresh, (Action)RefreshRedDot);
	}

	protected void RefreshRedDot()
	{
		bool customerServiceRedPointState = KuroSdkController.Instance.GetCustomerServiceRedPointState();
		ContactButton?.SetRedDotVisible(customerServiceRedPointState);
	}

	protected override void OnStart()
	{
		if (OpenParam != null && OpenParam is ILogUploadOpenParam logUploadOpenParam)
		{
			OpenSourceType = logUploadOpenParam.OpenSourceType ?? EKuroSdkOpenCustomerServerType.Login;
			AutoStartUpload = logUploadOpenParam.AutoStartUpload == true;
			ErrorCode = logUploadOpenParam.ErrorCode;
		}
		TextDescription = GetText(0);
		SpriteProgress = GetSprite(2);
		ContactButton = new ButtonItem(GetItem(3));
		ContactButton.SetFunction(OnOpenCustomerService);
		ContactButton.SetShowText("Text_LogUploadService_Text");
		ContactButton.SetActive(visibility: false);
		RefreshRedDot();
		ConfirmButton = new ButtonItem(GetItem(4));
		ConfirmButton.SetFunction(OnConfirm);
		ChildPopView?.PopItem.OverrideBackBtnCallBack(OnClose);
		if (AutoStartUpload)
		{
			IsConfirmUpload = true;
			if (CheckTimeIntervalLegal())
			{
				UploadState = EUploadState.Uploading;
				StartUploadLog();
			}
			else
			{
				UploadState = EUploadState.Wait;
			}
		}
		else
		{
			UploadState = EUploadState.Wait;
		}
	}

	protected override void OnBeforeDestroy()
	{
		ClearDelegate();
		TextDescription = null;
		SpriteProgress = null;
		ContactButton?.Destroy();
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

	private void OnOpenCustomerService(int _)
	{
		if (OpenSourceType == EKuroSdkOpenCustomerServerType.Setting)
		{
			LogController.Instance.RequestOutputDebugInfo();
		}
		KuroSdkController.Instance.OpenCustomerService(OpenSourceType);
	}

	private void OnConfirm(int _)
	{
		switch (UploadState)
		{
		case EUploadState.Wait:
			if (!IsConfirmUpload)
			{
				GenericPromptController.Instance.ShowPromptByCode("LogUploadConfirmTip");
				break;
			}
			if (!CheckTimeIntervalLegal())
			{
				GenericPromptController.Instance.ShowPromptByCode("LogUploadLimited");
				break;
			}
			UploadState = EUploadState.Uploading;
			StartUploadLog();
			break;
		case EUploadState.Uploading:
			if (InterruptUploadLog())
			{
				UploadState = EUploadState.Wait;
			}
			break;
		case EUploadState.FinishAndSuccess:
			OnClose();
			break;
		case EUploadState.FinishAndFailed:
			UploadState = EUploadState.Uploading;
			StartUploadLog();
			break;
		}
	}

	private void OnClose()
	{
		if (UploadState != EUploadState.Uploading || InterruptUploadLog())
		{
			CloseMe();
		}
	}

	private void TrySetContactButtonVisible(bool bVisible)
	{
		if (!bVisible)
		{
			ContactButton.SetActive(visibility: false);
		}
		else if (!KuroSdkController.Instance.NeedShowCustomerService())
		{
			ContactButton.SetActive(visibility: false);
		}
		else
		{
			ContactButton.SetActive(visibility: true);
		}
	}

	private void ClearDelegate()
	{
		UKuroTencentCOSLibrary.ClearAllProgressCallback();
		if (UploadDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<ESendState, float>(UploadEventCallBack));
			UploadDelegate = null;
		}
	}

	private bool CheckTimeIntervalLegal()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("LogUploadTimeInterval");
		double serverTime = TimeUtil.Instance.GetServerTime();
		double? num = null;
		num = ((!Net.Instance.IsServerConnected()) ? new double?(LocalStorage.GetGlobal(ELocalStorageGlobalKey.LastTimeUploadStamp, 0.0)) : new double?(LocalStorage.GetPlayer(ELocalStoragePlayerKey.LastTimeUploadStamp, 0.0)));
		if (num.HasValue)
		{
			if (serverTime - num.Value > (double?)intConfig)
			{
				return true;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("LastTimeStamp", num.Value);
			buffer[1] = ("CurrentTimeStamp", serverTime);
			instance.Info((ELogModule)6, (ELogAuthor)38, "[LogUpload] 上传时间不合法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		return true;
	}

	private void StartUploadLog()
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Expected Obj, but got Unknown
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected Obj, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		Rate = 0f;
		SpriteProgress.SetFillAmount(0f);
		ClearDelegate();
		if (UploadDelegate == null)
		{
			UploadDelegate = DelegateUtils.ToManualReleaseDelegate<FOnProgress>((Delegate)new Action<ESendState, float>(UploadEventCallBack));
		}
		if (OpenSourceType == EKuroSdkOpenCustomerServerType.Setting)
		{
			LogController.Instance.RequestOutputDebugInfo();
		}
		if (ErrorCode.HasValue)
		{
			LauncherLogUpload.Instance.SendLog(UploadDelegate, (ISendLogReason)new SendLogReason
			{
				Reason = (ELauncherLogUploadReason)3,
				Info = ErrorCode.Value.ToString()
			});
		}
		else if (AutoStartUpload)
		{
			LauncherLogUpload.Instance.SendLog(UploadDelegate, (ISendLogReason)new SendLogReason
			{
				Reason = (ELauncherLogUploadReason)2
			});
		}
		else
		{
			LauncherLogUpload.Instance.SendLog(UploadDelegate, (ISendLogReason)new SendLogReason
			{
				Reason = (ELauncherLogUploadReason)0
			});
		}
	}

	private bool InterruptUploadLog()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)UploadSendState.GetValueOrDefault() == 1)
		{
			GenericPromptController.Instance.ShowPromptByCode("LogUploadCompressingTip");
			return false;
		}
		if (UKuroTencentCOSLibrary.IsSending())
		{
			UKuroTencentCOSLibrary.InterruptSending();
			GenericPromptController.Instance.ShowPromptByCode("LogUploadCancelTip");
			return true;
		}
		return false;
	}

	private void FinishUploadLog()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		ClearDelegate();
		bool flag = (int)UploadSendState.GetValueOrDefault() == 5;
		UploadState = (flag ? EUploadState.FinishAndSuccess : EUploadState.FinishAndFailed);
		double serverTime = TimeUtil.Instance.GetServerTime();
		bool flag2 = Net.Instance.IsServerConnected();
		if (flag)
		{
			if (flag2)
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.LastTimeUploadStamp, serverTime);
			}
			else
			{
				LocalStorage.SetGlobal(ELocalStorageGlobalKey.LastTimeUploadStamp, serverTime);
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("IsLogin", flag2);
		buffer[1] = ("Success", flag);
		buffer[2] = ("TimeStamp", serverTime);
		instance.Info((ELogModule)6, (ELogAuthor)38, "[LogUpload] 上传结束", (ReadOnlySpan<(string, object)>)buffer);
	}

	protected void UploadEventCallBack(ESendState state, float rate)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Invalid comparison between Unknown and I4
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Invalid comparison between Unknown and I4
		if (UploadState == EUploadState.Uploading)
		{
			UploadSendState = state;
			if ((int)UploadSendState.GetValueOrDefault() == 5 || (int)UploadSendState.GetValueOrDefault() == 4)
			{
				FinishUploadLog();
			}
			else if (Rate != rate && ((int)UploadSendState.GetValueOrDefault() == 1 || (int)UploadSendState.GetValueOrDefault() == 2))
			{
				string item = Math.Round(rate * 100f) + "%";
				string textStringId = (((int)UploadSendState.GetValueOrDefault() == 1) ? "Text_LogCompressing_Text" : "Text_LogUploading_Text");
				LguiUtil.Instance.SetLocalTextNew(TextDescription, textStringId, new _003C_003Ez__ReadOnlySingleElementList<object>(item));
				SpriteProgress.SetFillAmount(rate);
				Rate = rate;
			}
		}
	}
}
