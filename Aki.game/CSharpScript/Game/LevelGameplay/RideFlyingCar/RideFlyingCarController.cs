using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.RideFlyingCar;

[Controller(0)]
public class RideFlyingCarController : ControllerBase
{
	private RideFlyingCarSession? CurrentSession;

	private static RideFlyingCarController? _Instance;

	public bool IsGameplayActive => CurrentSession != null;

	public static RideFlyingCarController Instance => _Instance;

	public void EnableGameplay(IEnableRideFlyingCarUiGameplay config)
	{
		if (CurrentSession != null)
		{
			return;
		}
		RideFlyingCarSession session = new RideFlyingCarSession(config, OnSessionEnded);
		CurrentSession = session;
		EventSystem.Instance.Emit(EEventName.RideFlyingCarGameplayActiveChanged, p1: true);
		if (session.CloseRequested)
		{
			session.End();
			return;
		}
		try
		{
			UiManager.Instance.OpenView(EUiViewName.SpeedingCarView, session, (bool success, int _) =>
			{
				if (CurrentSession == session)
				{
					if (!success)
					{
						OnOpenFailed(session);
					}
					else if (session.CloseRequested)
					{
						session.View?.RequestClose();
					}
				}
			});
		}
		catch (Exception ex)
		{
			Log.Instance.ErrorWithStack((ELogModule)122, (ELogAuthor)27, "飞车界面打开异常", ex, default(ReadOnlySpan<(string, object)>));
			OnOpenFailed(session);
		}
	}

	public void DisableGameplay()
	{
		RideFlyingCarSession currentSession = CurrentSession;
		if (currentSession != null && !currentSession.CloseRequested)
		{
			currentSession.CloseRequested = true;
			currentSession.View?.RequestClose();
		}
	}

	private void OnOpenFailed(RideFlyingCarSession session)
	{
		Log.Instance.Error((ELogModule)122, (ELogAuthor)27, "飞车界面打开失败", default(ReadOnlySpan<(string, object)>));
		session.CloseRequested = true;
		SpeedingCarView speedingCarView = session.View ?? (UiManager.Instance.GetViewByName(EUiViewName.SpeedingCarView) as SpeedingCarView);
		if (speedingCarView != null && speedingCarView.OpenParam == session)
		{
			speedingCarView.CloseAfterOpenFailed();
		}
		else
		{
			session.End();
		}
	}

	private void OnSessionEnded(RideFlyingCarSession session)
	{
		if (CurrentSession == session)
		{
			CurrentSession = null;
			EventSystem.Instance.Emit(EEventName.RideFlyingCarGameplayActiveChanged, p1: false);
		}
	}

	protected override bool OnLeaveLevel()
	{
		DisableGameplay();
		return true;
	}

	protected override bool OnClear()
	{
		DisableGameplay();
		return true;
	}

	public static RideFlyingCarController GetOrCreateInstance()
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
		_Instance = new RideFlyingCarController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RideFlyingCarController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
