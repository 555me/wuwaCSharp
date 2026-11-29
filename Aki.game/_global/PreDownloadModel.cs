using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.PreDownload;
using CSharpScript.Launcher.Ui.HotFix;
using CSharpScript.Launcher.Util;
using UnrealEngine;

[Model(0)]
public class PreDownloadModel : ModelBase
{
	private bool HasDownloadStarted;

	private EPreDownloadMode CurrentDownloadMode;

	private bool IsBinPatch;

	public BinPatchData BinPatch;

	public UpdateDownData UpdateData;

	private PreDownloadNoView PreDownloadNoViewObj;

	private static PreDownloadModel? _Instance;

	public static PreDownloadModel Instance => _Instance;

	public bool GetHasStartDownload()
	{
		return HasDownloadStarted;
	}

	public void SetDownloadMode(EPreDownloadMode newMode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		CurrentDownloadMode = newMode;
	}

	public EPreDownloadMode GetDownloadMode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return CurrentDownloadMode;
	}

	protected override bool OnInit()
	{
		AddEvents();
		PreDownloadNoViewObj = new PreDownloadNoView();
		return true;
	}

	protected override bool OnClear()
	{
		RemoveEvents();
		IPreDownload val = PreDownloadManager.Get();
		val.RemoveCompleteEvent((Action)OnPreDownloadComplete);
		val.Stop();
		PreDownloadNoViewObj = null;
		return true;
	}

	protected void AddEvents()
	{
		ReConnectModel.Instance.NetworkListener.NetworkChangeDelegate.Add((Action<byte>)OnNetworkTypeChange);
		EventSystem.Instance.Add(EEventName.ReConnectSuccess, (Action)OnReconnect);
		EventSystem.Instance.Add(EEventName.ReConnectFail, (Action)OnReconnect);
		HotFixManager.MobilePreDownloadApplyTierChangeHandler = (ETier oldTier, ETier newTier) =>
		{
			ResetPreDownloadState();
		};
	}

	protected void RemoveEvents()
	{
		ReConnectModel.Instance.NetworkListener.NetworkChangeDelegate.Remove((Action<byte>)OnNetworkTypeChange);
		EventSystem.Instance.Remove(EEventName.ReConnectSuccess, (Action)OnReconnect);
		EventSystem.Instance.Remove(EEventName.ReConnectFail, (Action)OnReconnect);
		HotFixManager.MobilePreDownloadApplyTierChangeHandler = null;
	}

	private void ResetPreDownloadState()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		HasDownloadStarted = false;
		CurrentDownloadMode = (EPreDownloadMode)0;
		IsBinPatch = false;
		BinPatch = null;
		UpdateData = null;
	}

	public bool IsPreDownloadAvailable()
	{
		IPreDownload val = PreDownloadManager.Get();
		if (Info.Instance.IsMobilePlatform())
		{
			return val.IsPreDownloadEnabled();
		}
		return false;
	}

	public bool IsComplete()
	{
		return PreDownloadManager.Get().IsComplete();
	}

	private void OnNetworkTypeChange(byte newType)
	{
		IPreDownload val = PreDownloadManager.Get();
		if (IsPreDownloadAvailable() && val.IsDownloading() && newType == 3)
		{
			PausePreDownload(EPreDownloadPauseType.NetSwitch);
			PreDownloadController.Instance.OnCellNetTypeChanged();
		}
	}

	public bool HasClickBtnCheck()
	{
		if (IsPreDownloadAvailable())
		{
			return !HasDownloadStarted;
		}
		return false;
	}

	public void StartPreDownload()
	{
		IPreDownload val = PreDownloadManager.Get();
		if (!HasDownloadStarted)
		{
			val.AddCompleteEvent((Action)OnPreDownloadComplete);
		}
		HasDownloadStarted = true;
		if (!IsSpaceEnough())
		{
			long num = val.GetDownloadSize() / 1048576;
			PreDownloadDownloadNoSpaceBeforeStartRecord logData = new PreDownloadDownloadNoSpaceBeforeStartRecord(val.GetNeedSpace() / 1048576 + num);
			LogReportController.Instance.LogReport(logData);
			NoSpaceConfirmBox();
			EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
			val.Start((EPreDownloadMode)0);
		}
	}

	public void ResumePreDownload()
	{
		IPreDownload val = PreDownloadManager.Get();
		if (!HasDownloadStarted)
		{
			StartPreDownload();
			return;
		}
		HasDownloadStarted = true;
		val.Resume();
		EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
	}

	public void PausePreDownload(EPreDownloadPauseType pauseReason)
	{
		if (pauseReason > EPreDownloadPauseType.None)
		{
			PreDownloadPauseRecord logData = new PreDownloadPauseRecord((int)pauseReason);
			LogReportController.Instance.LogReport(logData);
		}
		PreDownloadManager.Get().Stop();
		EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
	}

	public void SwitchResumeOrPause()
	{
		if (PreDownloadManager.Get().IsDownloading())
		{
			PausePreDownload(EPreDownloadPauseType.Player);
		}
		else if (!IsSpaceEnough())
		{
			NoSpaceConfirmBox();
			EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
		}
		else
		{
			ResumePreDownload();
		}
	}

	private void OnReconnect()
	{
		IPreDownload val = PreDownloadManager.Get();
		if (IsPreDownloadAvailable() && val.IsDownloading())
		{
			PausePreDownload(EPreDownloadPauseType.Reconnect);
		}
	}

	public void SwitchDownloadMode()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		if ((int)CurrentDownloadMode == 0)
		{
			if (UiManager.Instance.IsViewShow(EUiViewName.PreDownloadView))
			{
				SetDownloadMode((EPreDownloadMode)1);
			}
		}
		else
		{
			SetDownloadMode((EPreDownloadMode)0);
		}
		if (UiManager.Instance.IsViewShow(EUiViewName.PreDownloadView))
		{
			PreDownloadDownloadModeSwitchRecord logData = new PreDownloadDownloadModeSwitchRecord(((int)CurrentDownloadMode == 1) ? 1 : 2);
			LogReportController.Instance.LogReport(logData);
			EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
		}
	}

	private bool IsSpaceEnough()
	{
		IPreDownload val = PreDownloadManager.Get();
		string text = UKuroLauncherLibrary.GameSavedDir();
		long num = 0L;
		UKuroLauncherLibrary.GetTotalAndFreeSpace(text, ref num);
		long needSpace = val.GetNeedSpace();
		return num >= needSpace + 10485760;
	}

	private void NoSpaceConfirmBox()
	{
		IPreDownload val = PreDownloadManager.Get();
		if (UiManager.Instance.IsViewShow(EUiViewName.PreDownloadView))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreDownloadNoSpace);
			string text = val.GetNeedSpace() / 1048576 + "MB";
			confirmBoxDataNew.SetTextArgs(text);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PreDownload_NoSpace");
		}
	}

	private void OnPreDownloadComplete()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		PreDownloadDownloadModeSuccessRecord logData = new PreDownloadDownloadModeSuccessRecord(((int)CurrentDownloadMode == 1) ? 1 : 2);
		LogReportController.Instance.LogReport(logData);
		ScrollingTipsController.Instance.ShowTipsByTextId("PreDownload_Complete");
		EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
		PreDownloadManager.Get().RemoveCompleteEvent((Action)OnPreDownloadComplete);
	}

	public bool IsBinPatching()
	{
		return IsBinPatch;
	}

	public void ClearView()
	{
		PreDownloadManager.Get().SetView((IPreDownloadUiEvent)(object)PreDownloadNoViewObj);
	}

	public void OnUpdateDownData(bool bNeedWait, float rate, string fileName, string speedText, string sizeCurrent, string sizeTotal)
	{
		IsBinPatch = false;
		if (UpdateData == null)
		{
			UpdateData = new UpdateDownData();
		}
		UpdateData.NeedWait = bNeedWait;
		UpdateData.Rate = rate;
		UpdateData.FileName = fileName;
		UpdateData.SpeedText = speedText;
		UpdateData.SizeCurrent = sizeCurrent;
		UpdateData.SizeTotal = sizeTotal;
	}

	public void OnBinPatch(bool bNeedWait, float rate, string textId, params string[] args)
	{
		if (BinPatch == null)
		{
			BinPatch = new BinPatchData();
		}
		BinPatch.NeedWait = bNeedWait;
		BinPatch.Rate = rate;
		BinPatch.TextId = textId;
		BinPatch.Args = args;
		IsBinPatch = true;
	}

	public void AddEnableCheck()
	{
		PreDownloadManager.Get().AddEnabledEvent((Action)OnPreDownloadEnable);
		LauncherLog.Instance.Info("On PreDownload AddEnabledEvent", default(ReadOnlySpan<(string, object)>));
	}

	private void OnPreDownloadEnable()
	{
		PreDownloadManager.Get().TryRemoveTick();
		LauncherLog.Instance.Info("OnPreDownloadEnable And RemoveTick", default(ReadOnlySpan<(string, object)>));
		EventSystem.Instance.Emit(EEventName.OnPreDownloadAvailableUpdate);
		EventSystem.Instance.Emit(EEventName.PreDownloadStateUpdate);
	}

	public static PreDownloadModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new PreDownloadModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PreDownloadModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
