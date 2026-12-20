using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.AberrantWeather;
using Aki.Protocol;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using Google.Protobuf;

[Controller(0)]
[TickController(0)]
public class AberrantWeatherController : ControllerBase
{
	private readonly AberrantWeatherAssistant Assistant = new AberrantWeatherAssistant();

	private bool IsWorldReady;

	private bool IsSeasonMap;

	private double LastFlowTimeMs;

	private int? LastNotifiedSeasonId;

	private static AberrantWeatherController? _Instance;

	private AberrantWeatherModel Model => AberrantWeatherModel.Instance;

	public static AberrantWeatherController Instance => _Instance;

	protected override bool OnInit()
	{
		Net.Instance.Register((ENotifyMessageId)26545, (Action<IMessage, CallbackStatus>)OnSeasonInfoNotify);
		Net.Instance.Register((ENotifyMessageId)22108, (Action<IMessage, CallbackStatus>)OnSeasonChangeNotify);
		Net.Instance.Register((ENotifyMessageId)28763, (Action<IMessage, CallbackStatus>)OnSeasonConditionUnlockNotify);
		Net.Instance.Register((ENotifyMessageId)26541, (Action<IMessage, CallbackStatus>)OnSeasonBtnLockStateNotify);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeArea);
		LastFlowTimeMs = Time.Instance.FlowTime;
		return true;
	}

	protected override bool OnClear()
	{
		Net.Instance.UnRegister((ENotifyMessageId)26545);
		Net.Instance.UnRegister((ENotifyMessageId)22108);
		Net.Instance.UnRegister((ENotifyMessageId)28763);
		Net.Instance.UnRegister((ENotifyMessageId)26541);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
		EventSystem.Instance.Remove<int?, int>(EEventName.ChangeArea, OnChangeArea);
		IsWorldReady = false;
		Model.ClearSeasonSnapshot();
		LeaveSeasonArea();
		Assistant.Clear();
		IsSeasonMap = false;
		return true;
	}

	protected override void OnTick(float delta)
	{
		double flowTime = Time.Instance.FlowTime;
		double seconds = Math.Max(0.0, (flowTime - LastFlowTimeMs) * 0.001);
		LastFlowTimeMs = flowTime;
		if (!IsWorldReady || !Model.IsInSeasonRegion || Assistant.Phase == ESeasonPresentationPhase.Loading)
		{
			return;
		}
		Model.AdvanceCycle(seconds);
		bool flag = Assistant.Tick(seconds);
		if (flag)
		{
			Model.CompleteTransition();
			if (Model.ConsumeManualSwitch())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("SeasonControl_ChangeSuccess_Tips");
			}
			ProcessLatestSeasonTarget();
		}
		int? expiredTarget = Model.GetExpiredTarget();
		bool flag2 = false;
		if (expiredTarget.HasValue)
		{
			flag2 = SendRequest(expiredTarget.Value, (SeasonChangeReason)0);
		}
		if (flag | flag2)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		}
	}

	public bool RequestSwitchSeason(int seasonId)
	{
		if (Model.GetSwitchBlockReason(seasonId) != ESeasonSwitchBlockReason.None)
		{
			return false;
		}
		if (!SendRequest(seasonId, (SeasonChangeReason)1))
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		return true;
	}

	public bool SetPlayerSeasonLocked(bool locked)
	{
		int? currentSeasonId = Model.CurrentSeasonId;
		if (!Model.SetPlayerLocked(locked))
		{
			return false;
		}
		LastFlowTimeMs = Time.Instance.FlowTime;
		ReportLockLog(currentSeasonId.GetValueOrDefault(), locked);
		EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		return true;
	}

	private void ReportLockLog(int seasonId, bool locked)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		LogReportController instance = LogReportController.Instance;
		AberrantWeatherLockLogData aberrantWeatherLockLogData = new AberrantWeatherLockLogData
		{
			i_season_id = seasonId,
			i_type = (locked ? 1 : 2)
		};
		int i_area_id;
		Area valueOrDefault;
		if (!areaInfo.HasValue)
		{
			i_area_id = 0;
		}
		else
		{
			valueOrDefault = areaInfo.GetValueOrDefault();
			i_area_id = valueOrDefault.AreaId;
		}
		aberrantWeatherLockLogData.i_area_id = i_area_id;
		int i_father_area_id;
		if (!areaInfo.HasValue)
		{
			i_father_area_id = 0;
		}
		else
		{
			valueOrDefault = areaInfo.GetValueOrDefault();
			i_father_area_id = valueOrDefault.Father;
		}
		aberrantWeatherLockLogData.i_father_area_id = i_father_area_id;
		aberrantWeatherLockLogData.i_change = (Model.IsInSeasonRegion ? 1 : 0);
		instance.LogReport(aberrantWeatherLockLogData);
	}

	public void ReportSwitchEntranceLog(EAberrantWeatherSwitchEntrance entrance)
	{
		LogReportController.Instance.LogReport(new AberrantWeatherSwitchEntranceLogData
		{
			i_entrance_id = (int)entrance
		});
	}

	private void OnWorldDone()
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		IsWorldReady = true;
		IsSeasonMap = NoLinq.Any<int>((IEnumerable<int>)AberrantWeatherConfig.Instance.GetSeasonAreaIds(), (Func<int, bool>)((int id) =>
		{
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			Nullable areaInfo2 = AreaConfig.Instance.GetAreaInfo(id);
			int? num;
			if (!areaInfo2.HasValue)
			{
				num = null;
			}
			else
			{
				Area valueOrDefault2 = areaInfo2.GetValueOrDefault();
				num = valueOrDefault2.MapConfigId;
			}
			return num == GameModeModel.Instance.MapId;
		}));
		if (IsSeasonMap)
		{
			PrepareSeasonResources();
			int worldOwner = CreatureModel.Instance.GetWorldOwner();
			SceneInformation joinSceneInfo = GameModeModel.Instance.JoinSceneInfo;
			if (joinSceneInfo != null && !Model.GetWorldSeasonId(worldOwner).HasValue)
			{
				Model.ApplySeasonChange(joinSceneInfo.SeasonId, worldOwner);
			}
			SyncOutsidePresentation();
		}
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		int newArea;
		if (!areaInfo.HasValue)
		{
			newArea = 0;
		}
		else
		{
			Area valueOrDefault = areaInfo.GetValueOrDefault();
			newArea = valueOrDefault.AreaId;
		}
		OnChangeArea(null, newArea);
	}

	private void SyncOutsidePresentation()
	{
		if (IsWorldReady && IsSeasonMap && !Model.IsInSeasonRegion)
		{
			int? worldSeasonId = Model.GetWorldSeasonId(CreatureModel.Instance.GetWorldOwner());
			if (worldSeasonId.HasValue && Assistant.HasSeasonMpcValue(worldSeasonId.Value) && !Assistant.IsSeasonApplied(worldSeasonId.Value))
			{
				Assistant.ApplySeason(worldSeasonId.Value);
			}
		}
	}

	private void OnChangeArea(int? oldArea, int newArea)
	{
		if (!IsWorldReady)
		{
			return;
		}
		bool flag = AberrantWeatherConfig.Instance.IsSeasonSupportedInArea(newArea);
		if (flag != Model.IsInSeasonRegion)
		{
			if (flag)
			{
				EnterSeasonArea();
			}
			else
			{
				LeaveSeasonArea();
			}
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		}
	}

	private void EnterSeasonArea()
	{
		Model.EnterSeasonArea(IsLocalSeasonAuthority(), CreatureModel.Instance.GetWorldOwner());
		NotifySeasonChanged();
		LastFlowTimeMs = Time.Instance.FlowTime;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("authority", Model.IsAuthority);
		buffer[1] = ("currentSeasonId", Model.CurrentSeasonId);
		buffer[2] = ("gameplayLocked", Model.IsGameplayLocked);
		buffer[3] = ("hasUnlockInfo", Model.HasUnlockInfo);
		buffer[4] = ("unlockedSeasonIds", string.Join(",", Model.GetUnlockedSeasonIds()));
		instance.Info((ELogModule)360, (ELogAuthor)101, "异象季节进入生效区域", (ReadOnlySpan<(string, object)>)buffer);
		ProcessLatestSeasonTarget();
		TryRequestInitialSeason();
	}

	private void LeaveSeasonArea()
	{
		if (Model.IsInSeasonRegion)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("currentSeasonId", Model.CurrentSeasonId);
			buffer[1] = ("activeSeasonId", Model.ActiveSeasonId);
			buffer[2] = ("phase", Assistant.Phase);
			buffer[3] = ("requestPending", Model.IsSwitchRequestPending);
			instance.Info((ELogModule)360, (ELogAuthor)101, "异象季节退出生效区域，清理运行态", (ReadOnlySpan<(string, object)>)buffer);
		}
		Model.ClearSeasonRegionState();
		NotifySeasonChanged();
		Assistant.StopTransition();
		LastFlowTimeMs = Time.Instance.FlowTime;
	}

	private void OnClearWorld()
	{
		IsWorldReady = false;
		Model.ClearSeasonSnapshot();
		LeaveSeasonArea();
		Assistant.Clear();
		IsSeasonMap = false;
		EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
	}

	private void OnChangeModeFinish()
	{
		if (IsWorldReady && Model.SetAuthority(IsLocalSeasonAuthority()))
		{
			LastFlowTimeMs = Time.Instance.FlowTime;
			TryRequestInitialSeason();
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		}
	}

	public static bool IsLocalSeasonAuthority()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return true;
		}
		return CreatureModel.Instance.IsMyWorld();
	}

	private bool TryRequestInitialSeason()
	{
		if (!IsWorldReady)
		{
			return false;
		}
		int? num = Model.SelectInitialSeasonTarget();
		if (!num.HasValue)
		{
			return false;
		}
		return SendRequest(num.Value, (SeasonChangeReason)0);
	}

	private bool SendRequest(int target, SeasonChangeReason reason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		long? serial = Model.BeginRequest(target, reason);
		if (!serial.HasValue)
		{
			return false;
		}
		SeasonChangeRequest val = SeasonChangeRequest.Create();
		val.SeasonId = target;
		val.SeasonChangeReason = reason;
		Net.Instance.Call((ERequestMessageId)20567, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			SeasonChangeResponse val2 = (SeasonChangeResponse)(object)((msg is SeasonChangeResponse) ? msg : null);
			if ((val2 == null || (int)val2.ErrCode != 0) && Model.FailRequest(serial.Value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("serial", serial.Value);
				buffer[1] = ("targetSeasonId", target);
				buffer[2] = ("reason", reason);
				buffer[3] = ("errorCode", (val2 != null) ? new Nullable(val2.ErrCode) : ((Nullable)null));
				instance.Error((ELogModule)360, (ELogAuthor)101, "异象季节请求失败，未切换季节", (ReadOnlySpan<(string, object)>)buffer);
				if (val2 != null)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrCode, 24997);
				}
				EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
			}
		}), 0);
		return true;
	}

	private void ApplySeasonInfo(IEnumerable<int> ids, bool btnIsLock)
	{
		bool flag = Model.SetInitialGameplayLocked(btnIsLock);
		if (flag)
		{
			LastFlowTimeMs = Time.Instance.FlowTime;
		}
		bool flag2 = Model.UpdateUnlockInfo(ids);
		bool flag3 = TryRequestInitialSeason();
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherBtnLockStateChanged, btnIsLock);
		}
		if (flag | flag2 | flag3)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		}
	}

	private void ApplyUnlockedSeasons(IEnumerable<int> ids)
	{
		int[] array = Model.AddUnlockedSeasons(ids);
		_ = array.LongLength;
		bool flag = TryRequestInitialSeason();
		if (array.Length != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherUnlocked, (IReadOnlyList<int>)array);
		}
		if ((array.Length != 0) | flag)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		}
	}

	private void ApplyGameplayLock(bool locked)
	{
		bool flag = Model.SetGameplayLocked(locked);
		if (flag)
		{
			LastFlowTimeMs = Time.Instance.FlowTime;
		}
		bool flag2 = TryRequestInitialSeason();
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherBtnLockStateChanged, locked);
		}
		if (flag | flag2)
		{
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
		}
	}

	private void OnSeasonInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		SeasonInfoNotify val = (SeasonInfoNotify)(object)((msg is SeasonInfoNotify) ? msg : null);
		if (val != null)
		{
			ApplySeasonInfo((IEnumerable<int>)val.UnlockSeasonIds, val.BtnIsLock);
		}
	}

	private void OnSeasonConditionUnlockNotify(IMessage? msg, CallbackStatus? _)
	{
		SeasonConditionUnlockNotify val = (SeasonConditionUnlockNotify)(object)((msg is SeasonConditionUnlockNotify) ? msg : null);
		if (val != null)
		{
			ApplyUnlockedSeasons((IEnumerable<int>)val.SeasonIds);
		}
	}

	private void OnSeasonBtnLockStateNotify(IMessage? msg, CallbackStatus? _)
	{
		SeasonBtnLockStateNotify val = (SeasonBtnLockStateNotify)(object)((msg is SeasonBtnLockStateNotify) ? msg : null);
		if (val != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("isBtnLock", val.IsBtnLock);
			buffer[1] = ("inRegion", Model.IsInSeasonRegion);
			buffer[2] = ("worldReady", IsWorldReady);
			instance.Info((ELogModule)360, (ELogAuthor)101, "异象季节收到玩法锁通知", (ReadOnlySpan<(string, object)>)buffer);
			ApplyGameplayLock(val.IsBtnLock);
		}
	}

	private void OnSeasonChangeNotify(IMessage? msg, CallbackStatus? _)
	{
		SeasonChangeNotify val = (SeasonChangeNotify)(object)((msg is SeasonChangeNotify) ? msg : null);
		if (val == null)
		{
			return;
		}
		int? currentSeasonId = Model.CurrentSeasonId;
		if (!Model.ApplySeasonChange(val.SeasonId, CreatureModel.Instance.GetWorldOwner()) || !Model.IsInSeasonRegion)
		{
			SyncOutsidePresentation();
			return;
		}
		NotifySeasonChanged();
		if (!Model.IsTransitionPlaying && currentSeasonId != val.SeasonId && Model.ActiveSeasonId == val.SeasonId)
		{
			Model.StartSeason(val.SeasonId);
			LastFlowTimeMs = Time.Instance.FlowTime;
		}
		ProcessLatestSeasonTarget();
		EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
	}

	private void NotifySeasonChanged()
	{
		int? num = (Model.IsInSeasonRegion ? Model.CurrentSeasonId : ((int?)null));
		if (LastNotifiedSeasonId != num)
		{
			int? lastNotifiedSeasonId = LastNotifiedSeasonId;
			LastNotifiedSeasonId = num;
			EventSystem.Instance.Emit(EEventName.OnAberrantWeatherSeasonChanged, lastNotifiedSeasonId, num);
		}
	}

	private void PrepareSeasonResources()
	{
		bool startingPreparation = true;
		Assistant.PrepareResources(() =>
		{
			if (IsWorldReady)
			{
				OnResourcesPrepared();
				if (!startingPreparation)
				{
					EventSystem.Instance.Emit(EEventName.OnAberrantWeatherInfoUpdated);
				}
			}
		});
		startingPreparation = false;
	}

	private void OnResourcesPrepared()
	{
		ProcessLatestSeasonTarget();
		SyncOutsidePresentation();
		LastFlowTimeMs = Time.Instance.FlowTime;
	}

	private void ProcessLatestSeasonTarget()
	{
		if (!Model.IsInSeasonRegion)
		{
			return;
		}
		int? currentSeasonId = Model.CurrentSeasonId;
		if (!currentSeasonId.HasValue || Model.IsTransitionPlaying || Assistant.Phase != ESeasonPresentationPhase.Idle)
		{
			return;
		}
		int value = currentSeasonId.Value;
		int? activeSeasonId = Model.ActiveSeasonId;
		if (activeSeasonId != value)
		{
			bool flag = false;
			if (activeSeasonId.HasValue)
			{
				flag = Assistant.TryStartTransition(activeSeasonId.Value, value);
			}
			if (!flag)
			{
				Assistant.ApplySeason(value);
			}
			Model.StartSeason(value, flag);
			LastFlowTimeMs = Time.Instance.FlowTime;
		}
	}

	public static AberrantWeatherController GetOrCreateInstance()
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
		_Instance = new AberrantWeatherController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AberrantWeatherController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
