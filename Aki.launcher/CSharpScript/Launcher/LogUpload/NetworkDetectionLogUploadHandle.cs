using System;
using CSharpScript.Launcher.NetworkDetection;
using UnrealEngine;

namespace CSharpScript.Launcher.LogUpload;

public class NetworkDetectionLogUploadHandle
{
	private EUploadState UpdateStateInner;

	private ESendState? UploadSendState;

	private float Rate;

	protected FOnProgress? UploadDelegate;

	public TNetworkDetectionLogUploadFinishCallBack? LogUploadFinishCallBack;

	private EUploadState UploadState
	{
		get
		{
			return UpdateStateInner;
		}
		set
		{
			UpdateStateInner = value;
		}
	}

	public void UploadLog()
	{
		switch (UploadState)
		{
		case EUploadState.Wait:
			UploadState = EUploadState.Uploading;
			StartUploadLog();
			break;
		case EUploadState.Uploading:
			if (InterruptUploadLog())
			{
				UploadState = EUploadState.Wait;
			}
			break;
		case EUploadState.FinishAndFailed:
			UploadState = EUploadState.Uploading;
			StartUploadLog();
			break;
		case EUploadState.FinishAndSuccess:
			break;
		}
	}

	protected void UploadEventCallBack(int inState, float rate)
	{
		if (UploadState == EUploadState.Uploading)
		{
			UploadSendState = (ESendState)inState;
			if (UploadSendState == ESendState.ESS_Done || UploadSendState == ESendState.ESS_Fail)
			{
				FinishUploadLog();
			}
			else if (Rate != rate && (UploadSendState == ESendState.ESS_Compressing || UploadSendState == ESendState.ESS_Sending))
			{
				Rate = rate;
			}
		}
	}

	private void FinishUploadLog()
	{
		ClearDelegate();
		bool flag = UploadSendState == ESendState.ESS_Done;
		UploadState = (flag ? EUploadState.FinishAndSuccess : EUploadState.FinishAndFailed);
		LogUploadFinishCallBack?.Invoke();
	}

	private void ClearDelegate()
	{
		UKuroTencentCOSLibrary.ClearAllProgressCallback();
		if (UploadDelegate != null)
		{
			DelegateUtils.ReleaseManualReleaseDelegate(new Action<int, float>(UploadEventCallBack));
			UploadDelegate = null;
		}
	}

	public bool InterruptUploadLog()
	{
		if (UploadSendState == ESendState.ESS_Compressing)
		{
			return false;
		}
		if (UKuroTencentCOSLibrary.IsSending())
		{
			UKuroTencentCOSLibrary.InterruptSending();
			return true;
		}
		return false;
	}

	private void StartUploadLog()
	{
		Rate = 0f;
		ClearDelegate();
		if (UploadDelegate == null)
		{
			UploadDelegate = DelegateUtils.ToManualReleaseDelegate<FOnProgress>((Delegate)new Action<int, float>(UploadEventCallBack));
		}
		LauncherLogUpload.Instance.SendLog(UploadDelegate, new SendLogReason
		{
			Reason = ELauncherLogUploadReason.Manual
		});
	}
}
