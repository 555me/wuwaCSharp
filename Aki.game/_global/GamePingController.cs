using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Controller(0)]
public class GamePingController : UiControllerBase
{
	private int REFRESH_PING_INTERVAL_MS = 100;

	private int MAX_PING_MS = 999;

	private int MIN_PING_MS = 1;

	private TimerHandle? GamePingTimer;

	private static GamePingController? _Instance;

	public static GamePingController Instance => _Instance;

	protected override bool OnInit()
	{
		InitTimer();
		return true;
	}

	protected override bool OnClear()
	{
		CancelTimer();
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.PingView, CanOpenView, "GamePingController.CanOpenView");
	}

	private bool CanOpenView(EUiViewName viewName, object param)
	{
		if (!CheckCanOpenView())
		{
			return false;
		}
		return true;
	}

	private bool CheckCanOpenView()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId == 0)
		{
			return true;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.WorldDungeonSubType == 1)
			{
				return false;
			}
			value = config.Value;
			if (value.InstSubType == 57)
			{
				return false;
			}
			return true;
		}
		return true;
	}

	private void OnWorldDoneAndCloseLoading()
	{
		if (!CloudGameManager.Instance.IsCloudGame)
		{
			UiManager.Instance.OpenView(EUiViewName.PingView);
		}
	}

	private void InitTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected Obj, but got Unknown
		GamePingTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)CheckPing, (float)REFRESH_PING_INTERVAL_MS, 1f, (Stat)null, (string)null, true);
	}

	private void CancelTimer()
	{
		if (GamePingTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(GamePingTimer);
			GamePingTimer = null;
		}
	}

	private void CheckPing(float _)
	{
		int val = (int)Math.Ceiling(NetInfo.Instance.RttMs);
		val = Math.Min(val, MAX_PING_MS);
		val = Math.Max(val, MIN_PING_MS);
		GamePingModel.Instance.CurrentPing = val;
		EventSystem.Instance.Emit(EEventName.OnCheckGamePing, val);
	}

	public static GamePingController GetOrCreateInstance()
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
		_Instance = new GamePingController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GamePingController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
