using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Audio;
using CSharpScript.Core.Common;
using CSharpScript.Core.Framework;
using CSharpScript.Game.Module.Audio;
using UnrealEngine;

[TickController(0)]
public class EffectAudioController : ControllerBase
{
	public const string HIDDEN_FLAG_PAUSE_CONTEXT = "HiddenFlagPause";

	public const string HIDDEN_FLAG_RESUME_CONTEXT = "HiddenFlagResume";

	private readonly HashSet<int> HiddenFlagPausedUidSet = new HashSet<int>();

	private const int SPECIAL_MAP_ID = 9300;

	private const int SPECIAL_MAP_AUDIO_CD = 80;

	private const int SPECIAL_MAP_EVENT_SPAWN_CD = 100;

	private const int DELTA_TIME_INTERVAL = 25;

	private const int PRELOAD_ACTOR_COUNT = 20;

	private const int SPAWN_ACTOR_COUNT = 2;

	private int ActorUid;

	private int EffectAudioUid;

	private float DeltaTime;

	private readonly Transform ZeroTransform = Transform.Create((IQuat)(object)FQuat.Identity, (IVector)(object)Vector.ZeroVector, (IVector)(object)Vector.ZeroVector);

	private readonly Dictionary<int, IEffectActorInfo> ActorInfoMap = new Dictionary<int, IEffectActorInfo>();

	private readonly Dictionary<int, IEffectAudioInfo> AudioInfoMap = new Dictionary<int, IEffectAudioInfo>();

	private readonly Dictionary<string, double> AudioEventMap = new Dictionary<string, double>();

	private readonly Stat EffectStat = Stat.Create("EffectAudioController.HandlePendingMap", "", "");

	private readonly Stat LocationStat = Stat.Create("EffectAudioController.UpdateLocationOffsets", "", "");

	private readonly Dictionary<int, IEffectAudioInfo> PendingHandleMap = new Dictionary<int, IEffectAudioInfo>();

	private readonly Dictionary<int, IPendingEffectInfo> PendingEffectModelMap = new Dictionary<int, IPendingEffectInfo>();

	private readonly Dictionary<EHitEffectType, double> HitEffectMap = new Dictionary<EHitEffectType, double>();

	private readonly Dictionary<object, int> PlayerCtrlEffectModelMap = new Dictionary<object, int>();

	private readonly Dictionary<object, int> OtherCtrlEffectModelMap = new Dictionary<object, int>();

	private readonly List<int> DeletePendingList = new List<int>();

	private int CurrentSpawnActorCount;

	private readonly Dictionary<int, EffectModelAudioHandleInfo> EffectModelAudioHandleMap = new Dictionary<int, EffectModelAudioHandleInfo>();

	private static EffectAudioController? _Instance;

	protected override bool IsTickEvenPausedInternal => true;

	public static EffectAudioController Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < 20; i++)
		{
			AActor val = ActorSystem.Instance.Get(BP_EffectAudio_C.StaticClass(), ZeroTransform.ToUeTransform(), (AActor)null, true);
			if (val != null)
			{
				val.bIsPermanentActor = true;
				ActorSystem.Instance.Put("特效音频播放Actor预创建回池", val, (TClearFunction)null);
			}
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		float num = CharacterModel.Instance?.InverseSelfCenteredTimeDilation ?? 1f;
		DeltaTime += delta * num;
		if (!(DeltaTime < 25f))
		{
			DeltaTime = 0f;
			HandlePendingMap();
			UpdateLocationOffsets();
		}
	}

	private void UpdateLocationOffsets()
	{
		//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		if (ActorInfoMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, IEffectActorInfo> item in ActorInfoMap)
		{
			IEffectActorInfo value = item.Value;
			if (value.EffectUidList.Count == 0)
			{
				continue;
			}
			foreach (int effectUid in value.EffectUidList)
			{
				if (!AudioInfoMap.TryGetValue(effectUid, out IEffectAudioInfo value2) || value2.EffectActor == null)
				{
					continue;
				}
				object? effectActor = value2.EffectActor;
				AActor val = (AActor)((effectActor is AActor) ? effectActor : null);
				if (val != null && !((UnrealObject)val).IsValid())
				{
					continue;
				}
				FVectorDouble location;
				if (value2.IsTransform == true)
				{
					if (!value.EffectModel.Start && value2.EffectActor is FTransformDouble val2)
					{
						location = val2.GetLocation();
						FVector val3 = FVectorDouble.op_Implicit(ref location);
						FVector val4 = new FVector(val3.X, val3.Y, val3.Z);
						value.Locations.Add(val4);
					}
					continue;
				}
				object? effectActor2 = value2.EffectActor;
				AActor val5 = (AActor)((effectActor2 is AActor) ? effectActor2 : null);
				if (val5 == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("ActorUid", value.ActorUid);
					buffer[1] = ("GetType", value2.EffectActor?.GetType());
					buffer[2] = ("EffectActor", value2.EffectActor);
					instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] 类型判断失败", (ReadOnlySpan<(string, object)>)buffer);
					continue;
				}
				location = val5.D_K2_GetActorLocation();
				FVector val6 = FVectorDouble.op_Implicit(ref location);
				FVector val7 = new FVector(val6.X, val6.Y, val6.Z);
				if (value.EffectModel is EffectModelInfo { Model: var model } effectModelInfo && (model == null || ((UEffectModelAudio)model).LocationOffsets.Num() != 0))
				{
					for (int i = 0; i < ((UEffectModelAudio)effectModelInfo.Model).LocationOffsets.Num(); i++)
					{
						TArray<FVector> locations = value.Locations;
						FVector val8 = ((UEffectModelAudio)effectModelInfo.Model).LocationOffsets.Get(i);
						locations.Add((ref val7) + (ref val8));
					}
				}
				else if (value.EffectModel is EventModelInfo)
				{
					value.Locations.Add(val7);
				}
				else
				{
					value.Locations.Add(val7);
				}
			}
			if (value.EffectModel is EventModelInfo && !value.EffectModel.Start)
			{
				AudioSystem.Instance.SetRtpcValue("effect_count", (float)value.EffectUidList.Count, (Nullable)new SetRtpcValueArgs((int?)null, (Nullable)null, value.Actor));
			}
			value.EffectModel.Start = true;
			if (value.Locations.Num() > 0)
			{
				UAkComponent akComponent = value.AkComponent;
				TArray<FVector> locations2 = value.Locations;
				akComponent.SetLocationOffsets(ref locations2);
				value.Locations.Empty(true);
			}
		}
	}

	private IAudioInfo CreateEffectModel(object effectModel)
	{
		if (effectModel is EffectModelAudio model)
		{
			return new EffectModelInfo(model);
		}
		return new EventModelInfo((effectModel as string) ?? "");
	}

	public int AddPlayEffectAudio(OneOf<UEffectModelAudio, string> param, OneOf<AActor, FTransformDouble> effectActor = default(OneOf<AActor, FTransformDouble>), EHitEffectType? effectType = null, ERoleAudioPriorityType? priority = null, Action? callback = null, bool? isTransform = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return AddPlayEffectAudioInternal(param, effectActor, effectType, priority, callback, isTransform);
	}

	private int AddPlayEffectAudioInternal(object param, object? effectActor, EHitEffectType? effectType, ERoleAudioPriorityType? priority, Action? callback, bool? isTransform)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		object effectModel = param;
		if (param is OneOf<UEffectModelAudio, string> val)
		{
			effectModel = (val.IsT1 ? ((string)(object)val.AsT1) : val.AsT2);
		}
		object obj = effectActor;
		if (effectActor is OneOf<AActor, FTransformDouble> val2)
		{
			obj = (val2.IsT1 ? val2.AsT1 : ((object)val2.AsT2));
		}
		IAudioInfo audioInfo = CreateEffectModel(effectModel);
		AActor val3 = (AActor)((obj is AActor) ? obj : null);
		if (val3 != null && audioInfo is EffectModelInfo { Model: { } model } effectModelInfo && ((UEffectModelAudio)model).EnableOcclusion)
		{
			return PostAudioEventFromEffectModel(val3, effectModelInfo.Model, priority);
		}
		string audioEvent = audioInfo.GetAudioEvent();
		if (string.IsNullOrEmpty(audioEvent) || CheckSpecialInstanceDungeonEvent(audioEvent) || CheckHitEffectCooldownTime(effectType, audioEvent) || CheckSpecialInstanceDungeonCooldown(audioEvent))
		{
			return 0;
		}
		int num = ++EffectAudioUid;
		IEffectAudioInfo value = new EffectAudioInfo
		{
			ActorUid = 0,
			EffectActor = obj,
			IsTransform = isTransform,
			Callback = callback
		};
		PendingHandleMap[num] = value;
		PendingEffectModelMap[num] = new PendingEffectInfo
		{
			EffectModel = audioInfo,
			Priority = priority
		};
		return num;
	}

	public void OnStopEffectAudio(int uid, string? context = null, bool callback = true)
	{
		if (context == "HiddenFlagPause")
		{
			PauseEffectAudio(uid);
			return;
		}
		if (context == "HiddenFlagResume")
		{
			ResumeEffectAudio(uid);
			return;
		}
		bool flag = HiddenFlagPausedUidSet.Contains(uid);
		HiddenFlagPausedUidSet.Remove(uid);
		if (EffectModelAudioHandleMap.ContainsKey(uid))
		{
			StopAudioEventFromEffectModel(uid, flag);
		}
		else if (PendingHandleMap.ContainsKey(uid))
		{
			PendingHandleMap.Remove(uid);
			PendingEffectModelMap.Remove(uid);
			Log.Instance.Warn((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] Audio还在待处理列表中就Stop了", new ReadOnlySpan<(string, object)>(("EffectUid", (object)uid)));
		}
		else
		{
			if (!AudioInfoMap.TryGetValue(uid, out IEffectAudioInfo value))
			{
				return;
			}
			if (callback && value.Callback != null)
			{
				value.Callback();
			}
			int actorUid = value.ActorUid;
			if (!ActorInfoMap.TryGetValue(actorUid, out IEffectActorInfo value2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ActorUid", actorUid);
				buffer[1] = ("EffectUid", uid);
				instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] ActorInfoMap没有指定ActorUid", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			IAudioInfo effectModel = value2.EffectModel;
			if (effectModel == null || !effectModel.IsValid())
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("ActorUid", actorUid);
				buffer2[1] = ("EffectUid", uid);
				instance2.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] EffectModel无效", (ReadOnlySpan<(string, object)>)buffer2);
				return;
			}
			value2.EffectUidList.Remove(uid);
			if (!flag)
			{
				PlayTrailingAudioEvent(value, value2);
			}
			if (value2.EffectUidList.Count > 0)
			{
				RefreshInstancePausedState(value2);
			}
			if (value2.EffectUidList.Count == 0)
			{
				string audioEvent = value2.EffectModel.GetAudioEvent();
				if (!string.IsNullOrEmpty(audioEvent))
				{
					AudioEventMap.Remove(audioEvent);
				}
				StopAudioEvent(value2, flag);
				RecycleEffectActor(value2, value2.Priority);
				ActorInfoMap.Remove(actorUid);
			}
			AudioInfoMap.Remove(uid);
		}
	}

	private void RefreshInstancePausedState(IEffectActorInfo? actorHandle)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (actorHandle == null || actorHandle.AudioHandle == 0)
		{
			return;
		}
		bool flag = false;
		foreach (int effectUid in actorHandle.EffectUidList)
		{
			if (!HiddenFlagPausedUidSet.Contains(effectUid))
			{
				flag = true;
				break;
			}
		}
		AudioSystem.Instance.ExecuteAction(actorHandle.AudioHandle, (EAudioActionType)((!flag) ? 1 : 2), (Nullable)new ExecuteActionArgs((int?)0, (Nullable)null, (AActor)null));
	}

	private void PauseEffectAudio(int uid)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		if (!HiddenFlagPausedUidSet.Contains(uid))
		{
			HiddenFlagPausedUidSet.Add(uid);
			IEffectAudioInfo value2;
			if (EffectModelAudioHandleMap.TryGetValue(uid, out EffectModelAudioHandleInfo value) && value.AudioHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(value.AudioHandle, (EAudioActionType)1, (Nullable)new ExecuteActionArgs((int?)0, (Nullable)null, (AActor)null));
			}
			else if (AudioInfoMap.TryGetValue(uid, out value2))
			{
				RefreshInstancePausedState(ActorInfoMap.GetValueOrDefault(value2.ActorUid));
			}
		}
	}

	private void ResumeEffectAudio(int uid)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (HiddenFlagPausedUidSet.Remove(uid))
		{
			IEffectAudioInfo value2;
			if (EffectModelAudioHandleMap.TryGetValue(uid, out EffectModelAudioHandleInfo value) && value.AudioHandle != 0)
			{
				AudioSystem.Instance.ExecuteAction(value.AudioHandle, (EAudioActionType)2, (Nullable)new ExecuteActionArgs((int?)0, (Nullable)null, (AActor)null));
			}
			else if (AudioInfoMap.TryGetValue(uid, out value2))
			{
				RefreshInstancePausedState(ActorInfoMap.GetValueOrDefault(value2.ActorUid));
			}
		}
	}

	public bool CheckInSpecialInstanceDungeon()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable instanceDungeon = instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.MapConfigId;
			}
		}
		return num == 9300;
	}

	public bool CheckSpecialInstanceDungeonEvent(string name)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable instanceDungeon = instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.MapConfigId;
			}
		}
		if (num == 9300)
		{
			if (name.Contains("play_role_com_imp_texture") || name.Contains("play_enm_com_imp_texture"))
			{
				return true;
			}
			if (name.Contains("DA_Au_Role_Common_Imp_Texture"))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckHitEffectCooldownTime(EHitEffectType? effectType, string @event)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable instanceDungeon = instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.MapConfigId;
			}
		}
		if (num != 9300 || !effectType.HasValue || effectType == EHitEffectType.NeedAudio)
		{
			return false;
		}
		bool flag = Time.Instance.Now - (HitEffectMap.TryGetValue(effectType.Value, out var value) ? value : 0.0) < 80.0;
		if (!flag)
		{
			HitEffectMap[effectType.Value] = Time.Instance.Now;
		}
		return flag;
	}

	private void HandlePendingMap()
	{
		if (PendingHandleMap.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, IEffectAudioInfo> item in PendingHandleMap)
		{
			int key = item.Key;
			IEffectAudioInfo value = item.Value;
			HandlePendingItem(key, value);
		}
		foreach (int deletePending in DeletePendingList)
		{
			PendingHandleMap.Remove(deletePending);
			PendingEffectModelMap.Remove(deletePending);
		}
		DeletePendingList.Clear();
		if (CurrentSpawnActorCount >= 2 && PendingHandleMap.Count != 0)
		{
			DeltaTime = 25f;
		}
		CurrentSpawnActorCount = 0;
		PlayerCtrlEffectModelMap.Clear();
		OtherCtrlEffectModelMap.Clear();
	}

	private void HandlePendingItem(int uid, IEffectAudioInfo effectInfo)
	{
		if (!PendingEffectModelMap.TryGetValue(uid, out IPendingEffectInfo value))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] PendingEffectModelMap不含指定UID", new ReadOnlySpan<(string, object)>(("EffectUid", (object)uid)));
		}
		else if (!value.EffectModel.IsAudioEventValid())
		{
			DeletePendingList.Add(uid);
		}
		else if (CurrentSpawnActorCount < 2 || !CheckNeedSpawnActor(value.EffectModel, value.Priority))
		{
			DeletePendingList.Add(uid);
			int num = (effectInfo.ActorUid = GetSpawnActorUid(value.EffectModel, value.Priority));
			if (!ActorInfoMap.TryGetValue(num, out IEffectActorInfo value2))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ActorUid", num);
				buffer[1] = ("EffectUid", uid);
				buffer[2] = ("AudioEvent", value.EffectModel.GetAudioEvent());
				instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] 未能正常获取指定ActorInfo", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				value2.EffectUidList.Add(uid);
				AudioInfoMap[uid] = effectInfo;
				RefreshInstancePausedState(value2);
			}
		}
	}

	private bool CheckNeedSpawnActor(IAudioInfo effectModel, ERoleAudioPriorityType? priority)
	{
		if (priority == ERoleAudioPriorityType.OtherControl)
		{
			return !OtherCtrlEffectModelMap.ContainsKey(effectModel.GetCompare());
		}
		return !PlayerCtrlEffectModelMap.ContainsKey(effectModel.GetCompare());
	}

	private int GetSpawnActorUid(IAudioInfo effectModel, ERoleAudioPriorityType? priority)
	{
		if (priority == ERoleAudioPriorityType.OtherControl)
		{
			return GetActorUidFromMap(effectModel, OtherCtrlEffectModelMap, priority);
		}
		return GetActorUidFromMap(effectModel, PlayerCtrlEffectModelMap, priority);
	}

	private int GetActorUidFromMap(IAudioInfo effectModel, Dictionary<object, int> map, ERoleAudioPriorityType? priority)
	{
		object compare = effectModel.GetCompare();
		if (!map.ContainsKey(compare))
		{
			CurrentSpawnActorCount++;
			IEffectActorInfo effectActorInfo = CreateEffectActorInfo(effectModel, priority);
			if (effectActorInfo == null)
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] 未能正常SpawnActor", new ReadOnlySpan<(string, object)>(("AudioEvent", (object)effectModel.GetAudioEvent())));
				return 0;
			}
			if (priority.HasValue)
			{
				GameAudioController.Instance.SetRolePriority(priority.Value, effectActorInfo.Actor);
			}
			map[compare] = effectActorInfo.ActorUid;
			ActorInfoMap[effectActorInfo.ActorUid] = effectActorInfo;
			string audioEvent = effectModel.GetAudioEvent();
			if (!string.IsNullOrEmpty(audioEvent))
			{
				AudioEventMap[audioEvent] = Time.Instance.Now;
				PostAudioEvent(effectActorInfo, effectModel, audioEvent);
			}
		}
		return map[compare];
	}

	private IEffectActorInfo? CreateEffectActorInfo(IAudioInfo model, ERoleAudioPriorityType? priority)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get(BP_EffectAudio_C.StaticClass(), ZeroTransform.ToUeTransform(), (AActor)null, true);
		if (val == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "GetActor失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		val.bIsPermanentActor = true;
		UActorComponent componentByClass = val.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UAkComponent.StaticClass()));
		UAkComponent val2 = (UAkComponent)(object)((componentByClass is UAkComponent) ? componentByClass : null);
		if (val2 == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] 获取AkComponent失败", default(ReadOnlySpan<(string, object)>));
			ActorSystem.Instance.Put("获取AkComponent失败", val, (TClearFunction)null);
			return null;
		}
		return new EffectActorInfo
		{
			ActorUid = ++ActorUid,
			Actor = val,
			AkComponent = val2,
			Locations = new TArray<FVector>(),
			EffectUidList = new HashSet<int>(),
			AudioHandle = 0,
			EffectModel = model,
			Priority = priority
		};
	}

	private void RecycleEffectActor(IEffectActorInfo actorHandle, ERoleAudioPriorityType? priority)
	{
		if (priority.HasValue)
		{
			GameAudioController.Instance.SetRolePriority(ERoleAudioPriorityType.PlayerControl, actorHandle.Actor);
		}
		((UActorComponent)actorHandle.AkComponent).SetComponentTickEnabled(false);
		ActorSystem.Instance.Put("特效音频播放完成Actor回池", actorHandle.Actor, (TClearFunction)null);
	}

	private void PostAudioEvent(IEffectActorInfo actorHandle, IAudioInfo effectModel, string eventName)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		UAkComponent akComponent = actorHandle.AkComponent;
		if (akComponent == null || akComponent == null)
		{
			return;
		}
		actorHandle.AudioHandle = AudioSystem.Instance.PostEvent(eventName, akComponent, (Nullable)new PostEventArgs
		{
			StopWhenOwnerDestroyed = !Info.Instance.IsGameRunning(),
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_000d: Unknown result type (might be due to invalid IL or missing references)
				if (actorHandle.AudioHandle == 0 || (int)callbackType != 0)
				{
					return;
				}
				foreach (int item in new List<int>(actorHandle.EffectUidList))
				{
					OnStopEffectAudio(item, "Callback");
				}
			}
		});
	}

	public int PostAudioEventFromEffectModel(AActor actor, EffectModelAudio effectModel, ERoleAudioPriorityType? priority = null)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		int uid = ++EffectAudioUid;
		EffectModelAudioHandleMap[uid] = new EffectModelAudioHandleInfo
		{
			AudioHandle = 0,
			EffectModel = effectModel
		};
		UAkComponent akComponent = AudioSystem.Instance.GetAkComponent(OneOf<AActor, USceneComponent>.op_Implicit(actor), (Nullable)FName.op_Implicit((string)null), (Action<AActor, UAkComponent>)null);
		UAkAudioEvent audioEvent = ((UEffectModelAudio)effectModel).AudioEvent;
		string text = ((audioEvent != null) ? ((UnrealUObject)audioEvent).GetName() : null);
		if (string.IsNullOrEmpty(text) || akComponent == null)
		{
			return 0;
		}
		if (priority.HasValue)
		{
			GameAudioController.Instance.SetRolePriority(priority.Value, actor);
		}
		akComponent.bEnableOcclusion = ((UEffectModelAudio)effectModel).EnableOcclusion;
		int audioHandle = 0;
		audioHandle = AudioSystem.Instance.PostEvent(text, akComponent, (Nullable)new PostEventArgs
		{
			StopWhenOwnerDestroyed = !Info.Instance.IsGameRunning(),
			CallbackMask = (ECallbackMask)1,
			CallbackHandler = (EAkCallbackType callbackType, UAkCallbackInfo? callbackInfo) =>
			{
				//IL_0008: Unknown result type (might be due to invalid IL or missing references)
				if (audioHandle != 0 && (int)callbackType == 0)
				{
					StopAudioEventFromEffectModel(uid);
				}
			}
		});
		EffectModelAudioHandleMap[uid] = new EffectModelAudioHandleInfo
		{
			AudioHandle = audioHandle,
			EffectModel = effectModel,
			AkComponent = akComponent
		};
		return uid;
	}

	private void StopAudioEventFromEffectModel(int uid, bool wasHiddenPaused = false)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		if (EffectModelAudioHandleMap.TryGetValue(uid, out EffectModelAudioHandleInfo value))
		{
			int audioHandle = value.AudioHandle;
			UAkComponent akComponent = value.AkComponent;
			EffectModelAudio effectModel = value.EffectModel;
			if (audioHandle != 0 && ((effectModel == null || !((UEffectModelAudio)effectModel).KeepAlive) | wasHiddenPaused))
			{
				_003F val = AudioSystem.Instance;
				int num = audioHandle;
				int? num2;
				if (wasHiddenPaused)
				{
					num2 = 0;
				}
				else
				{
					num2 = ((effectModel != null) ? new int?(((UEffectModelAudio)effectModel).FadeOutTime) : ((int?)null));
				}
				((AudioSystem)val).ExecuteAction(num, (EAudioActionType)0, (Nullable)new ExecuteActionArgs(num2, (effectModel != null) ? new Nullable(((UEffectModelAudio)effectModel).FadeOutCurve) : ((Nullable)null), (AActor)null));
			}
			object obj;
			if (effectModel == null)
			{
				obj = null;
			}
			else
			{
				UAkAudioEvent trailingAudioEvent = ((UEffectModelAudio)effectModel).TrailingAudioEvent;
				obj = ((trailingAudioEvent != null) ? ((UnrealUObject)trailingAudioEvent).GetName() : null);
			}
			string text = (string)obj;
			UAkAudioEvent val2 = ((effectModel != null) ? ((UEffectModelAudio)effectModel).TrailingAudioEvent : null);
			if (!wasHiddenPaused && !string.IsNullOrEmpty(text) && val2 != null && ((UnrealObject)val2).IsValid() && akComponent != null)
			{
				FVectorDouble val3 = ((USceneComponent)akComponent).D_K2_GetComponentLocation();
				FTransformDouble value2 = new FTransformDouble(ref val3);
				AudioSystem.Instance.PostEvent(text, (Nullable)value2, (Nullable)null);
			}
			EffectModelAudioHandleMap.Remove(uid);
		}
	}

	private void StopAudioEvent(IEffectActorInfo actorHandle, bool wasHiddenPaused = false)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		if (actorHandle.AudioHandle == 0)
		{
			return;
		}
		if (actorHandle.EffectModel is EffectModelInfo)
		{
			EffectModelInfo effectModelInfo = actorHandle.EffectModel as EffectModelInfo;
			int num;
			if (effectModelInfo == null)
			{
				num = 1;
			}
			else
			{
				EffectModelAudio? model = effectModelInfo.Model;
				num = ((((model != null) ? new bool?(((UEffectModelAudio)model).KeepAlive) : ((bool?)null)) != true) ? 1 : 0);
			}
			if (((uint)num | (wasHiddenPaused ? 1u : 0u)) == 0)
			{
				return;
			}
			AudioSystem instance = AudioSystem.Instance;
			int audioHandle = actorHandle.AudioHandle;
			int? num2;
			if (!wasHiddenPaused)
			{
				if (effectModelInfo == null)
				{
					num2 = null;
				}
				else
				{
					EffectModelAudio? model2 = effectModelInfo.Model;
					num2 = ((model2 != null) ? new int?(((UEffectModelAudio)model2).FadeOutTime) : ((int?)null));
				}
			}
			else
			{
				num2 = 0;
			}
			Nullable val;
			if (effectModelInfo == null)
			{
				val = null;
			}
			else
			{
				EffectModelAudio? model3 = effectModelInfo.Model;
				val = ((model3 != null) ? new Nullable(((UEffectModelAudio)model3).FadeOutCurve) : ((Nullable)null));
			}
			instance.ExecuteAction(audioHandle, (EAudioActionType)0, (Nullable)new ExecuteActionArgs(num2, val, (AActor)null));
			actorHandle.AudioHandle = 0;
		}
		else
		{
			AudioSystem.Instance.ExecuteAction(actorHandle.AudioHandle, (EAudioActionType)0, (Nullable)null);
			actorHandle.AudioHandle = 0;
		}
	}

	private void PlayTrailingAudioEvent(IEffectAudioInfo effect, IEffectActorInfo actorHandle)
	{
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_014c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		EffectModelInfo effectModelInfo = actorHandle.EffectModel as EffectModelInfo;
		object obj;
		if (effectModelInfo == null)
		{
			obj = null;
		}
		else
		{
			EffectModelAudio? model = effectModelInfo.Model;
			if (model == null)
			{
				obj = null;
			}
			else
			{
				UAkAudioEvent trailingAudioEvent = ((UEffectModelAudio)model).TrailingAudioEvent;
				obj = ((trailingAudioEvent != null) ? ((UnrealUObject)trailingAudioEvent).GetName() : null);
			}
		}
		string text = (string)obj;
		object obj2;
		if (effectModelInfo == null)
		{
			obj2 = null;
		}
		else
		{
			EffectModelAudio? model2 = effectModelInfo.Model;
			obj2 = ((model2 != null) ? ((UEffectModelAudio)model2).TrailingAudioEvent : null);
		}
		UAkAudioEvent val = (UAkAudioEvent)obj2;
		if (string.IsNullOrEmpty(text) || val == null || !((UnrealObject)val).IsValid() || effect == null)
		{
			return;
		}
		if (val.IsInfinite)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("EventName", text);
			buffer[1] = ("EffectModel", effectModelInfo);
			buffer[2] = ("EffectActor", ((UnrealUObject)actorHandle.Actor).GetName());
			instance.Error((ELogModule)34, (ELogAuthor)43, "[EffectAudioCtrl] 拖尾AudioEvent事件IsInfinite", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		Nullable val2 = null;
		object? effectActor = effect.EffectActor;
		AActor val3 = (AActor)((effectActor is AActor) ? effectActor : null);
		if (val3 != null)
		{
			FVectorDouble val4 = val3.D_K2_GetActorLocation();
			val2 = new FTransformDouble(ref val4);
		}
		else if (effect.EffectActor is FTransformDouble value)
		{
			val2 = value;
		}
		if (val2.HasValue)
		{
			AddPlayEffectAudio(OneOf<UEffectModelAudio, string>.op_Implicit(text), OneOf<AActor, FTransformDouble>.op_Implicit(val2.Value), null, actorHandle.Priority, null, true);
		}
	}

	private bool CheckSpecialInstanceDungeonCooldown(string @event)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		GameModeModel instance = GameModeModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			Nullable instanceDungeon = instance.InstanceDungeon;
			if (!instanceDungeon.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.MapConfigId;
			}
		}
		if (num == 9300 && AudioEventMap.TryGetValue(@event, out var value))
		{
			double num2 = Time.Instance.Now - value;
			_ = 100.0;
			return num2 < 100.0;
		}
		return false;
	}

	private string GetHitEffectTypeDesc(EHitEffectType type)
	{
		return type switch
		{
			EHitEffectType.BulletHitEffect => "子弹的命中音效", 
			EHitEffectType.OnHitAudio => "受击音效", 
			EHitEffectType.OnHitEffect => "受击特效", 
			_ => type.ToString(), 
		};
	}

	public static EffectAudioController GetOrCreateInstance()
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
		_Instance = new EffectAudioController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static EffectAudioController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public EffectAudioController()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
	}
}
