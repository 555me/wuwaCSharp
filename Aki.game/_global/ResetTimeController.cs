using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Controller(0)]
public class ResetTimeController : ControllerBase
{
	public const int PLAY_TIME_SECONDS = 172800;

	public const int AFK_TIME_SECONDS = 3600;

	public const int UPDATE_INTERVAL = 60000;

	private int PassSeconds;

	private double LastInputTime;

	private TimerHandle? TimerHandle;

	private static ResetTimeController? _Instance;

	public static ResetTimeController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Expected Obj, but got Unknown
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("PassSeconds", PassSeconds);
		buffer[1] = ("LastInputTime", LastInputTime);
		buffer[2] = ("NowSeconds", Time.Instance.NowSeconds);
		instance.Info((ELogModule)22, (ELogAuthor)4, "ResetTimeController.OnInit", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Add(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		TimerHandle = TimerSystem.Instance.Forever((TTimerAction)((float _) =>
		{
			PassSeconds += 60;
			if (PassSeconds >= 172800 && Time.Instance.NowSeconds - LastInputTime > 3600.0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("PassSeconds", PassSeconds);
				buffer2[1] = ("LastInputTime", LastInputTime);
				buffer2[2] = ("NowSeconds", Time.Instance.NowSeconds);
				instance2.Info((ELogModule)22, (ELogAuthor)4, "ResetTimeController.Logout", (ReadOnlySpan<(string, object)>)buffer2);
				ReConnectController.Instance.Logout(ELogoutReason.ResetTime);
			}
		}), 60000f, 1f, (Stat)null, (string)null, true);
		return true;
	}

	public override bool Clear()
	{
		ResetTime();
		EventSystem.Instance.Remove(EEventName.OnInputAnyKey, (Delegate)new Action<bool, FKey>(OnInputAnyKey));
		return true;
	}

	private void OnInputAnyKey(bool press, FKey key)
	{
		LastInputTime = Time.Instance.NowSeconds;
	}

	public void ResetTime()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("PassSeconds", PassSeconds);
		buffer[1] = ("LastInputTime", LastInputTime);
		buffer[2] = ("NowSeconds", Time.Instance.NowSeconds);
		instance.Info((ELogModule)22, (ELogAuthor)4, "ResetTimeController.ResetTime", (ReadOnlySpan<(string, object)>)buffer);
		if (TimerHandle != null)
		{
			TimerSystem.Instance.Remove(TimerHandle);
			TimerHandle = null;
		}
		PassSeconds = 0;
		LastInputTime = 0.0;
		UWorld? world = GlobalData.World;
		if (world != null)
		{
			world.ResetAllTimeSeconds(0f);
		}
	}

	public static ResetTimeController GetOrCreateInstance()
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
		_Instance = new ResetTimeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ResetTimeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
