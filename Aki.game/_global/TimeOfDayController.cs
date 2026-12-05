using System;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Ui;
using Google.Protobuf;
using UnrealEngine;

[TickController(0)]
public class TimeOfDayController : UiControllerBase
{
	private const int SENDTIMEGAP = 2000;

	public bool IsSyncToEngine = true;

	private double TickDelta;

	private ETodDayState TempDayState = ETodDayState.Count;

	private double SyncEnvironmentTime;

	private double LastSyncSecond;

	private double SyncTime;

	private double LastHour;

	private bool EnterGameFlag;

	private bool LoadingFlag;

	private bool UiAnimFlag;

	private bool TimeInitState;

	private const double CheckTimeGap = 360.0;

	private bool CanOpenViewState;

	private static TimeOfDayController? _Instance;

	public static TimeOfDayController Instance => _Instance;

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.EnterGameSuccess, (Action)OnEnterGame);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add<string>(EEventName.LoginSuccess, OnLoginSuccess);
		EventSystem.Instance.Add(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.EnterGameSuccess, (Action)OnEnterGame);
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.LoginSuccess, (Delegate)new Action<string>(OnLoginSuccess));
		EventSystem.Instance.Remove(EEventName.BeforeLoadMap, (Action)OnBeforeLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDoneAndCloseLoading);
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25540, (Action<IMessage, CallbackStatus>)OnSceneDateNotify);
		Net.Instance.Register((ENotifyMessageId)28973, (Action<IMessage, CallbackStatus>)SyncSceneTimeNotify);
		Net.Instance.Register((ENotifyMessageId)16370, (Action<IMessage, CallbackStatus>)OnServerTimeLock);
		Net.Instance.Register((ENotifyMessageId)19363, (Action<IMessage, CallbackStatus>)OnTimeResetNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25540);
		Net.Instance.UnRegister((ENotifyMessageId)28973);
		Net.Instance.UnRegister((ENotifyMessageId)16370);
		Net.Instance.UnRegister((ENotifyMessageId)19363);
	}

	protected override void OnTick(float delta)
	{
		if (TimeInitState && EnterGameFlag && !LoadingFlag && !UiAnimFlag && !TimeOfDayModel.Instance.TimeRunLockState)
		{
			TickDelta += delta;
			TimeFlow(TickDelta);
			TickDelta = 0.0;
		}
	}

	private void OnEnterGame()
	{
		EnterGameFlag = true;
	}

	private void OnBeforeLoadMap()
	{
		LoadingFlag = true;
	}

	private void OnWorldDoneAndCloseLoading()
	{
		LoadingFlag = false;
		SyncGlobalGameTime(TimeOfDayModel.Instance.GameTime.Second);
	}

	private void OnPauseGame(int flag)
	{
		switch (flag)
		{
		case 1:
			PauseTime();
			break;
		case 0:
			ResumeTimeScale();
			break;
		}
	}

	private void OnLoginSuccess(string account)
	{
		TimeOfDayModel.Instance.PlayerAccount = account;
	}

	private void TimeFlow(double realTimeMillionSecond)
	{
		float num = (GameModeModel.Instance.IsMulti ? 1f : TimeOfDayModel.Instance.TimeScale);
		double num2 = TodDayTime.ConvertFromRealTimeSecond(realTimeMillionSecond / 1000.0 * (double)num);
		if (!(num2 <= 0.0))
		{
			SetTimeInternal(TimeOfDayModel.Instance.GameTime.Second + num2);
		}
	}

	private bool CheckCanOpenView()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		if (Global.BaseCharacter == null)
		{
			Log.Instance.Info((ELogModule)92, (ELogAuthor)28, "时间找不到角色", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (GameModeController.Instance.IsInInstance() && !RecallQuestModel.Instance.IsInRecallInstance())
		{
			Log.Instance.Info((ELogModule)92, (ELogAuthor)28, "时间在副本", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		if (GameModeModel.Instance.IsMulti)
		{
			Log.Instance.Info((ELogModule)92, (ELogAuthor)28, "时间在联机", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		foreach (FGameplayTag banGameplayTag in TimeOfDayConfig.Instance.GetBanGameplayTags())
		{
			CharacterActorComponent? characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
			if (characterActorComponent != null)
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				if (((entity == null) ? ((bool?)null) : entity.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagExtensions.TagId(banGameplayTag))) == true)
				{
					Log.Instance.Info((ELogModule)92, (ELogAuthor)28, "时间在BanTag", default(ReadOnlySpan<(string, object)>));
					return false;
				}
			}
		}
		if (TimeOfDayModel.Instance.TimeRunLockState)
		{
			Log.Instance.Info((ELogModule)92, (ELogAuthor)27, "时间被锁定", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	private void SetTimeInternal(double second, bool needCheckSendTimeToServer = true)
	{
		double second2 = second % 86400.0;
		TimeOfDayModel.Instance.GameTime.Second = second2;
		SyncGlobalGameTime(second2);
		SyncAudioRTPCDayTime(second2);
		EventSystem.Instance.Emit(EEventName.TodTimeChange);
		if (needCheckSendTimeToServer && !TimeOfDayModel.Instance.TimeSynLockState)
		{
			CheckDayChangeOrNeedSyncTimeToServer(second);
		}
	}

	private void CheckDayChangeOrNeedSyncTimeToServer(double second)
	{
		double num = second;
		if (num > 86400.0)
		{
			num = 0.0;
		}
		ETodDayState dayState = TimeOfDayModel.Instance.GameTime.DayState;
		if (TempDayState != dayState)
		{
			TempDayState = dayState;
			EventSystem.Instance.Emit(EEventName.DayStateChange);
		}
		if ((Time.Instance.Now - SyncTime > 2000.0 && num - LastSyncSecond > 60.0) || LastSyncSecond > num)
		{
			SyncServerGameTime(num);
		}
		double num2 = Math.Floor(second / 3600.0);
		if (num2 < LastHour)
		{
			double num3 = Math.Floor((second - num2 * 3600.0) / 60.0);
			ChangeSceneTimeDateRequest(1u, (int)num2, (int)num3, (SceneDateUpdateReason)0);
		}
		RecordLastHour((int)num2);
	}

	public void SyncServerGameTime(double second)
	{
		if (GlobalData.World != null && (!GameModeModel.Instance.IsMulti || CreatureModel.Instance.IsMyWorld()))
		{
			double num = Math.Floor(second / 3600.0);
			double num2 = Math.Floor((second - num * 3600.0) / 60.0);
			ChangeSceneTimeDateRequest(0u, (int)num, (int)num2, (SceneDateUpdateReason)0);
			LastSyncSecond = second;
			SyncTime = Time.Instance.Now;
		}
	}

	public void SyncGlobalGameTime(double second, bool fromAnimNeed = false)
	{
		if (IsSyncToEngine && GlobalData.World != null && !LoginModel.Instance.HasLoginPromise())
		{
			UKuroRenderingRuntimeBPPluginBPLibrary.SetGlobalGITime((UObject)(object)GlobalData.World, (float)TodDayTime.ConvertToHour(second));
		}
	}

	private void SyncAudioRTPCDayTime(double second)
	{
		if (GlobalData.World != null)
		{
			double num = SyncEnvironmentTime - second;
			if (num > 360.0 || num < -360.0)
			{
				AudioSystem.Instance.SetRtpcValue("time", (float)TodDayTime.ConvertToHour(second), (Nullable)null);
				AudioSystem.Instance.SetRtpcValue("time_local", TimeUtil.Instance.GetHoursFloat(), (Nullable)null);
				SyncEnvironmentTime = second;
			}
		}
	}

	public void ChangeTimeScale(float timeScale)
	{
		TimeOfDayModel.Instance.SetTimeScale(timeScale);
	}

	public void PauseTime()
	{
		TimeOfDayModel.Instance.SetTimeScale(0f);
	}

	public void ResumeTimeScale(bool forceNormal = true)
	{
		TimeOfDayModel.Instance.SetTimeScale(forceNormal ? 1f : TimeOfDayModel.Instance.OldTimeScale);
	}

	public void ForcePauseTime()
	{
		PauseTime();
		TimeOfDayModel.Instance.FreezeTimeScale = true;
	}

	public void ForceResumeTime()
	{
		TimeOfDayModel.Instance.FreezeTimeScale = false;
		ResumeTimeScale();
	}

	protected override void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.TimeOfDaySecondView, CanOpenView, "TimeOfDayController.CanOpenView");
	}

	protected override void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.TimeOfDaySecondView, CanOpenView);
	}

	public bool CanOpenView(EUiViewName viewName, object param)
	{
		return CanOpenView(viewName);
	}

	public bool CanOpenView(EUiViewName viewName)
	{
		if (!WeatherModel.Instance.CanSwitchWeather())
		{
			Log.Instance.Info((ELogModule)162, (ELogAuthor)91, "天气切换中途禁止切换时间", default(ReadOnlySpan<(string, object)>));
			ConfirmBoxController.Instance.ShowConfirmBoxNew(new ConfirmBoxDataNew(EConfirmBoxConfigId.WeatherCentralCooldownTips));
			return false;
		}
		if (!CheckCanOpenView())
		{
			ScrollingTipsController.Instance.ShowTipsById("TimeOfDayCantOpenView");
			return false;
		}
		return true;
	}

	public void SyncSceneTime(double hour, double minute, long passedRealMillionSecond, bool showUi = false)
	{
		TimeOfDayModel.Instance.SetPassSceneTime(TimeOfDayModel.Instance.GameTime.Second);
		double num = hour * 60.0 * 60.0;
		double num2 = TodDayTime.ConvertFromMinute(minute);
		double num3 = num + num2;
		double num4 = 0.0;
		if (GameModeModel.Instance.IsMulti)
		{
			num4 = TodDayTime.ConvertFromRealTimeSecond((double)MathUtils.Instance.LongToBigInt(passedRealMillionSecond) / 1000.0 * (double)TimeOfDayModel.Instance.TimeScale);
		}
		TimeInitState = true;
		double setTime = num3 + num4;
		if (showUi)
		{
			UiManager.Instance.ResetToBattleView((bool success) =>
			{
				if (success)
				{
					ITimeOfDaySecondViewParam param = new TimeOfDaySecondViewParam
					{
						SetTime = setTime
					};
					UiManager.Instance.OpenView(EUiViewName.TimeOfDaySecondView, param, (bool succeed, int viewId) =>
					{
						if (!succeed)
						{
							SetTimeInternal(setTime, needCheckSendTimeToServer: false);
						}
					});
				}
				else
				{
					SetTimeInternal(setTime, needCheckSendTimeToServer: false);
				}
			});
		}
		else
		{
			SetTimeInternal(setTime, needCheckSendTimeToServer: false);
		}
		SetTimeInternal(setTime, needCheckSendTimeToServer: false);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("second", setTime);
		buffer[1] = ("showUi", showUi);
		instance.Info((ELogModule)92, (ELogAuthor)27, "服务器同步Tod时间", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void AdjustTime(double second, SceneDateUpdateReason reason, uint addDay = 0u, bool needEmitTs = true)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World != null && (!GameModeModel.Instance.IsMulti || CreatureModel.Instance.IsMyWorld()))
		{
			TimeOfDayModel.Instance.CacheTimeRecords();
			double num = Math.Floor(second / 3600.0);
			double num2 = Math.Floor((second - num * 3600.0) / 60.0);
			ChangeSceneTimeDateRequest(addDay, (int)num, (int)num2, reason, needEmitTs);
			SetTimeInternal(second, needCheckSendTimeToServer: false);
			LastSyncSecond = second;
			RecordLastHour((int)num);
			EventSystem.Instance.Emit(EEventName.AdjustTime);
		}
	}

	private void ChangeSceneTimeDateRequest(uint addDay, int hour, int minute, SceneDateUpdateReason reason, bool needEmitTs = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		if (GlobalData.World == null || (GameModeModel.Instance.IsMulti && !CreatureModel.Instance.IsMyWorld()))
		{
			return;
		}
		UpdateSceneDateRequest val = UpdateSceneDateRequest.Create();
		val.Hour = hour;
		val.Minute = minute;
		val.Reason = reason;
		val.AddDays = addDay;
		Net.Instance.Call((ERequestMessageId)25350, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			UpdateSceneDateResponse val2 = (UpdateSceneDateResponse)msg;
			if (val2 != null)
			{
				if ((int)val2.ErrorCode != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 24289);
				}
				else
				{
					TimeOfDayModel.Instance.SetCurrentDay(val2.CurrDate);
				}
			}
		}), 0);
	}

	public bool CheckInMinuteSpan(int startMinute, int endMinute)
	{
		TTodTimeSpan minuteSpan = new TTodTimeSpan(startMinute, endMinute);
		return TodDayTime.CheckInMinuteSpan(TimeOfDayModel.Instance.GameTime.Minute, minuteSpan);
	}

	public void AdjustTimeByMinute(int minute, SceneDateUpdateReason reason)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		AdjustTime(TodDayTime.ConvertFromMinute(minute), reason);
	}

	private void OnSceneDateNotify(IMessage? msg, CallbackStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SceneDateNotify val = (SceneDateNotify)msg;
		TimeOfDayModel.Instance.SetCurrentDay(val.CurrDate);
	}

	private void SyncSceneTimeNotify(IMessage? msg, CallbackStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SyncSceneTimeNotify val = (SyncSceneTimeNotify)msg;
		SceneTimeInfo timeInfo = val.TimeInfo;
		SyncSceneTime(timeInfo.Hour, timeInfo.Minute, timeInfo.OwnerTimeClockTimeSpan, val.ShowUi);
	}

	private void OnServerTimeLock(IMessage? msg, CallbackStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TimeLockInfoNotify val = (TimeLockInfoNotify)msg;
		if (val.IsLock)
		{
			TimeOfDayModel.Instance.TimeRunLockStateServer = true;
			TimeOfDayModel.Instance.TimeRunLockStateServer = true;
			Log.Instance.Info((ELogModule)92, (ELogAuthor)27, "[TimeRunLockState] 服务器通知锁定时间", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			TimeOfDayModel.Instance.TimeRunLockStateServer = false;
			TimeOfDayModel.Instance.TimeRunLockStateServer = false;
			Log.Instance.Info((ELogModule)92, (ELogAuthor)27, "[TimeRunLockState] 服务器通知解锁时间", default(ReadOnlySpan<(string, object)>));
		}
		double num = MathUtils.Instance.LongToNumber(val.Hour);
		double num2 = MathUtils.Instance.LongToNumber(val.Minute);
		if (num != -1.0 && num2 != -1.0)
		{
			double second = TodDayTime.ConvertFromHourMinute(num, num2);
			SetTimeInternal(second, needCheckSendTimeToServer: false);
		}
	}

	private void OnTimeResetNotify(IMessage? msg, CallbackStatus status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		TimeResetNotify val = (TimeResetNotify)msg;
		if (val.ResetId == 1)
		{
			Log.Instance.Info((ELogModule)92, (ELogAuthor)38, "[TimeResetNotify] 收到服务器4点跨天通知,触发跨天事件", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.CrossDay);
		}
		else if (val.ResetId == 4)
		{
			Log.Instance.Info((ELogModule)92, (ELogAuthor)38, "[TimeResetNotify] 收到服务器0点跨天通知,触发跨天事件", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Emit(EEventName.CrossDayZone);
		}
	}

	public void SetUiAnimFlag(bool value)
	{
		UiAnimFlag = value;
	}

	public void RecordLastHour(int hour)
	{
		if (LastHour != (double)hour)
		{
			LastHour = hour;
			EventSystem.Instance.Emit(EEventName.CrossHour);
		}
	}

	protected override bool OnClear()
	{
		return true;
	}

	private void TsRequestAdjustTime(double second, int reason, int addDay)
	{
		AdjustTime(second, (SceneDateUpdateReason)reason, (uint)addDay, needEmitTs: false);
	}

	private void TsRequestLockTimeRunStateClient(bool state)
	{
		TimeOfDayModel.Instance.SetTimeRunLockStateClient(state, needNotifyTs: false);
	}

	private void TsRequestLockTimeSyncLockStateClient(bool state)
	{
		TimeOfDayModel.Instance.SetTimeSyncLockStateClient(state, needNotifyTs: false);
	}

	private void TsRequestSetTimeScale(string scale)
	{
		if (float.TryParse(scale, out var result))
		{
			TimeOfDayModel.Instance.SetTimeScale(result, needNotifyTs: false);
		}
		else
		{
			Log.Instance.Error((ELogModule)92, (ELogAuthor)28, "TsRequestSetTimeScale转换失败", new ReadOnlySpan<(string, object)>(("scale", (object)scale)));
		}
	}

	private void TsResponseTimeCanOpenViewState(bool state)
	{
		CanOpenViewState = state;
	}

	private void TsResponseSyncServerGameTime(double currentDay)
	{
		TimeOfDayModel.Instance.SetCurrentDay(currentDay);
	}

	private void TsOnTimeEnterGame()
	{
		OnEnterGame();
	}

	private void TsOnTimeBeforeLoadMap()
	{
		OnBeforeLoadMap();
	}

	private void TsOnTimeWorldDone()
	{
		OnWorldDoneAndCloseLoading();
	}

	private void TsSyncSceneTime(int hour, int minute, int passedRealMillionSecond)
	{
		SyncSceneTime(hour, minute, passedRealMillionSecond);
	}

	private void TsSyncUseClientLockState(bool state)
	{
		TimeOfDayModel.Instance.SetUseClientLockState(state);
	}

	public static TimeOfDayController GetOrCreateInstance()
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
		_Instance = new TimeOfDayController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TimeOfDayController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
