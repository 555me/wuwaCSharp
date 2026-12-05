using System;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;

[Controller(0)]
public class ConsoleParallelVersionController : ControllerBase
{
	private TimerHandle? InGameCheckTimerHandle;

	private bool IsUpdateBoxShowing;

	private static ConsoleParallelVersionController? _Instance;

	public static ConsoleParallelVersionController Instance => _Instance;

	protected override bool OnInit()
	{
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			return true;
		}
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Add(EEventName.BackLoginView, (Action)OnBackLoginView);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnBackLoginView);
		return true;
	}

	protected override bool OnClear()
	{
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			return true;
		}
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGameSuccess);
		EventSystem.Instance.Remove(EEventName.BackLoginView, (Action)OnBackLoginView);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnBackLoginView);
		StopInGameTimer();
		return true;
	}

	public void CheckOnEnterLoginServer(Action<bool> onCanEnter)
	{
		if (!Info.Instance.IsHomeConsolePlatform())
		{
			onCanEnter(obj: true);
			return;
		}
		ParallelPackageController.Instance.RefreshCdnConfigAndCheckVersion((bool needUpdate) =>
		{
			if (needUpdate)
			{
				ShowForceUpdateBox(inGame: false);
				onCanEnter(obj: false);
			}
			else
			{
				onCanEnter(obj: true);
			}
		});
	}

	private void OnEnterGameSuccess()
	{
		StartInGameTimer();
	}

	private void OnBackLoginView()
	{
		StopInGameTimer();
		IsUpdateBoxShowing = false;
	}

	private void StartInGameTimer()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Expected Obj, but got Unknown
		if (Info.Instance.IsHomeConsolePlatform())
		{
			StopInGameTimer();
			int consoleParallelPackageGap = CommonConfig.Instance.GetConsoleParallelPackageGap();
			if (consoleParallelPackageGap > 0)
			{
				float num = (float)(consoleParallelPackageGap * 60) * 1000f;
				InGameCheckTimerHandle = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnInGameCheckTick, num, 1f, (Stat)null, "ConsoleParallelVersionCheck", false);
			}
		}
	}

	private void StopInGameTimer()
	{
		if (InGameCheckTimerHandle != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(InGameCheckTimerHandle);
			InGameCheckTimerHandle = null;
		}
	}

	private void OnInGameCheckTick(float delta)
	{
		ParallelPackageController.Instance.RefreshCdnConfigAndCheckVersion((bool needUpdate) =>
		{
			if (needUpdate)
			{
				ShowForceUpdateBox(inGame: true);
			}
		});
	}

	private void ShowForceUpdateBox(bool inGame)
	{
		if (IsUpdateBoxShowing)
		{
			return;
		}
		IsUpdateBoxShowing = true;
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ConsoleParallelPackageUpdate);
		confirmBoxDataNew.NotAddChildToTopStackView = true;
		confirmBoxDataNew.DestroyFunction = () =>
		{
			IsUpdateBoxShowing = false;
		};
		string title = ConfigMultiTextLang.GetLocalTextNew("ConsoleParallelPackageUpdateDefaultTitle", (string)null) ?? "";
		string text = ConfigMultiTextLang.GetLocalTextNew("ConsoleParallelPackageUpdateDefaultDesc", (string)null) ?? "";
		confirmBoxDataNew.SetTitle(title);
		confirmBoxDataNew.SetTextArgs(text);
		confirmBoxDataNew.HasToggle = false;
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap.Add(1, () =>
		{
			if (inGame)
			{
				ReConnectController.Instance.Logout(ELogoutReason.ExitGameConfirmBox);
			}
			else
			{
				IsUpdateBoxShowing = false;
			}
		});
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		Log.Instance.Info((ELogModule)113, (ELogAuthor)28, "ConsoleParallelVersion ShowForceUpdateBox", new ReadOnlySpan<(string, object)>(("inGame", (object)inGame)));
	}

	public static ConsoleParallelVersionController GetOrCreateInstance()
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
		_Instance = new ConsoleParallelVersionController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ConsoleParallelVersionController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
