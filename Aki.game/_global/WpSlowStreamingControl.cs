using System;
using UnrealEngine;

public class WpSlowStreamingControl : Singleton
{
	private const int DefaultRestoreDelayMs = 1000;

	private int RestoreDelayMs = 1000;

	private TimerHandle? RestoreTimer;

	private bool RestorePending;

	private static WpSlowStreamingControl? _instance;

	public static WpSlowStreamingControl Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new WpSlowStreamingControl();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool SetRestoreDelayMsForGm(int delayMs)
	{
		if (delayMs < 20 || delayMs > 180000)
		{
			return false;
		}
		int restoreDelayMs = RestoreDelayMs;
		RestoreDelayMs = delayMs;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("previousDelayMs", restoreDelayMs);
		buffer[1] = ("restoreDelayMs", RestoreDelayMs);
		instance.Info((ELogModule)84, (ELogAuthor)10, "调整慢流送阻塞恢复延迟，下次触发生效", (ReadOnlySpan<(string, object)>)buffer);
		return true;
	}

	public void BeforeRestoreMainStreamingSource()
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		bool restorePending = RestorePending;
		CancelRestoreTimer();
		if (!RestorePending)
		{
			RestorePending = true;
			LoadModeManager.Instance.LoadModeApplied += OnLoadModeApplied;
		}
		UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.BlockOnSlowStreaming 0", (APlayerController)null);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("restoreDelayMs", RestoreDelayMs);
		buffer[1] = ("restarted", restorePending);
		instance.Info((ELogModule)84, (ELogAuthor)10, "恢复主流送源前关闭慢流送阻塞", (ReadOnlySpan<(string, object)>)buffer);
		RestoreTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			RestoreTimer = null;
			Restore("DelayElapsed");
		}), (float)RestoreDelayMs, (Stat)null, (string)null, true, 1f);
		if (RestoreTimer == null)
		{
			Log.Instance.Warn((ELogModule)84, (ELogAuthor)10, "慢流送阻塞恢复定时器创建失败", new ReadOnlySpan<(string, object)>(("restoreDelayMs", (object)RestoreDelayMs)));
			Restore("TimerFailed");
		}
	}

	public void Reset()
	{
		Restore("Reset");
	}

	private void Restore(string reason)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		CancelRestoreTimer();
		if (RestorePending)
		{
			RestorePending = false;
			LoadModeManager.Instance.LoadModeApplied -= OnLoadModeApplied;
			ELoadMode loadMode = LoadModeManager.Instance.GetLoadMode();
			if ((int)loadMode != 3)
			{
				UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.BlockOnSlowStreaming 1", (APlayerController)null);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("reason", reason);
				buffer[1] = ("loadMode", loadMode);
				instance.Info((ELogModule)84, (ELogAuthor)10, "恢复慢流送阻塞", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("reason", reason);
				buffer2[1] = ("loadMode", loadMode);
				instance2.Info((ELogModule)84, (ELogAuthor)10, "Loading模式下跳过恢复慢流送阻塞", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	private void CancelRestoreTimer()
	{
		if (RestoreTimer != null)
		{
			TimerSystem.Instance.Remove(RestoreTimer);
			RestoreTimer = null;
		}
	}

	private void OnLoadModeApplied(ELoadMode mode)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Invalid comparison between Unknown and I4
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (RestorePending && (int)mode != 3)
		{
			UKismetSystemLibrary.ExecuteConsoleCommand((UObject)(object)GlobalData.World, "wp.Runtime.BlockOnSlowStreaming 0", (APlayerController)null);
			Log.Instance.Info((ELogModule)84, (ELogAuthor)10, "加载模式切换后保持关闭慢流送阻塞", new ReadOnlySpan<(string, object)>(("loadMode", (object)mode)));
		}
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		WpSlowStreamingControl? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static WpSlowStreamingControl()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
