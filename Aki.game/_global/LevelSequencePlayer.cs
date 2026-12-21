using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LevelSequencePlayer : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAsync_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LevelSequencePlayer _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		public bool playReverse;

		public CustomPromise<bool> stopPromise;

		public float? playRate;

		public bool bJumpToLastFrame;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LevelSequencePlayer levelSequencePlayer = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009c;
				}
				levelSequencePlayer.PlaySequencePurely(sequenceName, blockClick, playReverse, stopPromise, playRate, bJumpToLastFrame);
				if (stopPromise != null)
				{
					val = stopPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlaySequenceAsync_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_009c;
				}
				goto end_IL_000e;
				IL_009c:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private readonly Dictionary<string, USequencePlayContext> PlayContextMap = new Dictionary<string, USequencePlayContext>();

	private AUIBaseActor? UiBaseActor;

	private UUIItem? UiItem;

	private TSequenceEndEvent[]? OnSequenceEndEvent;

	private TSequenceStartEvent[]? OnSequenceStartEvent;

	private string? CurrentSequenceName;

	private static HashSet<LevelSequencePlayer>? _playingInstances;

	private static bool Banned;

	private readonly Dictionary<string, SequenceData> PlayingSequenceNameMap = new Dictionary<string, SequenceData>();

	private static HashSet<LevelSequencePlayer> PlayingInstances => _playingInstances;

	static LevelSequencePlayer()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public LevelSequencePlayer(UUIItem? uiItem = null)
	{
		UiItem = uiItem;
		AActor obj = ((uiItem != null) ? ((UActorComponent)uiItem).GetOwner() : null);
		UiBaseActor = (AUIBaseActor?)(object)((obj is AUIBaseActor) ? obj : null);
		UiBaseActor.OnPreDestroyed.Add((Action<AActor>)AutoDestroy);
	}

	private void AutoDestroy(AActor? _)
	{
		Clear();
	}

	public void BindSequenceCloseEvent(TSequenceEndEvent sequencePlayCloseEvent, bool clear = false)
	{
		if (clear && OnSequenceEndEvent != null)
		{
			OnSequenceEndEvent = Array.Empty<TSequenceEndEvent>();
		}
		if (OnSequenceEndEvent == null)
		{
			OnSequenceEndEvent = Array.Empty<TSequenceEndEvent>();
		}
		TSequenceEndEvent[] array = new TSequenceEndEvent[OnSequenceEndEvent.Length + 1];
		OnSequenceEndEvent.CopyTo(array, 0);
		array[OnSequenceEndEvent.Length] = sequencePlayCloseEvent;
		OnSequenceEndEvent = array;
	}

	public void BindSequenceStartEvent(TSequenceStartEvent sequenceStartEvent)
	{
		if (OnSequenceStartEvent == null)
		{
			OnSequenceStartEvent = new TSequenceStartEvent[0];
		}
		TSequenceStartEvent[] array = new TSequenceStartEvent[OnSequenceStartEvent.Length + 1];
		OnSequenceStartEvent.CopyTo(array, 0);
		array[OnSequenceStartEvent.Length] = sequenceStartEvent;
		OnSequenceStartEvent = array;
	}

	public void StopCurrentSequence(bool needEvent = false, bool toLastFrame = false)
	{
		if (CurrentSequenceName != null)
		{
			StopSequenceByKey(CurrentSequenceName, needEvent, toLastFrame);
			CurrentSequenceName = null;
		}
	}

	public void StopSequenceByKey(string sequenceName, bool needEvent = false, bool toLastFrame = false)
	{
		if (IsValid())
		{
			if (toLastFrame)
			{
				EndSequenceLastFrame(sequenceName);
			}
			if (PlayingSequenceNameMap.TryGetValue(sequenceName, out SequenceData value))
			{
				value.NeedFinishEvent = needEvent;
			}
			if (PlayContextMap.TryGetValue(sequenceName, out USequencePlayContext value2) && ((UnrealObject)value2).IsValid())
			{
				value2.TryStop();
			}
			else
			{
				OnSequenceStop(sequenceName);
			}
		}
	}

	public void ReplaySequenceByKey(string sequenceName)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected Obj, but got Unknown
		if (!IsValid() || !PlayingSequenceNameMap.TryGetValue(sequenceName, out SequenceData value) || !PlayContextMap.TryGetValue(sequenceName, out USequencePlayContext _))
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = UiBaseActor.GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey == null || !((UnrealObject)sequencePlayerByKey).IsValid())
		{
			return;
		}
		ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
		if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
		{
			if (((UMovieSceneSequencePlayer)sequencePlayer).IsStopped())
			{
				PlayLevelSequenceByName(sequenceName, value.IsBlock);
				return;
			}
			AUIBaseActor? uiBaseActor = UiBaseActor;
			FFrameTime val = new FFrameTime();
			uiBaseActor.SequenceJumpToSecondByKey(sequenceName, ref val);
		}
	}

	public void SequenceJumpToStartWhenPlaying(string sequenceName)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected Obj, but got Unknown
		if (!IsValid())
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = UiBaseActor.GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null && ((UnrealObject)sequencePlayerByKey).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.SequencePlayer;
			if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid() && !((UMovieSceneSequencePlayer)sequencePlayer).IsStopped())
			{
				AUIBaseActor? uiBaseActor = UiBaseActor;
				FFrameTime val = new FFrameTime();
				uiBaseActor.SequenceJumpToSecondByKey(sequenceName, ref val);
			}
		}
	}

	public void ChangePlaybackDirection(string sequenceName)
	{
		if (!PlayingSequenceNameMap.TryGetValue(sequenceName, out SequenceData _) || !PlayContextMap.TryGetValue(sequenceName, out USequencePlayContext _))
		{
			return;
		}
		ALevelSequenceActor sequencePlayerByKey = UiBaseActor.GetSequencePlayerByKey(sequenceName);
		if (sequencePlayerByKey != null && ((UnrealObject)sequencePlayerByKey).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = sequencePlayerByKey.GetSequencePlayer();
			if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid())
			{
				((UMovieSceneSequencePlayer)sequencePlayer).ChangePlaybackDirection();
			}
		}
	}

	public string? GetCurrentSequence()
	{
		return CurrentSequenceName;
	}

	public void PauseSequence()
	{
		if (IsValid() && CurrentSequenceName != null)
		{
			ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(CurrentSequenceName);
			USequencePlayContext value;
			if (levelSequenceActor != null)
			{
				((UMovieSceneSequencePlayer)levelSequenceActor.SequencePlayer).Pause();
			}
			else if (PlayContextMap.TryGetValue(CurrentSequenceName, out value))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("停止节点", UiItem.GetDisplayName());
				buffer[1] = ("关卡序列", CurrentSequenceName);
				instance.Info((ELogModule)90, (ELogAuthor)10, "异步加载暂停关卡序列", (ReadOnlySpan<(string, object)>)buffer);
				value.TryStop();
			}
		}
	}

	public void ResumeSequence()
	{
		if (!IsValid() || CurrentSequenceName == null)
		{
			return;
		}
		ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(CurrentSequenceName);
		if (levelSequenceActor != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			ref(string, object) reference = ref buffer[0];
			UUIItem? uiItem = UiItem;
			reference = ("停止节点", (uiItem != null) ? uiItem.GetDisplayName() : null);
			buffer[1] = ("关卡序列", CurrentSequenceName);
			instance.Info((ELogModule)90, (ELogAuthor)10, "恢复关卡序列动画", (ReadOnlySpan<(string, object)>)buffer);
			ULevelSequencePlayer sequencePlayer = levelSequenceActor.SequencePlayer;
			if (sequencePlayer != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer).Play();
			}
		}
		else
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			ref(string, object) reference2 = ref buffer2[0];
			UUIItem? uiItem2 = UiItem;
			reference2 = ("停止节点", (uiItem2 != null) ? uiItem2.GetDisplayName() : null);
			buffer2[1] = ("关卡序列", CurrentSequenceName);
			instance2.Info((ELogModule)90, (ELogAuthor)10, "异步恢复关卡序列动画", (ReadOnlySpan<(string, object)>)buffer2);
			if (PlayContextMap.TryGetValue(CurrentSequenceName, out USequencePlayContext value))
			{
				value.ExecutePlay();
			}
		}
	}

	public void Clear()
	{
		_ = UiItem;
		foreach (USequencePlayContext value in PlayContextMap.Values)
		{
			((FScriptDelegate)value.OnStop).Unbind();
		}
		foreach (string item in new List<string>(PlayingSequenceNameMap.Keys))
		{
			OnSequenceStop(item);
		}
		PlayContextMap.Clear();
		PlayingSequenceNameMap.Clear();
		PlayingInstances.Remove(this);
		AUIBaseActor? uiBaseActor = UiBaseActor;
		if (uiBaseActor != null)
		{
			uiBaseActor.ClearAllSequence();
		}
		AUIBaseActor? uiBaseActor2 = UiBaseActor;
		if (uiBaseActor2 != null)
		{
			uiBaseActor2.OnPreDestroyed.Remove((Action<AActor>)AutoDestroy);
		}
		UiBaseActor = null;
		UiItem = null;
	}

	public void StopPlayingSequence(bool needEvent = false, bool toLastFrame = true)
	{
		foreach (string item in new List<string>(PlayingSequenceNameMap.Keys))
		{
			StopSequenceByKey(item, needEvent, toLastFrame);
		}
	}

	public bool IsPlayingSequence(string sequenceName)
	{
		return PlayingSequenceNameMap.ContainsKey(sequenceName);
	}

	public void EndSequenceLastFrame(string sequenceName)
	{
		if (!IsValid())
		{
			return;
		}
		AUIBaseActor? uiBaseActor = UiBaseActor;
		UUIItem val = ((uiBaseActor != null) ? uiBaseActor.GetUIItem() : null);
		if (val != null && val.LevelSequences.Contains(sequenceName))
		{
			ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(sequenceName);
			if (levelSequenceActor != null)
			{
				AUIBaseActor? uiBaseActor2 = UiBaseActor;
				FFrameTime time = ((UMovieSceneSequencePlayer)levelSequenceActor.SequencePlayer).GetDuration().Time;
				uiBaseActor2.SequenceJumpToSecondByKey(sequenceName, ref time);
			}
		}
	}

	public bool CheckSeqActorIsSeqPlaying(string sequenceName)
	{
		ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(sequenceName);
		if (levelSequenceActor != null && ((UnrealObject)levelSequenceActor).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = levelSequenceActor.SequencePlayer;
			if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid() && ((UMovieSceneSequencePlayer)sequencePlayer).IsPlaying())
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckSeqActorIsUnStopped(string sequenceName)
	{
		ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(sequenceName);
		if (levelSequenceActor != null && ((UnrealObject)levelSequenceActor).IsValid())
		{
			ULevelSequencePlayer sequencePlayer = levelSequenceActor.SequencePlayer;
			if (sequencePlayer != null && ((UnrealObject)sequencePlayer).IsValid() && !((UMovieSceneSequencePlayer)sequencePlayer).IsStopped())
			{
				return true;
			}
		}
		return false;
	}

	public void PlayOrReplaySequenceByName(string sequenceName, bool blockClick = false, float? playRate = null)
	{
		if (CheckSeqActorIsSeqPlaying(sequenceName))
		{
			ReplaySequenceByKey(sequenceName);
		}
		else
		{
			PlaySequencePurely(sequenceName, blockClick, playReverse: false, null, playRate);
		}
	}

	public void PlayLevelSequenceByName(string sequenceName, bool blockClick = false, float? playRate = null, bool bJumpToLastFrame = false)
	{
		PlaySequencePurely(sequenceName, blockClick, playReverse: false, null, playRate, bJumpToLastFrame);
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__32))]
	public UniTask PlaySequenceAsync(string sequenceName, CustomPromise<bool>? stopPromise, bool blockClick = false, bool playReverse = false, float? playRate = null, bool bJumpToLastFrame = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.stopPromise = stopPromise;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj.bJumpToLastFrame = bJumpToLastFrame;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlaySequencePurely(string sequenceName, bool blockClick = false, bool playReverse = false, CustomPromise<bool>? stopPromise = null, float? playRate = null, bool bJumpToLastFrame = false)
	{
		if (!IsValid())
		{
			stopPromise?.SetResult(false);
			return;
		}
		USequencePlayContext sequencePlayContext = GetSequencePlayContext(sequenceName);
		string tag = $"{UiItem.GetDisplayName()}_{((UnrealUObject)UiItem).ObjectIndex}";
		CurrentSequenceName = sequenceName;
		SequenceData value = new SequenceData(sequenceName, blockClick, tag, stopPromise);
		PlayingSequenceNameMap[sequenceName] = value;
		PlayingInstances.Add(this);
		if (Banned)
		{
			OnSequenceStart(sequenceName);
			OnSequenceStop(sequenceName);
		}
		else if (sequencePlayContext != null)
		{
			sequencePlayContext.bReverse = playReverse;
			if (playRate.HasValue)
			{
				sequencePlayContext.PlayInfo.PlaySetting.PlayRate = playRate.Value;
			}
			sequencePlayContext.bJumpToLastFrame = bJumpToLastFrame;
			sequencePlayContext.ExecutePlay();
			OnSequenceStart(sequenceName);
		}
		else
		{
			OnSequenceStop(sequenceName);
		}
	}

	public USequencePlayContext? GetSequencePlayContext(string sequenceName)
	{
		if (!IsValid())
		{
			return null;
		}
		if (!PlayContextMap.TryGetValue(sequenceName, out USequencePlayContext value))
		{
			value = UiBaseActor.GetSequencePlayContextOfKey(sequenceName);
			if (value == null)
			{
				return null;
			}
			value.bIsAsync = false;
			value.OnStop.Bind((Action)(() =>
			{
				OnSequenceStop(sequenceName);
			}));
			PlayContextMap[sequenceName] = value;
		}
		return value;
	}

	public CustomPromise<bool>? GetCurrentStopPromise(string sequenceName)
	{
		if (PlayingSequenceNameMap.TryGetValue(sequenceName, out SequenceData value))
		{
			return value.StopPromise;
		}
		return null;
	}

	private void OnSequenceStart(string sequenceName)
	{
		PlayingSequenceNameMap.TryGetValue(sequenceName, out SequenceData value);
		if (value != null && value.IsBlock)
		{
			UiLayer.Instance.SetShowMaskLayer(value.Tag, show: true);
		}
		if (OnSequenceStartEvent != null)
		{
			TSequenceStartEvent[] onSequenceStartEvent = OnSequenceStartEvent;
			for (int i = 0; i < onSequenceStartEvent.Length; i++)
			{
				onSequenceStartEvent[i](sequenceName);
			}
		}
	}

	private void OnSequenceStop(string sequenceName)
	{
		PlayingSequenceNameMap.TryGetValue(sequenceName, out SequenceData value);
		bool flag = true;
		if (value != null)
		{
			if (value.IsBlock)
			{
				UiLayer.Instance.SetShowMaskLayer(value.Tag, show: false);
			}
			flag = value.NeedFinishEvent;
			value.NeedFinishEvent = true;
			PlayingSequenceNameMap.Remove(sequenceName);
		}
		if (CurrentSequenceName == sequenceName)
		{
			CurrentSequenceName = null;
		}
		if (flag && OnSequenceEndEvent != null)
		{
			TSequenceEndEvent[] onSequenceEndEvent = OnSequenceEndEvent;
			for (int i = 0; i < onSequenceEndEvent.Length; i++)
			{
				onSequenceEndEvent[i](sequenceName);
			}
		}
		if (PlayingSequenceNameMap.Count == 0)
		{
			PlayingInstances.Remove(this);
		}
		if (value?.StopPromise != null)
		{
			value.StopPromise.SetResult(true);
			value.StopPromise = null;
		}
	}

	private ALevelSequenceActor? GetLevelSequenceActor(string sequenceName)
	{
		if (UiBaseActor != null)
		{
			return UiBaseActor.GetSequencePlayerByKey(sequenceName);
		}
		return null;
	}

	public void SetActorTag(string sequenceName, FName tag, AActor actor)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(sequenceName);
		if (levelSequenceActor != null)
		{
			levelSequenceActor.AddBindingByTag(tag, actor, false, false);
		}
	}

	public void SetRelativeTransform(string sequenceName, FTransformDouble transform)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ALevelSequenceActor levelSequenceActor = GetLevelSequenceActor(sequenceName);
		if (levelSequenceActor != null)
		{
			levelSequenceActor.bOverrideInstanceData = true;
			UObject defaultInstanceData = levelSequenceActor.DefaultInstanceData;
			UObject obj = ((defaultInstanceData is UDefaultLevelSequenceInstanceData) ? defaultInstanceData : null);
			FTransform transformOrigin = UKismetMathLibrary.Conv_TransformDoubleToTransform(transform);
			((UDefaultLevelSequenceInstanceData)obj).TransformOrigin = transformOrigin;
		}
	}

	public bool IsValid()
	{
		AUIBaseActor? uiBaseActor = UiBaseActor;
		if (uiBaseActor == null)
		{
			return false;
		}
		return ((UnrealObject)uiBaseActor).IsValid();
	}

	public static void SetBanned(bool value)
	{
		Log.Instance.Info((ELogModule)90, (ELogAuthor)16, "[LevelSequencePlayer.SetBanned] 设置禁用动画", new ReadOnlySpan<(string, object)>(("value", (object)value.ToString())));
		if (value)
		{
			Banned = true;
			foreach (LevelSequencePlayer playingInstance in PlayingInstances)
			{
				if (!playingInstance.IsValid())
				{
					PlayingInstances.Remove(playingInstance);
				}
				else
				{
					playingInstance.StopCurrentSequence(needEvent: true);
				}
			}
		}
		else
		{
			Banned = false;
		}
		EventSystem.Instance.Emit(EEventName.LevelSequencePlayerBandStateChange, value);
	}

	public static void CreateStaticDefaultValue()
	{
		_playingInstances = new HashSet<LevelSequencePlayer>();
	}

	public static void ResetStaticDefaultValue()
	{
		Banned = false;
		PlayingInstances.Clear();
		_playingInstances = null;
	}

	public static bool GetBanned()
	{
		return Banned;
	}
}
