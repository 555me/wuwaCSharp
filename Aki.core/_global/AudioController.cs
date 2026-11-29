using System;
using System.Collections.Generic;
using UnrealEngine;
using UnrealEngine.Extension;

public class AudioController : Singleton, ITickable
{
	private readonly AudioPool AudioPool = new AudioPool();

	private readonly Dictionary<string, HashSet<string>> AudioKeyMap = new Dictionary<string, HashSet<string>>();

	private readonly Dictionary<string, PlayResult> AudioPlayResultMap = new Dictionary<string, PlayResult>();

	private readonly Stat StatPlayAudioByEventPath = Stat.Create("PlayAudioByEventPath");

	private static AudioController? _instance;

	public static AudioController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new AudioController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void PostEventByUi(string eventPath, PlayResult? playResult = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null)
	{
		PostEvent(eventPath, null, playResult, callbackMask, postEventCallback);
	}

	public void PostEvent(string eventPath, AActor? actor = null, PlayResult? playResult = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null, bool? bStopWhenAttachedToDestroyed = null, bool isFollow = true, string eventName = "")
	{
		int? playingId = 0;
		if (playResult != null)
		{
			playResult.EventPath = eventPath;
		}
		if (GetAudioEvent(eventPath, needLoad: false) != null)
		{
			doPostEvent();
		}
		else
		{
			LoadAndAddCallback(eventPath, doPostEvent, playResult);
		}
		void doPostEvent()
		{
			playingId = PlayAudioByEventPath(eventPath, actor, callbackMask, postEventCallback, bStopWhenAttachedToDestroyed, isFollow, eventName);
			if (playResult != null)
			{
				playResult.AddPlayingId(playingId.Value);
				playResult.CallbackIds.Clear();
			}
		}
	}

	public void PostEventByComponent(string eventPath, UAkComponent? component = null, PlayResult? playResult = null, Action? loadCallback = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null, bool isFollow = true)
	{
		int? playingId = 0;
		if (playResult != null)
		{
			playResult.EventPath = eventPath;
		}
		if (GetAudioEvent(eventPath, needLoad: false) != null)
		{
			doPostEvent();
		}
		else
		{
			LoadAndAddCallback(eventPath, doPostEvent, playResult);
		}
		void doPostEvent()
		{
			playingId = PlayComponentAudioByEventPath(eventPath, component, callbackMask, postEventCallback, isFollow);
			if (playResult != null)
			{
				playResult.AddPlayingId(playingId.Value);
				playResult.CallbackIds.Clear();
			}
			if (loadCallback != null)
			{
				loadCallback();
			}
		}
	}

	public void StopEvent(PlayResult playResult, bool stopPlay = true, int? transitionDuration = null)
	{
		if (stopPlay && playResult.PlayingIds.Count > 0)
		{
			foreach (int playingId in playResult.PlayingIds)
			{
				StopAudioByPlayId(playingId, transitionDuration);
			}
			playResult.PlayingIds.Clear();
		}
		if (playResult.CallbackIds.Count <= 0)
		{
			return;
		}
		foreach (int callbackId in playResult.CallbackIds)
		{
			DeleteAudioEventCallback(playResult.EventPath, callbackId);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("eventPath", playResult.EventPath);
			buffer[1] = ("CallbackId", callbackId);
			instance.Info((ELogModule)34, (ELogAuthor)34, "停止加载音频", buffer);
		}
		playResult.CallbackIds.Clear();
	}

	public bool LoadAudioEvent(string eventPath)
	{
		if (string.IsNullOrEmpty(eventPath))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "没有传入音频事件资源路径", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return AudioPool.GetAudioPool(eventPath) != null;
	}

	public int? AddAudioEventCallback(string eventPath, Action callback)
	{
		return AudioPool.AddCallbackToLoad(eventPath, callback);
	}

	public void LoadAndAddCallback(string eventPath, Action callback, PlayResult? playResult = null)
	{
		AudioPool.LoadAndAddCallback(eventPath, callback, playResult);
	}

	private void DeleteAudioEventCallback(string eventPath, int callbackId)
	{
		AudioPool.DeleteCallback(eventPath, callbackId);
	}

	public int? PlayAudioByEventPath(string? eventPath, AActor? rootActor = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null, bool? bStopWhenAttachedToDestroyed = null, bool isFollow = true, string eventName = "")
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		UAkAudioEvent audioEvent = GetAudioEvent(eventPath, needLoad: false);
		if (string.IsNullOrEmpty(eventPath) || audioEvent == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "没有对应的音频事件资源，请检查是否已经加载！", ("eventPath", (object)eventPath));
			return null;
		}
		AudioPool.SetPlayFlag(eventPath);
		int num = 0;
		int value;
		if (rootActor == null)
		{
			value = audioEvent.PostOnActor((AActor)null, ref postEventCallback, callbackMask.GetValueOrDefault(), false);
		}
		else
		{
			value = (isFollow ? UAkGameplayStatics.PostEvent(audioEvent, rootActor, callbackMask.GetValueOrDefault(), ref postEventCallback, bStopWhenAttachedToDestroyed == true, eventName) : UAkGameplayStatics.D_PostEventAtLocation(audioEvent, rootActor.D_K2_GetActorLocation(), new FRotator(0f, 0f, 0f), eventName, (UObject)(object)UObjectExtensions.GetWorld((UObject)(object)rootActor)));
		}
		return value;
	}

	private int? PlayComponentAudioByEventPath(string eventPath, UAkComponent? component = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null, bool isFollow = true)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		UAkAudioEvent audioEvent = GetAudioEvent(eventPath, needLoad: false);
		if (audioEvent == null)
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "没有对应的音频事件资源，请检查是否已经加载！", ("eventPath", (object)eventPath));
			return null;
		}
		AudioPool.SetPlayFlag(eventPath);
		if (component == null)
		{
			return audioEvent.PostOnActor((AActor)null, ref postEventCallback, callbackMask.GetValueOrDefault(), false);
		}
		if (!isFollow)
		{
			return UAkGameplayStatics.D_PostEventAtLocation(audioEvent, ((USceneComponent)component).D_K2_GetComponentLocation(), new FRotator(0f, 0f, 0f), "", (UObject)(object)UObjectExtensions.GetWorld((UObject)(object)component));
		}
		return ((UAkGameObject)component).PostAkEvent(audioEvent, callbackMask.Value, ref postEventCallback, ((UnrealUObject)audioEvent).GetName());
	}

	public void StopAudio(AActor? audioActor)
	{
		UKuroAudioStatics.StopAll(audioActor);
	}

	public void StopAudioByPlayId(int playId, int? transitionDuration = null)
	{
		UAkGameplayStatics.ExecuteActionOnPlayingID((EAkActionOnEventType)0, playId, transitionDuration.GetValueOrDefault(), (EAkCurveInterpolation)4);
	}

	public void PauseAudioByPlayId(int playId)
	{
		UAkGameplayStatics.ExecuteActionOnPlayingID((EAkActionOnEventType)1, playId, 0, (EAkCurveInterpolation)4);
	}

	public void ResumeAudioByPlayId(int playId)
	{
		UAkGameplayStatics.ExecuteActionOnPlayingID((EAkActionOnEventType)2, playId, 0, (EAkCurveInterpolation)4);
	}

	public void ExecuteActionOnEvent(UAkAudioEvent @event, EAkActionOnEventType actionType, AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UAkGameplayStatics.ExecuteActionOnEvent(@event, actionType, actor, 0, (EAkCurveInterpolation)4, 0);
	}

	public void SetSwitch(string group, string state, AActor actor)
	{
		if (!AudioDefine.SwitchGroups.TryGetValue(group, out IReadOnlySet<string> value))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)3, "group没有在AudioDefine.SwitchGroups进行定义", ("group", (object)group));
		}
		else if (value.Count > 0 && !value.Contains(state))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("group", group);
			buffer[1] = ("state", state);
			instance.Error((ELogModule)34, (ELogAuthor)3, "group不存在state定义", buffer);
		}
		else
		{
			UKuroAudioStatics.SetSwitch(group, state, actor);
		}
	}

	public void SetSwitchValue(UAkSwitchValue? switchValue, AActor audioActor)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UAkGameplayStatics.SetSwitch(switchValue, audioActor, FName.op_Implicit((string)null), FName.op_Implicit((string)null));
	}

	public void SetState(string group, string state)
	{
		if (!AudioDefine.StateGroups.TryGetValue(group, out IReadOnlySet<string> value))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)3, "group没有在AudioDefine.StateGroups进行定义", ("group", (object)group));
		}
		else if (value.Count > 0 && !value.Contains(state))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("group", group);
			buffer[1] = ("state", state);
			instance.Error((ELogModule)34, (ELogAuthor)3, "group不存在state定义", buffer);
		}
		else
		{
			UKuroAudioStatics.SetState(group, state);
		}
	}

	public void Tick(float delta)
	{
		AudioPool.Tick(delta);
	}

	public void SetRTPCValue(float value, string rtpc, UAkRtpc? rtpcValue = null, int? interpolationTimeMs = null, AActor? actor = null)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UAkGameplayStatics.SetRTPCValue(rtpcValue, value, interpolationTimeMs.GetValueOrDefault(), actor, new FName(rtpc));
	}

	public void GetRTPCValue(ref float retValue, string rtpc, UAkRtpc? rtpcValue = null, AActor? actor = null, int playingId = 0)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ERTPCValueType val = (ERTPCValueType)0;
		UAkGameplayStatics.GetRTPCValue(rtpcValue, playingId, (ERTPCValueType)3, ref retValue, ref val, actor, new FName(rtpc));
	}

	public UAkAudioEvent? GetAudioEvent(string? eventPath, bool needLoad = true)
	{
		if (string.IsNullOrEmpty(eventPath))
		{
			Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "没有传入音频事件资源路径", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return AudioPool.GetAudioPool(eventPath, needLoad);
	}

	public void PostEventNotInputPool(string eventPath, AActor? rootActor = null, Action<UAkAudioEvent?, int?>? callback = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null, bool? bStopWhenAttachedToDestroyed = null, bool isFollow = true)
	{
		if (StringUtils.IsNothing(eventPath))
		{
			if (callback != null)
			{
				callback(null, null);
			}
			return;
		}
		ResourceSystem.Instance.LoadAsync<UAkAudioEvent>(eventPath, (Action<UAkAudioEvent?, string>?)((UAkAudioEvent? audioEvent, string _) =>
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			if (audioEvent == null || !((UnrealObject)audioEvent).IsValid())
			{
				Log.Instance.Error((ELogModule)34, (ELogAuthor)22, "不进入缓存池音效加载资源失败：", ("eventPath: ", (object)eventPath));
				if (callback != null)
				{
					callback(null, null);
				}
			}
			else
			{
				int num = 0;
				num = ((rootActor == null) ? audioEvent.PostOnActor((AActor)null, ref postEventCallback, callbackMask.GetValueOrDefault(), false) : (isFollow ? UAkGameplayStatics.PostEvent(audioEvent, rootActor, callbackMask.Value, ref postEventCallback, bStopWhenAttachedToDestroyed == true, "") : UAkGameplayStatics.D_PostEventAtLocation(audioEvent, rootActor.D_K2_GetActorLocation(), new FRotator(0f, 0f, 0f), "", (UObject)(object)UObjectExtensions.GetWorld((UObject)(object)rootActor))));
				if (callback != null)
				{
					callback(audioEvent, num);
				}
			}
		}), 100, "js_undefined");
	}

	public void PostEventByExternalSourcesByUi(string eventPath, string mediaName, string externalSourceName, PlayResult? playResult = null, Action? loadCallback = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null)
	{
		PostEventByExternalSources(eventPath, null, mediaName, externalSourceName, playResult, loadCallback, callbackMask, postEventCallback);
	}

	public void PostEventByExternalSources(string eventPath, AActor? actor = null, string mediaName = "", string externalSourceName = "", PlayResult? playResult = null, Action? loadCallback = null, int? callbackMask = null, FOnAkPostEventCallback? postEventCallback = null)
	{
		if (StringUtils.IsNothing(mediaName) || StringUtils.IsNothing(externalSourceName))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("MediaName", mediaName);
			buffer[1] = ("ExternalSourceName", externalSourceName);
			instance.Error((ELogModule)34, (ELogAuthor)22, "输入MediaName 或者 ExternalSourceName 异常", buffer);
		}
		UWwiseExternalSourceStatics.SetExternalSourceMediaByName(externalSourceName, mediaName);
		PostEvent(eventPath, actor, playResult, callbackMask, postEventCallback);
	}

	public void SetMultiplePositions(UAkComponent? component, TArray<FTransformDouble> positions, Nullable multiPositionType = null)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		UAkGameplayStatics.D_SetMultiplePositions(component, positions, (EAkMultiPositionType)(((Nullable)multiPositionType) ?? 2));
	}

	public void PostSelectableAudioEvent(string eventPath, AActor actor)
	{
		string audioKey = AddAudioKey(eventPath, ((UnrealUObject)actor).GetName());
		PlayResult playResult = AddAudioPlayResult(audioKey);
		if (playResult != null)
		{
			PostEventByUi(eventPath, playResult);
		}
	}

	public void StopSelectableAudioEventByName(string name)
	{
		HashSet<string> audioKeySet = GetAudioKeySet(name);
		if (audioKeySet != null)
		{
			StopAudioKeySetEvent(audioKeySet);
		}
	}

	public void StopSelectableAudioEvent(AActor actor)
	{
		HashSet<string> audioKeySet = GetAudioKeySet(((UnrealUObject)actor).GetName());
		if (audioKeySet != null)
		{
			StopAudioKeySetEvent(audioKeySet);
		}
	}

	private void StopAudioKeySetEvent(HashSet<string> audioKeySet)
	{
		foreach (string item in audioKeySet)
		{
			PlayResult andDeleteAudioPlayResult = GetAndDeleteAudioPlayResult(item);
			if (andDeleteAudioPlayResult != null)
			{
				StopEvent(andDeleteAudioPlayResult, stopPlay: false);
			}
		}
	}

	private PlayResult? AddAudioPlayResult(string audioKey)
	{
		if (!StringUtils.IsEmpty(audioKey))
		{
			PlayResult value = null;
			if (!AudioPlayResultMap.TryGetValue(audioKey, out value))
			{
				value = new PlayResult();
				AudioPlayResultMap[audioKey] = value;
			}
			return value;
		}
		return null;
	}

	private void ClearAudioPlay()
	{
		foreach (HashSet<string> value in AudioKeyMap.Values)
		{
			StopAudioKeySetEvent(value);
		}
		AudioKeyMap.Clear();
		AudioPlayResultMap.Clear();
	}

	private PlayResult? GetAndDeleteAudioPlayResult(string audioKey)
	{
		PlayResult value = null;
		if (AudioPlayResultMap.TryGetValue(audioKey, out value))
		{
			AudioPlayResultMap.Remove(audioKey);
		}
		return value;
	}

	private string AddAudioKey(string eventPath, string actorName)
	{
		string text = eventPath + "_" + actorName;
		if (!AudioKeyMap.TryGetValue(actorName, out HashSet<string> value))
		{
			value = new HashSet<string>();
			AudioKeyMap[actorName] = value;
		}
		value.Add(text);
		return text;
	}

	private HashSet<string>? GetAudioKeySet(string audioKey)
	{
		HashSet<string> value = null;
		AudioKeyMap.TryGetValue(audioKey, out value);
		return value;
	}

	public void Clear()
	{
		ClearAudioPlay();
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		AudioController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static AudioController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
