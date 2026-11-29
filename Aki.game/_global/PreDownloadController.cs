using System;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.PreDownload;

[Controller(0)]
public class PreDownloadController : UiControllerBase
{
	private static PreDownloadController? _Instance;

	public static PreDownloadController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
	}

	protected override void OnRemoveEvents()
	{
	}

	public void OnPreDownloadBtnClick(bool fromLogin)
	{
		if (PreDownloadManager.Get().IsComplete())
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PreDownload_Complete");
			return;
		}
		PreDownloadEntranceRecord logData = new PreDownloadEntranceRecord(fromLogin ? 1 : 2);
		LogReportController.Instance.LogReport(logData);
		if (!PreDownloadModel.Instance.GetHasStartDownload())
		{
			OpenPreDownloadConfirmBox();
		}
		else
		{
			OpenPreDownloadView();
		}
	}

	private void OpenPreDownloadConfirmBox()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreDownloadConfirmBox);
		IPreDownload val = PreDownloadManager.Get();
		string text = val.GetDownloadSize() / 1048576 + "MB";
		string text2 = val.GetNeedSpace() / 1048576 + "MB";
		confirmBoxDataNew.FunctionMap.Add(2, OpenPreDownloadView);
		confirmBoxDataNew.SetTextArgs(text, text2);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OpenPreDownloadView()
	{
		if (RemoteInfo.Instance.PreVerConfig != null)
		{
			string packageVersion = RemoteInfo.Instance.PreVerConfig.PackageVersion;
			LocalStorage.SetGlobal(ELocalStorageGlobalKey.PreDownloadVersionRecord, packageVersion);
		}
		UiManager.Instance.OpenView(EUiViewName.PreDownloadView);
	}

	public void ClosePreDownloadView()
	{
		UiManager.Instance.CloseView(EUiViewName.PreDownloadView);
		if (PreDownloadManager.Get().IsDownloading())
		{
			PreDownloadModel.Instance.SetDownloadMode((EPreDownloadMode)0);
		}
	}

	public void OnCellNetTypeChanged()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.PreDownloadView))
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.PreDownloadNoWifi);
			confirmBoxDataNew.FunctionMap.Add(1, () =>
			{
				if (!PreDownloadModel.Instance.GetHasStartDownload() && UiManager.Instance.IsViewShow(EUiViewName.PreDownloadView))
				{
					UiManager.Instance.CloseView(EUiViewName.PreDownloadView);
				}
			});
			confirmBoxDataNew.FunctionMap.Add(2, () =>
			{
				PreDownloadModel.Instance.ResumePreDownload();
			});
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("PreDownload_ChangeCellNet");
		}
	}

	public string GetLocalText(string textTableId, params string[] args)
	{
		string hotPatchText = LauncherConfigLib.Instance.GetHotPatchText(textTableId);
		if (string.IsNullOrEmpty(hotPatchText))
		{
			return "";
		}
		string text = hotPatchText;
		if (args != null)
		{
			for (int i = 0; i < args.Length; i++)
			{
				string newValue = args[i];
				string oldValue = $"{{{i}}}";
				text = text.Replace(oldValue, newValue);
			}
		}
		return text;
	}

	public static PreDownloadController GetOrCreateInstance()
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
		_Instance = new PreDownloadController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static PreDownloadController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
