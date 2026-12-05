using System;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Launcher.DiffPatch.Update;
using CSharpScript.Launcher.Update;
using UnrealEngine;

namespace CSharpScript.Game.Manager;

public class PakManager : Singleton
{
	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static TTimerAction _003C_003E9__6_0;

		internal void _003CStartPakKeyCheckTimer_003Eb__6_0(float _)
		{
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			PakKeyUpdate.Instance.CheckPakKey((Action)null, (Action)null);
			if (VideoResUpdate.Instance.GetIsSeparateVideo())
			{
				PakKeyUpdate.Instance.CheckVideoPakKey((Action)null, (Action)null);
			}
		}
	}

	private TimerHandle? UpdateCheckTimerId;

	private TimerHandle? FileSha1CheckTimerId;

	private const int FileSha1CheckTimerInterval = 60000;

	private static PakManager? _instance;

	public static PakManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PakManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		if (UpdateCheckTimerId != null)
		{
			UpdateCheckTimerId.Remove();
			UpdateCheckTimerId = null;
		}
		UKuroPakKeyLibrary.BindPakMountedCallback(DelegateUtils.ToManualReleaseDelegate<FKuroPakMountedCallback>((Delegate)new Action<string>(OnPakMounted)));
		StartPakKeyCheckTimer();
		StartFileSha1CheckTimer();
	}

	private void OnPakMounted(string pakFilename)
	{
		Log.Instance.Info((ELogModule)10, (ELogAuthor)22, "Pak挂载", new ReadOnlySpan<(string, object)>(("Filename", (object)pakFilename)));
		ConfigMultiTextLang.ClearMultiTextLangStatementIdsAndCache();
	}

	public void TestPakMounted()
	{
		Log.Instance.Info((ELogModule)10, (ELogAuthor)22, "测试Pak挂载", default(ReadOnlySpan<(string, object)>));
		UKuroPakMountStatic.MountPak(UKuroLauncherLibrary.GameSavedDir() + "Saved/Paks/pakchunk103-WindowsNoEditor.pak", 9999);
	}

	private void StartPakKeyCheckTimer()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Expected Obj, but got Unknown
		if (!PakKeyUpdate.Instance.NeedExtPakKeys || PakKeyUpdate.Instance.UpdateCheckInterval <= 0)
		{
			return;
		}
		Log.Instance.Info((ELogModule)10, (ELogAuthor)22, "启动 pak timer.", default(ReadOnlySpan<(string, object)>));
		int num = PakKeyUpdate.Instance.UpdateCheckInterval * 1000;
		TimerSystemInstance gameplayTimeInstance = TimerSystem.GameplayTimeInstance;
		TTimerAction val = _003C_003Ec._003C_003E9__6_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Unknown result type (might be due to invalid IL or missing references)
				PakKeyUpdate.Instance.CheckPakKey((Action)null, (Action)null);
				if (VideoResUpdate.Instance.GetIsSeparateVideo())
				{
					PakKeyUpdate.Instance.CheckVideoPakKey((Action)null, (Action)null);
				}
			};
			_003C_003Ec._003C_003E9__6_0 = val2;
			val = val2;
		}
		UpdateCheckTimerId = gameplayTimeInstance.Forever(val, (float)num, 1f, (Stat)null, (string)null, false);
	}

	private void StartFileSha1CheckTimer()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		if (FileSha1CheckTimerId != null)
		{
			FileSha1CheckTimerId.Remove();
			FileSha1CheckTimerId = null;
		}
		FileSha1CheckTimerId = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			ProcessingSha1CheckResult();
		}), 60000f, 1f, (Stat)null, (string)null, false);
	}

	private void ProcessingSha1CheckResult()
	{
		if (!UKuroPakMountStatic.IsSha1CheckWorking())
		{
			int sha1CheckFailedCount = UKuroPakMountStatic.GetSha1CheckFailedCount();
			if (sha1CheckFailedCount > 0)
			{
				Log.Instance.Error((ELogModule)47, (ELogAuthor)22, "文件Sha1校验失败", new ReadOnlySpan<(string, object)>(("Count", (object)sha1CheckFailedCount)));
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ResourceVerificationFailed_Text", (string)null);
				confirmBoxDataNew.SetTextArgs(localTextNew);
				confirmBoxDataNew.FunctionMap[1] = ConfirmCallback;
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
			}
			else if (FileSha1CheckTimerId != null)
			{
				FileSha1CheckTimerId.Remove();
				FileSha1CheckTimerId = null;
			}
		}
		void ConfirmCallback()
		{
			HandleSha1CheckFailures();
		}
	}

	private void HandleSha1CheckFailures()
	{
		LoginController.Instance.LogLoginProcessLink(LoginDefine.ELoginStatus.PatchVerifyFail, (ErrorCode)0);
		UKuroPakMountStatic.UnmountAllPaks();
		UKuroPakMountStatic.DeleteSha1CheckFailedFiles();
		AppUtil.QuitGame("Pak");
	}

	public void Clear()
	{
		if (FileSha1CheckTimerId != null)
		{
			FileSha1CheckTimerId.Remove();
			FileSha1CheckTimerId = null;
		}
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<string>(OnPakMounted));
		UKuroPakKeyLibrary.UnbindPakMountedCallback();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PakManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PakManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
