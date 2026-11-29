using System;
using System.Collections.Generic;
using CSharpScript.Core.Common;
using UnrealEngine;

public class LoadModeManager : Singleton
{
	private class LoadModeData
	{
		public int Priority;

		public int SharedStayTimeLimit;

		public required Func<ILoadModeHandler> HandlerCtor;

		public ILoadModeHandler? HandlerInstance;
	}

	private const int RESET_TIME = 180000;

	private const int RESET_TIME_PIE = 900000;

	private readonly Dictionary<ELoadMode, LoadModeData> LoadModeToDataRecord = new Dictionary<ELoadMode, LoadModeData>
	{
		{
			ELoadMode.None,
			new LoadModeData
			{
				Priority = -1,
				SharedStayTimeLimit = -1,
				HandlerCtor = () => new LoadModeHandlerNone()
			}
		},
		{
			ELoadMode.InGame,
			new LoadModeData
			{
				Priority = 0,
				SharedStayTimeLimit = -1,
				HandlerCtor = () => new LoadModeHandlerInGame()
			}
		},
		{
			ELoadMode.InGameLoading,
			new LoadModeData
			{
				Priority = 5,
				SharedStayTimeLimit = 180000,
				HandlerCtor = () => new LoadModeHandlerInGameLoading()
			}
		},
		{
			ELoadMode.Loading,
			new LoadModeData
			{
				Priority = 10,
				SharedStayTimeLimit = 180000,
				HandlerCtor = () => new LoadModeHandlerLoading()
			}
		},
		{
			ELoadMode.ForceInGame,
			new LoadModeData
			{
				Priority = 99,
				SharedStayTimeLimit = -1,
				HandlerCtor = () => new LoadModeHandlerInGame()
			}
		}
	};

	private ELoadMode LoadMode;

	private readonly Dictionary<ELoadModeReason, ELoadMode> ReasonToLoadMode = new Dictionary<ELoadModeReason, ELoadMode>();

	private TimerHandle? LoadModeResetTimerHandle;

	private static LoadModeManager? _instance;

	public static LoadModeManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new LoadModeManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public event Action<ELoadMode>? LoadModeApplied;

	private ILoadModeHandler GetHandlerByLoadMode(ELoadMode mode)
	{
		LoadModeData loadModeData = LoadModeToDataRecord[mode];
		if (loadModeData.HandlerInstance != null)
		{
			return loadModeData.HandlerInstance;
		}
		loadModeData.HandlerInstance = loadModeData.HandlerCtor();
		return loadModeData.HandlerInstance;
	}

	private void CheckAndUpdateLoadMode()
	{
		UpdateLoadMode(GetTargetLoadMode());
	}

	private ELoadMode GetTargetLoadMode()
	{
		ELoadMode eLoadMode = ELoadMode.InGame;
		foreach (ELoadMode value in ReasonToLoadMode.Values)
		{
			if (LoadModeToDataRecord[value].Priority > LoadModeToDataRecord[eLoadMode].Priority)
			{
				eLoadMode = value;
			}
		}
		return eLoadMode;
	}

	private void UpdateLoadMode(ELoadMode newLoadMode)
	{
		if (newLoadMode != LoadMode)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("OldLoadMode", LoadMode);
			buffer[1] = ("NewLoadMode", newLoadMode);
			instance.Info((ELogModule)84, (ELogAuthor)40, "[LoadModeManager] UpdateLoadMode", buffer);
			GetHandlerByLoadMode(LoadMode).ExitMode((UObject)(object)Info.Instance.GameInstance);
			LoadMode = newLoadMode;
			GetHandlerByLoadMode(newLoadMode).EnterMode((UObject)(object)Info.Instance.GameInstance);
			AfterUpdateLoadMode();
			LoadModeApplied?.Invoke(newLoadMode);
		}
	}

	private void AfterUpdateLoadMode()
	{
		DisableLoadModeResetTimer();
		int sharedStayTimeLimit = LoadModeToDataRecord[LoadMode].SharedStayTimeLimit;
		if (sharedStayTimeLimit > 0)
		{
			EnableLoadModeResetTimer(sharedStayTimeLimit);
		}
	}

	private void EnableLoadModeResetTimer(int timeLimit)
	{
		DisableLoadModeResetTimer();
		LoadModeResetTimerHandle = TimerSystem.GameplayTimeInstance.Delay((float _) =>
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)40, "[LoadModeManager] 长时间处于限时LoadMode中，触发超时重置保底", ("LoadMode", (object)LoadMode));
			DisableLoadModeResetTimer();
			ClearReasonAndResetLoadMode("LoadModeManager内部超时重置保底");
		}, timeLimit, null, "LoadModeResetTimer", needCheckMaxInterval: false);
	}

	private void DisableLoadModeResetTimer()
	{
		if (LoadModeResetTimerHandle != null && TimerSystem.GameplayTimeInstance.Has(LoadModeResetTimerHandle))
		{
			TimerSystem.GameplayTimeInstance.Remove(LoadModeResetTimerHandle);
		}
		LoadModeResetTimerHandle = null;
	}

	public ELoadMode GetLoadMode()
	{
		return LoadMode;
	}

	public void SetLoadModeByReason(ELoadMode mode, ELoadModeReason reason)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("LoadMode", mode);
		buffer[1] = ("Reason", reason);
		instance.Info((ELogModule)84, (ELogAuthor)40, "[LoadModeManager] SetLoadModeByReason", buffer);
		ELoadMode eLoadMode = mode;
		if (mode == ELoadMode.None)
		{
			Log.Instance.Error((ELogModule)84, (ELogAuthor)40, "[LoadModeManager] SetLoadModeByReason时发现传入了不允许外部设置的LoadMode，自动转为InGame", ("Reason", (object)reason));
			eLoadMode = ELoadMode.InGame;
		}
		if (eLoadMode == ELoadMode.InGame)
		{
			if (LoadMode != ELoadMode.None && !IsReasonTargetNotDefault(reason))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("TargetLoadMode", eLoadMode);
				buffer2[1] = ("CurrentLoadMode", ReasonToLoadMode.GetValueOrDefault(reason, ELoadMode.None));
				buffer2[2] = ("Reason", reason);
				instance2.Error((ELogModule)84, (ELogAuthor)40, "[LoadModeManager] SetLoadModeByReason时发现不成对", buffer2);
			}
			ReasonToLoadMode.Remove(reason);
		}
		else
		{
			ReasonToLoadMode[reason] = eLoadMode;
		}
		CheckAndUpdateLoadMode();
	}

	public void ResetLoadModeByReason(ELoadModeReason reason)
	{
		SetLoadModeByReason(ELoadMode.InGame, reason);
	}

	public bool IsReasonTargetNotDefault(ELoadModeReason reason)
	{
		return ReasonToLoadMode.GetValueOrDefault(reason, ELoadMode.InGame) != ELoadMode.InGame;
	}

	public void ClearReasonAndResetLoadMode(string debugReason)
	{
		if (ReasonToLoadMode.Count > 0 || GetLoadMode() != ELoadMode.InGame)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("DebugReason", debugReason);
			buffer[1] = ("CurrentLoadMode", GetLoadMode());
			buffer[2] = ("CurrentReasonMap", ReasonToLoadMode);
			instance.Warn((ELogModule)84, (ELogAuthor)40, "[LoadModeManager] 调用了特殊接口清除所有设置LoadMode的原因并重置LoadMode", buffer);
		}
		ReasonToLoadMode.Clear();
		CheckAndUpdateLoadMode();
	}

	public bool IsLoadModeInGameOrForceInGame()
	{
		ELoadMode loadMode = LoadMode;
		if (loadMode == ELoadMode.InGame || loadMode == ELoadMode.ForceInGame)
		{
			return true;
		}
		return false;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		LoadModeManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static LoadModeManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
