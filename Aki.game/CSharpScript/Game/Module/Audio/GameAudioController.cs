using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Module.WorldMap;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.Module.Audio;

[TickController(0)]
public class GameAudioController : ControllerBase
{
	public class MorphConfigRecord
	{
		public string ExitEvent;

		public List<int> IgnoredType;

		public List<string> IgnoredEvent;

		public SwitchNameRecord SwitchName;
	}

	public class SwitchNameRecord
	{
		public string Key;

		public string Value;
	}

	public class FightMusicPriorityItem
	{
		public int TagId;

		public string Music;

		public BaseTagComponent? TagComp;
	}

	public const int CHECK_TIME_OUT_COOLDOWN_RECORD = 20000;

	public const int LEAVE_BATTLE_DELAY_MS = 1000;

	private const int SPECIAL_JINXI_OPEN_BOX_COUNTRY_ID = 1;

	private const int JINZHOU_AREA_LEVEL = 2;

	private const int MAX_CHECK_AREA_FATHER_DEPTH = 10;

	private Nullable MapConfig;

	private Vector? PlayerLocation;

	private float LastLocationZ;

	private ELoadingPerform? LoadingType;

	private readonly EnvironmentCache EnvironmentCache = new EnvironmentCache();

	private readonly Dictionary<string, string> EnvironmentStates = new Dictionary<string, string>();

	private readonly RoleAudioVolumeInfo RoleAudioVolumeInfo = new RoleAudioVolumeInfo();

	private readonly PlayerAudioEnvironment PlayerEnvironment = new PlayerAudioEnvironment();

	private Entity? PlayerWaterEntity;

	private bool? PlayerInWater;

	private bool WaterAudioTeleporting;

	private bool WaterAudioStopped;

	private readonly StateRef WeatherType = new StateRef("weather_type", "none");

	private readonly StateRef CountryType = new StateRef("country", "none");

	private readonly StateRef JinXiAreaState = new StateRef("patch_jinxi_openbox_state", "none");

	private const string SCENE_MUSIC_MUTE_GROUP = "mute_scene_music";

	private const string SCENE_MUSIC_MUTE_STATE = "mute";

	private const string SCENE_MUSIC_NONE_STATE = "none";

	private readonly HashSet<string> SceneMusicMuteReasons = new HashSet<string>();

	private readonly Dictionary<string, float> SceneMusicMuteDelayReasons = new Dictionary<string, float>();

	private readonly List<string> SceneMusicMuteDelayKeys = new List<string>();

	private bool SceneMusicMuted;

	private bool SceneMusicMuteDirty;

	private float DeltaTime;

	private readonly Dictionary<int, HashSet<int>> SummonsRolePriorityRecords = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, AActor> SummonsRolePriorityActors = new Dictionary<int, AActor>();

	private readonly HashSet<int> PostAkEventHandleList = new HashSet<int>();

	private readonly Dictionary<int, (long, int)> PostAkEventFadeOutTimeList = new Dictionary<int, (long, int)>();

	private readonly Dictionary<int, MorphConfigRecord> MorphConfigMap = new Dictionary<int, MorphConfigRecord>();

	private readonly HashSet<int> AggroSet = new HashSet<int>();

	private string DefaultFightMusic = "";

	private string FightMusicEvent = "";

	private Nullable CurMonsterMatchType;

	private List<FightMusicPriorityItem>? FightMusicPriorityList;

	private bool PlayBattleMusic;

	private bool IsPlayerHurtEnemy;

	private string CurPlayerState = "none";

	private TimerHandle? ExitBattleHandle;

	private bool IsIgnoredByKeepBgAudio;

	private readonly Dictionary<int, bool> CurrentRunningLevelPlay = new Dictionary<int, bool>();

	private static GameAudioController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	private string MonsterFightMusicEvent
	{
		get
		{
			return FightMusicEvent;
		}
		set
		{
			if (!(value == FightMusicEvent))
			{
				FightMusicEvent = value;
			}
		}
	}

	public bool IsPlayingBattleMusic => PlayBattleMusic;

	public static GameAudioController Instance => _Instance;

	private void OnPlayerAudioRoleChanged(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		PlayerEnvironment.Bind(newEntity);
		BindPlayerWaterEntity((Entity?)(object)newEntity.Entity);
	}

	public void SetUpdatePlayerAudioDynamicTrace(bool force = false)
	{
		PlayerEnvironment.SetUpdateAudioDynamicTrace(force);
	}

	public void UpdatePlayerAudioLocation(CharacterAudioComponent audioComponent, CharacterActorComponent? actorComponent)
	{
		PlayerEnvironment.UpdatePlayerLocation(audioComponent, actorComponent);
	}

	public void UpdatePlayerLocation(Vector location)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		PlayerLocation = location;
		FVectorDouble location2 = PlayerLocation.ToUeVector(false);
		UpdateEnvironment(in location2);
		UpdateEnvironment_MusicCompatible(in location2);
		UpdateEnvironmentStates(in location2);
		if (Math.Abs((double)LastLocationZ - location2.Z) > 10.0)
		{
			LastLocationZ = (float)location2.Z;
			AudioSystem.Instance.SetRtpcValue("player_z", (float)location2.Z, (Nullable)null);
		}
	}

	protected override bool OnInit()
	{
		AreaModel instance = AreaModel.Instance;
		if (instance != null && instance.AreaInfo.HasValue)
		{
			OnChangeArea(null, null);
		}
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnPlayerAudioRoleChanged);
		EventSystem.Instance.Add<int>(EEventName.PauseGame, OnPauseGame);
		EventSystem.Instance.Add(EEventName.AfterLoadMap, (Action)OnAfterLoadMap);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
		EventSystem.Instance.Add(EEventName.WeatherChange, (Action)OnWeatherChange);
		EventSystem.Instance.Add<int?, int>(EEventName.ChangeArea, OnChangeAreaEvent);
		EventSystem.Instance.Add<int, int>(EEventName.OnInstanceChange, OnInstanceChange);
		EventSystem.Instance.Add<Entity, EMorphType, EMorphType>(EEventName.OnCharacterMorphTypeChanged, OnCharacterMorphTypeChanged);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnAggroAdd, OnAggroListAdd);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnAggroRemoved, OnAggroListRemove);
		EventSystem.Instance.Add<PlotResultInfo>(EEventName.PlotNetworkEnd, OnPlotNetworkEnd);
		EventSystem.Instance.Add<int>(EEventName.CharOnRoleDead, OnCharDead);
		EventSystem.Instance.Add<int, int>(EEventName.OnLevelPlayStateNotify, OnLevelPlayStateNotify);
		EventSystem.Instance.Add<int>(EEventName.OnEnterLevelPlayNotify, OnEnterLevelPlayNotify);
		EventSystem.Instance.Add<int>(EEventName.OnLeaveLevelPlayNotify, OnLeaveLevelPlayNotify);
		EventSystem.Instance.Add<bool>(EEventName.TeleportStart, OnTeleportStart);
		Net.Instance.Register((ENotifyMessageId)29124, (Action<IMessage, CallbackStatus>)OnUpdateAudioStateNotify);
		RoleAudioVolumeInfo.Init();
		ClearWaterAudio();
		WaterAudioStopped = false;
		BindPlayerWaterEntity((Entity?)(object)SceneTeamModel.Instance.GetCurrentEntity?.Entity);
		InitMorphAudioConfig();
		return true;
	}

	protected override void OnTick(float delta)
	{
		TickSceneMusicMute(delta);
		if (!TickSystem.Instance.IsPaused)
		{
			PlayerEnvironment.Tick();
			DeltaTime += delta;
			if (DeltaTime > 20000f)
			{
				DeltaTime = 0f;
				GameAudioModel.Instance?.CheckTimeOutCooldownRecords();
			}
			RoleAudioVolumeInfo.Update();
		}
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnPlayerAudioRoleChanged));
		PlayerEnvironment.Clear();
		ClearWaterAudio();
		EventSystem.Instance.Remove(EEventName.PauseGame, (Delegate)new Action<int>(OnPauseGame));
		EventSystem.Instance.Remove(EEventName.AfterLoadMap, (Action)OnAfterLoadMap);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.ClearWorld, (Action)OnClearWorld);
		EventSystem.Instance.Remove(EEventName.TeleportComplete, (Delegate)new Action<TeleportContext>(OnTeleportComplete));
		EventSystem.Instance.Remove(EEventName.WeatherChange, (Action)OnWeatherChange);
		EventSystem.Instance.Remove(EEventName.ChangeArea, (Delegate)new Action<int?, int>(OnChangeAreaEvent));
		EventSystem.Instance.Remove(EEventName.OnInstanceChange, (Delegate)new Action<int, int>(OnInstanceChange));
		EventSystem.Instance.Remove(EEventName.OnAggroAdd, (Delegate)new Action<IReadOnlyList<int>>(OnAggroListAdd));
		EventSystem.Instance.Remove(EEventName.OnAggroRemoved, (Delegate)new Action<IReadOnlyList<int>>(OnAggroListRemove));
		EventSystem.Instance.Remove(EEventName.PlotNetworkEnd, (Delegate)new Action<PlotResultInfo>(OnPlotNetworkEnd));
		EventSystem.Instance.Remove(EEventName.CharOnRoleDead, (Delegate)new Action<int>(OnCharDead));
		EventSystem.Instance.Remove(EEventName.OnLevelPlayStateNotify, (Delegate)new Action<int, int>(OnLevelPlayStateNotify));
		EventSystem.Instance.Remove(EEventName.OnEnterLevelPlayNotify, (Delegate)new Action<int>(OnEnterLevelPlayNotify));
		EventSystem.Instance.Remove(EEventName.OnLeaveLevelPlayNotify, (Delegate)new Action<int>(OnLeaveLevelPlayNotify));
		EventSystem.Instance.Remove(EEventName.TeleportStart, (Delegate)new Action<bool>(OnTeleportStart));
		Net.Instance.UnRegister((ENotifyMessageId)29124);
		RoleAudioVolumeInfo.Clear();
		ClearSceneMusicMute();
		return true;
	}

	public void AddSceneMusicMuteReason(string reason)
	{
		bool flag = SceneMusicMuteDelayReasons.Remove(reason);
		if (SceneMusicMuteReasons.Add(reason))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("cancelDelay", flag);
			buffer[2] = ("count", SceneMusicMuteReasons.Count);
			instance.Info((ELogModule)34, (ELogAuthor)7, "[Game.SceneMusicMute] 添加屏蔽来源", (ReadOnlySpan<(string, object)>)buffer);
			SetSceneMusicMuted(muted: true);
		}
	}

	public void RemoveSceneMusicMuteReason(string reason, float delayMs = 0f)
	{
		if (SceneMusicMuteReasons.Remove(reason))
		{
			if (delayMs > 0f)
			{
				SceneMusicMuteDelayReasons[reason] = delayMs;
			}
			else
			{
				SceneMusicMuteDirty = true;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("delayMs", delayMs);
			buffer[2] = ("count", SceneMusicMuteReasons.Count);
			buffer[3] = ("delayCount", SceneMusicMuteDelayReasons.Count);
			instance.Info((ELogModule)34, (ELogAuthor)7, "[Game.SceneMusicMute] 移除屏蔽来源", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void TickSceneMusicMute(float delta)
	{
		if (SceneMusicMuteDelayReasons.Count > 0)
		{
			SceneMusicMuteDelayKeys.Clear();
			SceneMusicMuteDelayKeys.AddRange(SceneMusicMuteDelayReasons.Keys);
			foreach (string sceneMusicMuteDelayKey in SceneMusicMuteDelayKeys)
			{
				float num = SceneMusicMuteDelayReasons[sceneMusicMuteDelayKey] - delta;
				if (num > 0f)
				{
					SceneMusicMuteDelayReasons[sceneMusicMuteDelayKey] = num;
					continue;
				}
				SceneMusicMuteDelayReasons.Remove(sceneMusicMuteDelayKey);
				SceneMusicMuteDirty = true;
				Log.Instance.Info((ELogModule)34, (ELogAuthor)7, "[Game.SceneMusicMute] 屏蔽来源延迟释放结束", new ReadOnlySpan<(string, object)>(("reason", (object)sceneMusicMuteDelayKey)));
			}
		}
		if (SceneMusicMuteDirty)
		{
			SceneMusicMuteDirty = false;
			if (SceneMusicMuteReasons.Count == 0 && SceneMusicMuteDelayReasons.Count == 0)
			{
				SetSceneMusicMuted(muted: false);
			}
		}
	}

	private void SetSceneMusicMuted(bool muted)
	{
		if (SceneMusicMuted != muted)
		{
			SceneMusicMuted = muted;
			AudioSystem.Instance.SetState("mute_scene_music", muted ? "mute" : "none", true);
			Log.Instance.Info((ELogModule)34, (ELogAuthor)7, "[Game.SceneMusicMute] SetState", new ReadOnlySpan<(string, object)>(("muted", (object)muted)));
		}
	}

	private void ClearSceneMusicMute()
	{
		SceneMusicMuteReasons.Clear();
		SceneMusicMuteDelayReasons.Clear();
		SceneMusicMuteDirty = false;
		SetSceneMusicMuted(muted: false);
	}

	private void OnAfterLoadMap()
	{
		UKuroAudioEnvironmentSubsystem audioEnvironmentSubsystem = UKuroAudioStatics.GetAudioEnvironmentSubsystem(Info.Instance.World);
		if (audioEnvironmentSubsystem == null || !((UnrealObject)audioEnvironmentSubsystem).IsValid())
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)57, "[Game.Controller] AudioEnvironmentSubsystem 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		audioEnvironmentSubsystem.EnvironmentUpdatedDelegate.Add((Action)(() =>
		{
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			if (PlayerLocation != null)
			{
				FVectorDouble location = PlayerLocation.ToUeVector(false);
				UpdateEnvironment(in location);
				UpdateEnvironment_MusicCompatible(in location);
				UpdateEnvironmentStates(in location);
			}
		}));
	}

	private void OnWorldDone()
	{
		WaterAudioStopped = false;
		BindPlayerWaterEntity((Entity?)(object)SceneTeamModel.Instance.GetCurrentEntity?.Entity);
		UpdateWeatherType();
		AudioSystem.Instance.PostEvent("on_world_done");
	}

	private void OnWorldDoneAndCloseLoading()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		AkiMapSource mapConfig = GameModeModel.Instance.MapConfig;
		int mapId = mapConfig.MapId;
		MapConfig = AudioConfig.Instance.GetMapConfig(mapId);
		ref Nullable mapConfig2 = ref MapConfig;
		object value;
		MapAudio val;
		if (!mapConfig2.HasValue)
		{
			value = null;
		}
		else
		{
			val = mapConfig2.GetValueOrDefault();
			value = val.EnterEvent;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			AudioSystem instance = AudioSystem.Instance;
			val = MapConfig.Value;
			instance.PostEvent(val.EnterEvent);
			Log instance2 = Log.Instance;
			val = MapConfig.Value;
			(string, object) reference = ("Event", val.EnterEvent);
			instance2.Info((ELogModule)34, (ELogAuthor)57, "[Game.World] PostEvent", new ReadOnlySpan<(string, object)>(in reference));
		}
		ref Nullable mapConfig3 = ref MapConfig;
		object value2;
		if (!mapConfig3.HasValue)
		{
			value2 = null;
		}
		else
		{
			val = mapConfig3.GetValueOrDefault();
			value2 = val.Event;
		}
		if (!string.IsNullOrEmpty((string?)value2))
		{
			AudioSystem instance3 = AudioSystem.Instance;
			val = MapConfig.Value;
			instance3.PostEvent(val.Event);
			Log instance4 = Log.Instance;
			val = MapConfig.Value;
			(string, object) reference2 = ("Event", val.Event);
			instance4.Info((ELogModule)34, (ELogAuthor)57, "[Game.World] PostEvent", new ReadOnlySpan<(string, object)>(in reference2));
		}
	}

	private void OnClearWorld()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		ClearWaterAudio();
		ref Nullable mapConfig = ref MapConfig;
		object value;
		MapAudio val;
		if (!mapConfig.HasValue)
		{
			value = null;
		}
		else
		{
			val = mapConfig.GetValueOrDefault();
			value = val.Event;
		}
		if (!string.IsNullOrEmpty((string?)value))
		{
			AudioSystem instance = AudioSystem.Instance;
			val = MapConfig.Value;
			instance.ExecuteAction(val.Event, (EAudioActionType)0, (Nullable)null);
			Log instance2 = Log.Instance;
			val = MapConfig.Value;
			(string, object) reference = ("Event", val.Event);
			instance2.Info((ELogModule)34, (ELogAuthor)57, "[Game.World] StopEvent", new ReadOnlySpan<(string, object)>(in reference));
		}
		ref Nullable mapConfig2 = ref MapConfig;
		object value2;
		if (!mapConfig2.HasValue)
		{
			value2 = null;
		}
		else
		{
			val = mapConfig2.GetValueOrDefault();
			value2 = val.ExitEvent;
		}
		if (!string.IsNullOrEmpty((string?)value2))
		{
			AudioSystem instance3 = AudioSystem.Instance;
			val = MapConfig.Value;
			instance3.PostEvent(val.ExitEvent);
			Log instance4 = Log.Instance;
			val = MapConfig.Value;
			(string, object) reference2 = ("Event", val.ExitEvent);
			instance4.Info((ELogModule)34, (ELogAuthor)57, "[Game.World] PostEvent", new ReadOnlySpan<(string, object)>(in reference2));
		}
		MapConfig = null;
		PlayerLocation = null;
		AudioSystem.Instance.PostEvent("on_world_cleanup");
	}

	private void OnTeleportComplete(TeleportContext? context)
	{
		WaterAudioTeleporting = false;
		RefreshPlayerUnderwaterState();
		UpdateWeatherType();
	}

	private void OnUpdateAudioStateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		AudioStateUpdateNotify val = (AudioStateUpdateNotify)msg;
		UpdateAudioState((IReadOnlyList<AudioStatePb>)val.AudioStates);
	}

	private void OnPauseGame(int flag)
	{
		switch (flag)
		{
		case 1:
			AudioSystem.Instance.PostEvent("global_pause_game_pause");
			break;
		case 0:
			AudioSystem.Instance.PostEvent("global_pause_game_resume");
			break;
		}
	}

	private void OnWeatherChange()
	{
		UpdateWeatherType();
	}

	private void OnChangeAreaEvent(int? preAreaId, int curAreaId)
	{
		OnChangeArea(preAreaId, curAreaId);
	}

	private void OnChangeArea(int? preAreaId, int? curAreaId)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		AreaModel instance = AreaModel.Instance;
		if (instance != null && instance.AreaInfo.HasValue && InfluenceConfig.Instance != null)
		{
			Area value = AreaModel.Instance.AreaInfo.Value;
			string text = "none";
			if (value.StateId != 0)
			{
				Nullable stateConfig = InfluenceConfig.Instance.GetStateConfig(value.StateId);
				object value2;
				State val;
				if (!stateConfig.HasValue)
				{
					value2 = null;
				}
				else
				{
					val = stateConfig.GetValueOrDefault();
					value2 = val.WwiseStateName;
				}
				string text2;
				if (!string.IsNullOrEmpty((string?)value2))
				{
					val = stateConfig.Value;
					text2 = val.WwiseStateName;
				}
				else
				{
					text2 = text;
				}
				text = text2;
			}
			if (text == "none")
			{
				Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(value.CountryId);
				object value3;
				Country val2;
				if (!countryConfig.HasValue)
				{
					value3 = null;
				}
				else
				{
					val2 = countryConfig.GetValueOrDefault();
					value3 = val2.WwiseStateName;
				}
				string text3;
				if (!string.IsNullOrEmpty((string?)value3))
				{
					val2 = countryConfig.Value;
					text3 = val2.WwiseStateName;
				}
				else
				{
					text3 = text;
				}
				text = text3;
			}
			CountryType.State = text;
		}
		AreaModel instance2 = AreaModel.Instance;
		if (instance2 != null && instance2.AreaInfo.HasValue)
		{
			if (CheckIsInJinZhou())
			{
				_ = JinXiAreaState.State != "jinzhou";
				JinXiAreaState.State = "jinzhou";
			}
			else
			{
				_ = JinXiAreaState.State != "none";
				JinXiAreaState.State = "none";
			}
		}
	}

	private bool CheckIsInJinZhou()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		Area value = AreaModel.Instance.AreaInfo.Value;
		if (value.Level == 2)
		{
			return value.StateId == 1;
		}
		AreaConfig instance = AreaConfig.Instance;
		if (instance == null)
		{
			return false;
		}
		int father = value.Father;
		for (int i = 0; i < 10; i++)
		{
			if (father == 0 || father == 1)
			{
				return false;
			}
			Nullable areaInfo = instance.GetAreaInfo(father);
			if (!areaInfo.HasValue)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("CurAreaId", value.AreaId);
				buffer[1] = ("ParentId", father);
				instance2.Error((ELogModule)34, (ELogAuthor)43, "[Game.World] CheckIsInJinZhou 找不到父级区域配置", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			Area value2 = areaInfo.Value;
			if (value2.Level == 2)
			{
				value2 = areaInfo.Value;
				return value2.StateId == 1;
			}
			value2 = areaInfo.Value;
			father = value2.Father;
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("AreaId", value.AreaId);
		buffer2[1] = ("MaxDepth", 10);
		instance3.Error((ELogModule)34, (ELogAuthor)43, "[Game.World] CheckIsInJinZhou 沿Father链查找一级区域超过最大层级，请检查区域配置", (ReadOnlySpan<(string, object)>)buffer2);
		return false;
	}

	protected void OnTeleportStart(bool b)
	{
		WaterAudioTeleporting = true;
		SetPlayerInWater(inWater: false);
		UpdateLevelPlayState(state: false);
	}

	private void UpdateWeatherType()
	{
		switch (WeatherModel.Instance.GetCurrentWeatherType())
		{
		case WeatherDefines.EWeatherType.Sunny:
			WeatherType.State = "sunny";
			break;
		case WeatherDefines.EWeatherType.Cloudy:
			WeatherType.State = "cloudy";
			break;
		case WeatherDefines.EWeatherType.Rainy:
			WeatherType.State = "rainy";
			break;
		case WeatherDefines.EWeatherType.ThunderRain:
			WeatherType.State = "thunder_rain";
			break;
		case WeatherDefines.EWeatherType.Snowy:
			WeatherType.State = "snowy";
			break;
		default:
			WeatherType.State = "none";
			break;
		}
	}

	private void UpdateEnvironment(in FVectorDouble location)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		UKuroAudioEnvironmentSubsystem audioEnvironmentSubsystem = UKuroAudioStatics.GetAudioEnvironmentSubsystem(Info.Instance.World);
		if (audioEnvironmentSubsystem == null || !((UnrealObject)audioEnvironmentSubsystem).IsValid())
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)57, "[Game.Controller] AudioEnvironmentSubsystem 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FVector val = location.ToVector();
		FKuroAudioEnvironmentInfo environmentInfo = audioEnvironmentSubsystem.GetEnvironmentInfo(ref val);
		if (!(environmentInfo.StateEvent != EnvironmentCache.StateEvent))
		{
			return;
		}
		EnvironmentCache.StateEvent = environmentInfo.StateEvent;
		object obj;
		if (string.IsNullOrEmpty(environmentInfo.StateEvent))
		{
			ref Nullable mapConfig = ref MapConfig;
			if (!mapConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MapAudio valueOrDefault = mapConfig.GetValueOrDefault();
				obj = valueOrDefault.ResetEvent;
			}
		}
		else
		{
			obj = environmentInfo.StateEvent;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			AudioSystem.Instance.PostEvent(text);
			Log.Instance.Info((ELogModule)34, (ELogAuthor)57, "[Game.Environment] PostEvent", new ReadOnlySpan<(string, object)>(("Event", (object)text)));
		}
		else
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Game.Environment] 当前地图未配置重置音频事件", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void UpdateEnvironment_MusicCompatible(in FVectorDouble location)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		UKuroAudioEnvironmentSubsystem audioEnvironmentSubsystem = UKuroAudioStatics.GetAudioEnvironmentSubsystem(Info.Instance.World);
		if (audioEnvironmentSubsystem == null || !((UnrealObject)audioEnvironmentSubsystem).IsValid())
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)57, "[Game.Controller] AudioEnvironmentSubsystem 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FVector val = location.ToVector();
		FKuroAudioEnvironmentInfo environmentInfo_MusicCompatible = audioEnvironmentSubsystem.GetEnvironmentInfo_MusicCompatible(ref val);
		if (!(environmentInfo_MusicCompatible.StateEvent != EnvironmentCache.StateEvent_MusicCompatible))
		{
			return;
		}
		EnvironmentCache.StateEvent_MusicCompatible = environmentInfo_MusicCompatible.StateEvent;
		object obj;
		if (string.IsNullOrEmpty(environmentInfo_MusicCompatible.StateEvent))
		{
			ref Nullable mapConfig = ref MapConfig;
			if (!mapConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				MapAudio valueOrDefault = mapConfig.GetValueOrDefault();
				obj = valueOrDefault.MusicResetEvent;
			}
		}
		else
		{
			obj = environmentInfo_MusicCompatible.StateEvent;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			AudioSystem.Instance.PostEvent(text);
			Log.Instance.Info((ELogModule)34, (ELogAuthor)57, "[Game.Environment] PostEvent", new ReadOnlySpan<(string, object)>(("Event", (object)text)));
		}
		else
		{
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)57, "[Game.Environment] 当前地图未配置重置音频事件", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void UpdateEnvironmentStates(in FVectorDouble location)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		UKuroAudioEnvironmentSubsystem audioEnvironmentSubsystem = UKuroAudioStatics.GetAudioEnvironmentSubsystem(Info.Instance.World);
		if (audioEnvironmentSubsystem == null || !((UnrealObject)audioEnvironmentSubsystem).IsValid())
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)57, "[Game.Controller] AudioEnvironmentSubsystem 无效", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FVector val = location.ToVector();
		TMap<string, string> environmentStates = audioEnvironmentSubsystem.GetEnvironmentStates(ref val);
		string text = default;
		foreach (KeyValuePair<string, string> item in new List<KeyValuePair<string, string>>(EnvironmentStates))
		{
			string key = item.Key;
			string value = item.Value;
			environmentStates.TryGetValue(key, ref text);
			if (!string.IsNullOrEmpty(text))
			{
				environmentStates.Remove(key);
				if (!(text == value))
				{
					EnvironmentStates[key] = text;
					UKuroAudioStatics.SetState(key, text);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("Group", key);
					buffer[1] = ("State", text);
					instance.Info((ELogModule)34, (ELogAuthor)57, "[Game.Environment] SetState", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
			else
			{
				EnvironmentStates.Remove(key);
				UKuroAudioStatics.SetState(key, "none");
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("Group", key);
				buffer2[1] = ("State", "none");
				instance2.Info((ELogModule)34, (ELogAuthor)57, "[Game.Environment] SetState", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		Enumerator<string, string> enumerator2 = environmentStates.GetEnumerator();
		try
		{
			while (enumerator2.MoveNext())
			{
				var (text4, text5) = enumerator2.Current;
				if (!string.IsNullOrEmpty(text5))
				{
					EnvironmentStates[text4] = text5;
					UKuroAudioStatics.SetState(text4, text5);
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("Group", text4);
					buffer3[1] = ("State", text5);
					instance3.Info((ELogModule)34, (ELogAuthor)57, "[Game.Environment] SetState", (ReadOnlySpan<(string, object)>)buffer3);
				}
			}
		}
		finally
		{
			((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
		}
	}

	public void UpdateAudioState(IReadOnlyList<AudioStatePb> states)
	{
		foreach (AudioStatePb state in states)
		{
			if (!string.IsNullOrEmpty(state.State))
			{
				UKuroAudioStatics.SetState(state.Group, state.State);
			}
			else
			{
				UKuroAudioStatics.SetState(state.Group, "none");
			}
		}
	}

	public void UpdateAudioStatebyClient(IAudioState state)
	{
		if (!string.IsNullOrEmpty(state.Group))
		{
			UKuroAudioStatics.SetState(state.Group, state.State);
		}
	}

	public void UpdateLoadingType(ELoadingPerform? type)
	{
		if (LoadingType == type)
		{
			return;
		}
		_ = LoadingType;
		LoadingType = type;
		if (type.HasValue)
		{
			switch (type)
			{
			case ELoadingPerform.Loading:
				AudioSystem.Instance.SetState("loading", "default", true);
				break;
			case ELoadingPerform.FadeLoading:
				AudioSystem.Instance.SetState("loading", "fade", true);
				break;
			case ELoadingPerform.Seamless:
				AudioSystem.Instance.SetState("loading", "seamless", true);
				break;
			case ELoadingPerform.VideoCenter:
			case ELoadingPerform.CG:
				AudioSystem.Instance.SetState("loading", "none", true);
				break;
			default:
				AudioSystem.Instance.SetState("loading", "others", true);
				break;
			}
		}
		else
		{
			AudioSystem.Instance.SetState("loading", "none", true);
		}
	}

	public void UpdateLoadingTypeFromTransitionOption(TransitionOptionPb? optionType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		ELoadingPerform eLoadingPerform = ELoadingPerform.Loading;
		if (optionType != null)
		{
			_ = optionType.TransitionType;
			TransitionType transitionType = optionType.TransitionType;
			eLoadingPerform = (transitionType - 2) switch
			{
				0 => ELoadingPerform.CG, 
				1 => ELoadingPerform.VideoCenter, 
				3 => ELoadingPerform.Seamless, 
				_ => ELoadingPerform.Loading, 
			};
		}
		else
		{
			eLoadingPerform = ELoadingPerform.Loading;
		}
		UpdateLoadingType(eLoadingPerform);
	}

	public UAkComponent? GetAkComponent(AActor owner, Nullable socket = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (owner is TsBaseCharacter { CharacterActorComponent: var characterActorComponent })
		{
			object obj;
			if (characterActorComponent == null)
			{
				obj = null;
			}
			else
			{
				Entity entity = ((EntityComponent)characterActorComponent).Entity;
				obj = ((entity != null) ? entity.GetComponent<CharacterAudioComponent>() : null);
			}
			CharacterAudioComponent characterAudioComponent = (CharacterAudioComponent)obj;
			if (characterAudioComponent != null && ((EntityComponent)characterAudioComponent).Valid)
			{
				return characterAudioComponent.GetAkComponent(socket);
			}
		}
		if (owner is TsUiSceneRoleActor)
		{
			UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), socket, (Action<AActor, UAkComponent>)((AActor ownerActor, UAkComponent _) =>
			{
				AudioSystem.Instance.SetSwitch("actor_ui_switch", "sys_ui", ownerActor);
			}));
			if (akComponent != null)
			{
				return akComponent;
			}
		}
		if (owner != null)
		{
			UAkComponent akComponent2 = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(owner), socket, (Action<AActor, UAkComponent>)((AActor ownerActor, UAkComponent _) =>
			{
				SetRolePriority(ERoleAudioPriorityType.PlayerControl, ownerActor);
			}));
			if (akComponent2 != null)
			{
				return akComponent2;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Owner", owner);
		buffer[1] = ("Socket", socket);
		ref(string, object) reference = ref buffer[2];
		UClassStackOnlyPtr val = ((UnrealUObject)owner).GetClass();
		reference = ("Class", val.GetName());
		instance.Error((ELogModule)34, (ELogAuthor)43, "[Game.Audio] GetAkComponent 失败", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public void SetRolePriority(ERoleAudioPriorityType type, AActor actor)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		float num = 0f;
		string text = "p1";
		switch (type)
		{
		case ERoleAudioPriorityType.PlayerControl:
			num = 1f;
			text = "p1";
			break;
		case ERoleAudioPriorityType.PlayerBackstage:
			num = 0.5f;
			text = "p3";
			break;
		case ERoleAudioPriorityType.OtherControl:
			num = 0f;
			text = "p3";
			break;
		}
		AudioSystem.Instance.SetSwitch("char_p1orp3", text, actor);
		AudioSystem.Instance.SetRtpcValue("role_priority", num, (Nullable)new SetRtpcValueArgs
		{
			Actor = actor
		});
	}

	public void AddRolePrioritySummon(int summoner, int id, AActor actor)
	{
		if (!SummonsRolePriorityRecords.ContainsKey(summoner))
		{
			SummonsRolePriorityRecords[summoner] = new HashSet<int>();
		}
		if (!SummonsRolePriorityRecords[summoner].Contains(id))
		{
			SummonsRolePriorityRecords[summoner].Add(id);
		}
		SummonsRolePriorityActors[id] = actor;
	}

	public void RemoveRolePrioritySummon(int summoner, int id)
	{
		if (SummonsRolePriorityRecords.ContainsKey(summoner))
		{
			SummonsRolePriorityRecords[summoner].Remove(id);
			SummonsRolePriorityActors.Remove(id);
			if (SummonsRolePriorityRecords[summoner].Count == 0)
			{
				SummonsRolePriorityRecords.Remove(summoner);
			}
		}
	}

	public void RoleChangeController(int id, bool possessed)
	{
		if (!SummonsRolePriorityRecords.ContainsKey(id))
		{
			return;
		}
		foreach (int item in SummonsRolePriorityRecords[id])
		{
			if (SummonsRolePriorityActors.TryGetValue(item, out AActor value) && value != null && ((UnrealObject)value).IsValid())
			{
				SetRolePriority((!possessed) ? ERoleAudioPriorityType.PlayerBackstage : ERoleAudioPriorityType.PlayerControl, value);
			}
		}
	}

	public void AddPostAkEventHandle(int handle)
	{
		PostAkEventHandleList.Add(handle);
	}

	public void RemovePostAkEventHandle(int handle)
	{
		if (PostAkEventHandleList.Contains(handle))
		{
			PostAkEventHandleList.Remove(handle);
		}
	}

	public void AddPostAkEventFadeOutTime(int handle, long flowIncId, int time)
	{
		PostAkEventFadeOutTimeList[handle] = (flowIncId, time);
	}

	public void RemovePostAkEventFadeOutTime(int handle)
	{
		PostAkEventFadeOutTimeList.Remove(handle);
	}

	private void OnPlotNetworkEnd(PlotResultInfo plotInfo)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		CheckIgnoreByPlotKeep();
		foreach (int item in new List<int>(PostAkEventFadeOutTimeList.Keys))
		{
			var (num, value) = PostAkEventFadeOutTimeList[item];
			if (num == plotInfo.FlowIncId)
			{
				PostAkEventFadeOutTimeList.Remove(item);
				AudioSystem.Instance.ExecuteAction(item, (EAudioActionType)0, (Nullable)new ExecuteActionArgs
				{
					TransitionDuration = value
				});
			}
		}
	}

	private void OnInstanceChange(int oldInstanceId, int newInstanceId)
	{
		if (oldInstanceId == newInstanceId && PostAkEventHandleList.Count == 0)
		{
			return;
		}
		if (WorldMapConfig.Instance.IsDungeonInWorld(newInstanceId) && !WorldMapConfig.Instance.IsDungeonInWorld(oldInstanceId))
		{
			foreach (int postAkEventHandle in PostAkEventHandleList)
			{
				AudioSystem.Instance.ExecuteAction(postAkEventHandle, (EAudioActionType)0, (Nullable)null);
			}
		}
		PostAkEventHandleList.Clear();
	}

	private void InitMorphAudioConfig()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RoleMorphAudioRules> configList = ConfigRoleMorphAudioRulesAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[MorphAudio] RoleMorphAudioRules表格配置异常", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (RoleMorphAudioRules item in configList)
		{
			RoleMorphAudioRules current = item;
			string[] array = current.EnterMorphSwitch.Split('\\');
			if (array.Length == 2)
			{
				MorphConfigMap[current.MorphId] = new MorphConfigRecord
				{
					ExitEvent = current.ExitMorphEvent,
					IgnoredType = new List<int>(),
					IgnoredEvent = new List<string>(),
					SwitchName = new SwitchNameRecord
					{
						Key = array[0],
						Value = array[1]
					}
				};
				for (int i = 0; i < current.IgnoredTypeListLength; i++)
				{
					MorphConfigMap[current.MorphId].IgnoredType.Add(current.IgnoredTypeList(i));
				}
				for (int j = 0; j < current.IgnoredEventListLength; j++)
				{
					MorphConfigMap[current.MorphId].IgnoredEvent.Add(current.IgnoredEventList(j));
				}
			}
		}
	}

	public bool HasMorphAudioConfig(int id)
	{
		return MorphConfigMap.ContainsKey(id);
	}

	public bool CheckMorphAudioPlay(int id, object eventParam)
	{
		if (!MorphConfigMap.ContainsKey(id))
		{
			return true;
		}
		bool flag = false;
		if (eventParam is string item)
		{
			flag = flag || MorphConfigMap[id].IgnoredEvent.Contains(item);
		}
		else if (eventParam is int item2)
		{
			flag = flag || MorphConfigMap[id].IgnoredType.Contains(item2);
		}
		if (flag)
		{
			return false;
		}
		return true;
	}

	private void OnCharacterMorphTypeChanged(Entity entity, EMorphType morphType, EMorphType oldMorphType)
	{
		CharacterMorphComponent component = entity.GetComponent<CharacterMorphComponent>();
		AActor val = entity.GetComponent<BaseActorComponent>()?.Owner;
		UAkComponent val2 = entity.GetComponent<BaseAudioComponent>()?.GetAkComponent();
		if (val == null || component == null || val2 == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[MorphAudio] Actor或MorphComp无效", new ReadOnlySpan<(string, object)>(("EntityId", (object)((ObjectBase)entity).Id)));
			return;
		}
		int? num = component.GetMorphData(morphType)?.ModelId;
		int? num2 = component.GetMorphData(oldMorphType)?.ModelId;
		if (num2.HasValue && num2.Value != 0 && MorphConfigMap.ContainsKey(num2.Value))
		{
			MorphConfigRecord morphConfigRecord = MorphConfigMap[num2.Value];
			AudioSystem.Instance.PostEvent(morphConfigRecord.ExitEvent, val2, (Nullable)null);
		}
		if (num.HasValue && num.Value != 0 && MorphConfigMap.ContainsKey(num.Value))
		{
			MorphConfigRecord morphConfigRecord2 = MorphConfigMap[num.Value];
			AudioSystem.Instance.SetSwitch(morphConfigRecord2.SwitchName.Key, morphConfigRecord2.SwitchName.Value, val);
		}
	}

	public int PostEvent(AActor owner, string eventName, Nullable socket = null)
	{
		return RoleAudioVolumeInfo.PostEvent(owner, eventName, socket);
	}

	public void RemoveEvent(AActor owner, int handle)
	{
		RoleAudioVolumeInfo.RemoveEvent(owner, handle);
	}

	private void OnAggroListAdd(IReadOnlyList<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			OnAggroAdd(entityId);
		}
	}

	private void OnAggroListRemove(IReadOnlyList<int> entityIds)
	{
		foreach (int entityId in entityIds)
		{
			OnAggroRemoved(entityId);
		}
	}

	private void OnCharDead(int entityId)
	{
		if (AggroSet.Contains(entityId))
		{
			OnAggroRemoved(entityId);
		}
	}

	private void OnAggroAdd(int entityId)
	{
		Entity val = EntitySystem.Instance.Get(entityId);
		AttributeComponent? obj = ((val == null) ? null : val.GetComponent<CreatureDataComponent>()?.GetAttributeComponent());
		if (obj == null || obj.IgnoreFightMusic != true)
		{
			AggroSet.Add(entityId);
			UpdateEntityLevelAndMusic();
			TryUpdateBattleState();
			UpdateLevelPlayState(state: true);
		}
	}

	private void OnAggroRemoved(int entityId)
	{
		if (AggroSet.Contains(entityId))
		{
			AggroSet.Remove(entityId);
			if (AggroSet.Count == 0)
			{
				ClearTempleteData();
				TryUpdateBattleState();
			}
		}
	}

	private void UpdateEntityLevelAndMusic()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		string text = "";
		Nullable curMonsterMatchType = CurMonsterMatchType;
		string monsterFightMusicEvent = MonsterFightMusicEvent;
		CurMonsterMatchType = null;
		foreach (int item in AggroSet)
		{
			Entity val = EntitySystem.Instance.Get(item);
			CharacterActorComponent characterActorComponent = ((val != null) ? val.GetComponent<CharacterActorComponent>() : null);
			if (characterActorComponent != null && ((EntityComponent)characterActorComponent).Valid)
			{
				RefreshEnemyMaxLevel(characterActorComponent);
				string text2 = CheckFightMusicConfig(characterActorComponent);
				if (text2 != "")
				{
					text = text2;
				}
			}
		}
		DefaultFightMusic = text;
		MonsterFightMusicEvent = text;
		if (curMonsterMatchType != CurMonsterMatchType || monsterFightMusicEvent != MonsterFightMusicEvent)
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 更新怪物最高等级", new ReadOnlySpan<(string, object)>(("MonsterType", (object)CurMonsterMatchType)));
			if (!CheckIgnoreByPlotKeep())
			{
				SetEnemyWwiseState();
			}
		}
	}

	private void RefreshEnemyMaxLevel(CharacterActorComponent actorComp)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent creatureDataComponent = actorComp?.CreatureData;
		if (actorComp != null && (creatureDataComponent == null || (int)creatureDataComponent.GetLivingStatus().GetValueOrDefault() != 1))
		{
			Nullable val;
			if (creatureDataComponent == null)
			{
				val = null;
			}
			else
			{
				BaseInfoComponent? baseInfo = creatureDataComponent.GetBaseInfo();
				val = ((baseInfo != null) ? baseInfo.Category.MonsterMatchType : ((Nullable)null));
			}
			Nullable val2 = val;
			if (!val2.HasValue)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("怪物类型", val2);
				buffer[1] = ("实体ID", ((ObjectBase)((EntityComponent)actorComp).Entity).Id);
				instance.Warn((ELogModule)34, (ELogAuthor)43, "[BGM] 无效的怪物类型", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (!CurMonsterMatchType.HasValue || MonsterMatchTypeLevelData.Levels[val2.Value] > MonsterMatchTypeLevelData.Levels[CurMonsterMatchType.Value])
			{
				CurMonsterMatchType = val2;
			}
		}
	}

	private string CheckFightMusicConfig(CharacterActorComponent actorComp)
	{
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		AttributeComponent attributeComponent = actorComp.CreatureData.GetAttributeComponent();
		BaseTagComponent component = ((EntityComponent)actorComp).Entity.GetComponent<BaseTagComponent>();
		if (!string.IsNullOrEmpty(attributeComponent.FightMusic))
		{
			DefaultFightMusic = attributeComponent.FightMusic;
			MonsterFightMusicEvent = attributeComponent.FightMusic;
			return attributeComponent.FightMusic;
		}
		string result = "";
		if (attributeComponent.FightMusics != null && attributeComponent.FightMusics.Element.Count > 0)
		{
			if (FightMusicPriorityList == null)
			{
				FightMusicPriorityList = new List<FightMusicPriorityItem>();
			}
			else
			{
				ClearFightMusicPriorityList();
				FightMusicPriorityList.Clear();
			}
			foreach (IFightMusicSwitchByTag item in attributeComponent.FightMusics.Element)
			{
				if (!string.IsNullOrEmpty(item.ActivateTag))
				{
					Nullable gameplayTagByName = GameplayTagUtils.GetGameplayTagByName(item.ActivateTag);
					if (gameplayTagByName.HasValue)
					{
						FightMusicPriorityList.Add(new FightMusicPriorityItem
						{
							TagId = GameplayTagExtensions.TagId(gameplayTagByName.Value),
							Music = item.FightMusic,
							TagComp = component
						});
						component?.AddTagAddOrRemoveListener(GameplayTagExtensions.TagId(gameplayTagByName.Value), UpdateFightMusic);
						if (component != null && component.HasTag(GameplayTagExtensions.TagId(gameplayTagByName.Value)))
						{
							result = item.FightMusic;
						}
					}
				}
				else
				{
					result = item.FightMusic;
				}
			}
		}
		return result;
	}

	private void UpdateFightMusic(int tagId, bool tagExist)
	{
		if (FightMusicPriorityList == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tagId", tagId);
			buffer[1] = ("exist", tagExist);
			instance.Warn((ELogModule)34, (ELogAuthor)43, "[BGM] Tag变化更新怪物BGM,没有数据,设置默认BGM", (ReadOnlySpan<(string, object)>)buffer);
			UpdateFightMusicEvent(DefaultFightMusic);
			return;
		}
		foreach (FightMusicPriorityItem fightMusicPriority in FightMusicPriorityList)
		{
			BaseTagComponent? tagComp = fightMusicPriority.TagComp;
			if (tagComp != null && tagComp.HasTag(fightMusicPriority.TagId))
			{
				UpdateFightMusicEvent(fightMusicPriority.Music);
				return;
			}
		}
		UpdateFightMusicEvent(DefaultFightMusic);
	}

	private void UpdateFightMusicEvent(string name)
	{
		if (MonsterFightMusicEvent != name)
		{
			MonsterFightMusicEvent = name;
			SetEnemyWwiseState();
		}
	}

	public string GetMonsterTypeState()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (!PlayBattleMusic || !CurMonsterMatchType.HasValue)
		{
			return "none";
		}
		if (MonsterFightMusicEvent.Length > 0)
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 使用怪物标签音乐", new ReadOnlySpan<(string, object)>(("Tag", (object)MonsterFightMusicEvent)));
			return MonsterFightMusicEvent;
		}
		return MonsterMatchTypeStateData.States[CurMonsterMatchType.Value];
	}

	private void ClearFightMusicPriorityList()
	{
		if (FightMusicPriorityList == null)
		{
			return;
		}
		foreach (FightMusicPriorityItem fightMusicPriority in FightMusicPriorityList)
		{
			if (fightMusicPriority.TagComp != null)
			{
				fightMusicPriority.TagComp.RemoveTagAddOrRemoveListener(fightMusicPriority.TagId, UpdateFightMusic);
			}
		}
	}

	private void ClearTempleteData()
	{
		CurMonsterMatchType = null;
		MonsterFightMusicEvent = "";
		DefaultFightMusic = "";
		ClearFightMusicPriorityList();
		FightMusicPriorityList = null;
	}

	public void TrySetPlayerHurtEnemy()
	{
		if (!IsPlayerHurtEnemy)
		{
			IsPlayerHurtEnemy = true;
			if (!CheckIgnoreByPlotKeep())
			{
				SetPlayerWwiseState(inBattle: true, hurtEnemy: true);
			}
		}
	}

	public void SetPlayerWwiseState(bool inBattle, bool hurtEnemy = false)
	{
		if (inBattle)
		{
			if (hurtEnemy && CurPlayerState != "battle_strong")
			{
				CurPlayerState = "battle_strong";
				AudioSystem.Instance.SetState("battle_music_state", "battle_strong", true);
				Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 切换玩家战斗音乐状态: 进入战斗造成伤害", default(ReadOnlySpan<(string, object)>));
			}
			else if (CurPlayerState != "battle_in")
			{
				CurPlayerState = "battle_in";
				AudioSystem.Instance.SetState("battle_music_state", "battle_in", true);
				Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 切换玩家战斗音乐状态: 进入战斗未造成伤害", default(ReadOnlySpan<(string, object)>));
			}
		}
		else
		{
			CurPlayerState = "none";
			AudioSystem.Instance.SetState("battle_music_state", "none", true);
			Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 切换玩家战斗音乐状态: 非战斗状态", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void SetBattleWwiseState(bool inBattle)
	{
		if (inBattle)
		{
			AudioSystem.Instance.SetState("music_group", "battle", true);
			Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 切换战斗音乐状态:战斗", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			AudioSystem.Instance.SetState("music_group", "field", true);
			Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 切换战斗音乐状态:非战斗", default(ReadOnlySpan<(string, object)>));
		}
	}

	private void SetEnemyWwiseState()
	{
		string monsterTypeState = GetMonsterTypeState();
		AudioSystem.Instance.SetState("monster_type", monsterTypeState, false);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("Group", "monster_type");
		buffer[1] = ("State", monsterTypeState);
		instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 切换怪物类型状态:", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void OnEnterBattleState()
	{
		if (!PlayBattleMusic)
		{
			PlayBattleMusic = true;
			SetPlayerWwiseState(inBattle: true);
			SetEnemyWwiseState();
			SetBattleWwiseState(inBattle: true);
		}
	}

	public void OnExitBattleState()
	{
		if (!PlayBattleMusic)
		{
			return;
		}
		if (AggroSet.Count != 0)
		{
			Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 脱战延迟时已有新仇恨，忽略脱战", default(ReadOnlySpan<(string, object)>));
			return;
		}
		TimerHandle? exitBattleHandle = ExitBattleHandle;
		if (exitBattleHandle != null && exitBattleHandle.Valid())
		{
			TimerSystem.Instance.Remove(ExitBattleHandle);
			ExitBattleHandle = null;
		}
		if (!CheckCurrentLevelPlay())
		{
			PlayBattleMusic = false;
			IsPlayerHurtEnemy = false;
			SetBattleWwiseState(inBattle: false);
			SetPlayerWwiseState(inBattle: false);
			SetEnemyWwiseState();
		}
	}

	public void TryUpdateBattleState()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		bool flag = AggroSet.Count != 0;
		if (flag)
		{
			TimerHandle? exitBattleHandle = ExitBattleHandle;
			if (exitBattleHandle != null && exitBattleHandle.Valid())
			{
				TimerSystem.Instance.Remove(ExitBattleHandle);
				ExitBattleHandle = null;
				Log.Instance.Info((ELogModule)34, (ELogAuthor)43, "[BGM] 离开战斗但脱战时间过短，已忽略本次脱战", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (PlayBattleMusic == flag)
		{
			return;
		}
		if (flag)
		{
			if (!CheckIgnoreByPlotKeep())
			{
				OnEnterBattleState();
			}
			return;
		}
		TimerHandle? exitBattleHandle2 = ExitBattleHandle;
		if (exitBattleHandle2 != null && exitBattleHandle2.Valid())
		{
			return;
		}
		ExitBattleHandle = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ExitBattleHandle = null;
			if (AggroSet.Count == 0)
			{
				OnExitBattleState();
			}
		}), 1000f, (Stat)null, (string)null, true, 1f);
	}

	public bool CheckIgnoreByPlotKeep()
	{
		if (PlotModel.Instance.KeepBgAudio)
		{
			IsIgnoredByKeepBgAudio = true;
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[BGM] 提示: 剧情期间保持原背景音乐，跳过切换", default(ReadOnlySpan<(string, object)>));
			return true;
		}
		if (IsIgnoredByKeepBgAudio)
		{
			IsIgnoredByKeepBgAudio = false;
			Log.Instance.Info((ELogModule)34, (ELogAuthor)56, "[BGM] 提示: 由于先前被剧情保持了场景音乐，准备更新所有音乐状态", default(ReadOnlySpan<(string, object)>));
			TryUpdateBattleState();
			return true;
		}
		return false;
	}

	private bool CheckCurrentLevelPlay()
	{
		foreach (KeyValuePair<int, bool> item in CurrentRunningLevelPlay)
		{
			if (item.Value)
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateLevelPlayState(bool state)
	{
		foreach (int item in new List<int>(CurrentRunningLevelPlay.Keys))
		{
			if (CurrentRunningLevelPlay[item] != state)
			{
				CurrentRunningLevelPlay[item] = state;
			}
		}
	}

	private void OnLevelPlayStateNotify(int id, int state)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayInfo? processingLevelPlayInfo = LevelPlayModel.Instance.GetProcessingLevelPlayInfo(id);
		if (processingLevelPlayInfo != null && processingLevelPlayInfo.LevelPlayType == (Nullable)0 && state != 2 && state != 1)
		{
			if (CurrentRunningLevelPlay.ContainsKey(id))
			{
				CurrentRunningLevelPlay.Remove(id);
			}
			if (!CheckCurrentLevelPlay())
			{
				TryUpdateBattleState();
			}
		}
	}

	private void OnEnterLevelPlayNotify(int id)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		LevelPlayInfo? processingLevelPlayInfo = LevelPlayModel.Instance.GetProcessingLevelPlayInfo(id);
		if (processingLevelPlayInfo != null && processingLevelPlayInfo.LevelPlayType == (Nullable)0)
		{
			CurrentRunningLevelPlay.TryAdd(id, value: false);
		}
	}

	private void OnLeaveLevelPlayNotify(int id)
	{
		if (CurrentRunningLevelPlay.ContainsKey(id))
		{
			CurrentRunningLevelPlay.Remove(id);
			if (!CheckCurrentLevelPlay())
			{
				TryUpdateBattleState();
			}
		}
	}

	public void CleanAudioOnSysSettlement()
	{
		AudioSystem.Instance.PostEvent("clean_audio_on_sys_settlement");
	}

	private void BindPlayerWaterEntity(Entity? entity)
	{
		if (!WaterAudioStopped)
		{
			PlayerWaterEntity = entity;
			RefreshPlayerUnderwaterState();
		}
	}

	internal void OnUnderwaterAudioChanged(BaseAudioComponent component, bool? underwater)
	{
		if (!WaterAudioStopped)
		{
			if (PlayerWaterEntity == null && underwater.HasValue && (object)((EntityComponent)component).Entity == SceneTeamModel.Instance.GetCurrentEntity?.Entity)
			{
				PlayerWaterEntity = ((EntityComponent)component).Entity;
			}
			if (PlayerWaterEntity == ((EntityComponent)component).Entity && !WaterAudioTeleporting)
			{
				SetPlayerInWater(underwater == true);
			}
		}
	}

	internal void OnUnderwaterAudioEnded(BaseAudioComponent component)
	{
		if (PlayerWaterEntity == ((EntityComponent)component).Entity)
		{
			PlayerWaterEntity = null;
			SetPlayerInWater(inWater: false);
		}
	}

	private void RefreshPlayerUnderwaterState()
	{
		if (WaterAudioTeleporting || WaterAudioStopped)
		{
			SetPlayerInWater(inWater: false);
			return;
		}
		Entity playerWaterEntity = PlayerWaterEntity;
		BaseAudioComponent baseAudioComponent = ((playerWaterEntity != null) ? playerWaterEntity.GetComponent<BaseAudioComponent>() : null);
		bool? flag = null;
		if (playerWaterEntity != null && ((ObjectBase)playerWaterEntity).Valid && baseAudioComponent != null && ((EntityComponent)baseAudioComponent).Valid && ((EntityComponent)baseAudioComponent).Active)
		{
			flag = baseAudioComponent.RefreshUnderwaterState(notifyController: false);
		}
		if (PlayerWaterEntity == playerWaterEntity && !WaterAudioTeleporting && !WaterAudioStopped)
		{
			SetPlayerInWater(flag == true);
		}
	}

	private void SetPlayerInWater(bool inWater)
	{
		if (PlayerInWater != inWater)
		{
			PlayerInWater = inWater;
			AudioSystem.Instance.SetState("underwater", inWater ? "true" : "none", true);
		}
	}

	private void ClearWaterAudio()
	{
		WaterAudioStopped = true;
		PlayerWaterEntity = null;
		WaterAudioTeleporting = false;
		SetPlayerInWater(inWater: false);
	}

	public static GameAudioController GetOrCreateInstance()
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
		_Instance = new GameAudioController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static GameAudioController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public GameAudioController()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
	}
}
