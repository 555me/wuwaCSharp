using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiBehaviorLevelSequence : IUiBehavior
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAsync_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiBehaviorLevelSequence _003C_003E4__this;

		public string sequenceName;

		public CustomPromise<bool> stopPromise;

		public bool blockClick;

		public bool playReverse;

		public float? playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiBehaviorLevelSequence uiBehaviorLevelSequence = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				uiBehaviorLevelSequence.CurrentPlayingSequenceName = sequenceName.ToString();
				if (uiBehaviorLevelSequence.UiSequencePlayer != null)
				{
					UniTask val2 = uiBehaviorLevelSequence.UiSequencePlayer.PlaySequenceAsync(sequenceName, stopPromise, blockClick, playReverse, playRate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsync_003Ed__37>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlaySequenceAsyncNoStopRunning_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiBehaviorLevelSequence _003C_003E4__this;

		public string sequenceName;

		public CustomPromise<bool> stopPromise;

		public bool blockClick;

		public bool playReverse;

		public float? playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiBehaviorLevelSequence uiBehaviorLevelSequence = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				uiBehaviorLevelSequence.CurrentPlayingSequenceName = sequenceName.ToString();
				if (uiBehaviorLevelSequence.UiSequencePlayer != null)
				{
					UniTask val2 = uiBehaviorLevelSequence.UiSequencePlayer.PlaySequenceAsyncNoStopRunning(sequenceName, stopPromise, blockClick, playReverse, playRate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsyncNoStopRunning_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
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

	private UiSequencePlayer? UiSequencePlayer;

	private string StartSequenceNameInternal = "Start";

	private string CloseSequenceNameInternal = "Close";

	private string ShowSequenceNameInternal = "ShowView";

	private string HideSequenceNameInternal = "HideView";

	private readonly Dictionary<string, HashSet<Action<string>>> EndEventMap = new Dictionary<string, HashSet<Action<string>>>();

	private readonly Dictionary<string, HashSet<Action<string>>> StartEventMap = new Dictionary<string, HashSet<Action<string>>>();

	private string CurrentPlayingSequenceName = "";

	private readonly UiPanelBase Owner;

	public string StartSequenceName
	{
		get
		{
			return StartSequenceNameInternal;
		}
		set
		{
			StartSequenceNameInternal = value;
		}
	}

	public string CloseSequenceName
	{
		get
		{
			return CloseSequenceNameInternal;
		}
		set
		{
			CloseSequenceNameInternal = value;
		}
	}

	public string ShowSequenceName
	{
		get
		{
			return ShowSequenceNameInternal;
		}
		set
		{
			ShowSequenceNameInternal = value;
		}
	}

	public string HideSequenceName
	{
		get
		{
			return HideSequenceNameInternal;
		}
		set
		{
			HideSequenceNameInternal = value;
		}
	}

	public string CurrentSequenceName => CurrentPlayingSequenceName;

	public UiBehaviorLevelSequence(UiPanelBase owner)
	{
		Owner = owner;
	}

	public UniTask OnUiCreateAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void OnUiStart()
	{
		UiSequencePlayer = new UiSequencePlayer(Owner.GetRootItem());
		UiSequencePlayer.BindOnStartSequenceEvent(OnSequenceStart);
		UiSequencePlayer.BindOnEndSequenceEvent(OnSequenceEnd);
	}

	private void OnSequenceStart(string sequenceName)
	{
		if (!StartEventMap.TryGetValue(sequenceName, out HashSet<Action<string>> value))
		{
			return;
		}
		foreach (Action<string> item in value)
		{
			item?.Invoke(sequenceName);
		}
	}

	private void OnSequenceEnd(string sequenceName)
	{
		if (!EndEventMap.TryGetValue(sequenceName, out HashSet<Action<string>> value))
		{
			return;
		}
		foreach (Action<string> item in value)
		{
			item?.Invoke(sequenceName);
		}
	}

	public bool IsInSequence()
	{
		return UiSequencePlayer.IsInSequence();
	}

	public bool HasSequenceNameInPlaying(string sequenceName)
	{
		return UiSequencePlayer?.IsSequenceInPlaying(sequenceName) ?? false;
	}

	public void SetSequenceName(UiViewData viewData)
	{
		if (viewData != null)
		{
			StartSequenceNameInternal = viewData.StartSequenceName ?? "Start";
			CloseSequenceNameInternal = viewData.CloseSequenceName ?? "Close";
		}
	}

	public void AddSequenceFinishEvent(string sequenceName, Action<string> finishEvent, bool clear = false)
	{
		if (!EndEventMap.TryGetValue(sequenceName, out HashSet<Action<string>> value))
		{
			value = new HashSet<Action<string>>();
			EndEventMap[sequenceName] = value;
		}
		else if (clear)
		{
			value.Clear();
		}
		if (value.Contains(finishEvent))
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)3, "SequenceFinishEvent重复添加。", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			value.Add(finishEvent);
		}
	}

	public void RemoveSequenceFinishEvent(string sequenceName, Action<string> finishEvent)
	{
		if (EndEventMap != null && finishEvent != null && EndEventMap.TryGetValue(sequenceName, out HashSet<Action<string>> value) && value.Contains(finishEvent))
		{
			value.Remove(finishEvent);
		}
	}

	public void AddSequenceStartEvent(string name, Action<string> eventAction)
	{
		if (!StartEventMap.TryGetValue(name, out HashSet<Action<string>> value))
		{
			value = new HashSet<Action<string>>();
			StartEventMap[name] = value;
		}
		if (value.Contains(eventAction))
		{
			Log.Instance.Error((ELogModule)17, (ELogAuthor)28, "AddSequenceStartEvent重复添加。", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			value.Add(eventAction);
		}
	}

	public void StopSequenceByKey(string sequenceName, bool needEvent = false, bool toLastFrame = false)
	{
		UiSequencePlayer?.StopSequenceByKey(sequenceName, needEvent, toLastFrame);
	}

	public void SequencePlayReverseByKey(string sequenceName, bool block)
	{
		UiSequencePlayer?.PlaySequencePurely(sequenceName, block, isReverse: true);
	}

	public void PlaySequence(string sequenceName, bool blockClick = false, float? playRate = null)
	{
		CurrentPlayingSequenceName = sequenceName.ToString();
		UiSequencePlayer.PlaySequence(sequenceName, blockClick, playRate);
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__37))]
	public UniTask PlaySequenceAsync(string sequenceName, CustomPromise<bool> stopPromise, bool blockClick = false, bool playReverse = false, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.stopPromise = stopPromise;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsyncNoStopRunning_003Ed__38))]
	public UniTask PlaySequenceAsyncNoStopRunning(string sequenceName, CustomPromise<bool> stopPromise, bool blockClick = false, bool playReverse = false, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsyncNoStopRunning_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.stopPromise = stopPromise;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsyncNoStopRunning_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlaySequencePurely(string sequenceName, bool blockClick = false, bool isReverse = false)
	{
		CurrentPlayingSequenceName = sequenceName.ToString();
		UiSequencePlayer?.PlaySequencePurely(sequenceName.ToString(), blockClick, isReverse);
	}

	public void PlayOrReplaySequenceByName(string sequenceName, bool blockClick = false, float? playRate = null)
	{
		UiSequencePlayer?.PlayOrReplaySequenceByName(sequenceName, blockClick, playRate);
	}

	public void PauseSequence()
	{
		UiSequencePlayer.PauseSequence();
	}

	public void ResumeSequence()
	{
		UiSequencePlayer.ResumeSequence();
	}

	public void StopPrevSequence(bool needEvent, bool toLastFrame = false)
	{
		if (IsInSequence())
		{
			UiSequencePlayer.StopCurrentSequenceByName(CurrentPlayingSequenceName, needEvent, toLastFrame);
		}
	}

	public void ReplaySequence(string sequenceName)
	{
		if (IsInSequence())
		{
			UiSequencePlayer.ReplaySequence(sequenceName);
		}
	}

	public void ChangePlaybackDirection(string sequenceName)
	{
		if (HasSequenceNameInPlaying(sequenceName))
		{
			UiSequencePlayer.ChangePlaybackDirection(sequenceName);
		}
	}

	public void SetActorTag(string sequenceName, FName tag, AActor actor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UiSequencePlayer.SetActorTag(sequenceName, tag, actor);
	}

	public void SetRelativeTransform(string sequenceName, FTransformDouble transform)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UiSequencePlayer.SetRelativeTransform(sequenceName, transform);
	}

	public void OnDestroy()
	{
		if (UiSequencePlayer != null)
		{
			UiSequencePlayer.Clear();
			UiSequencePlayer = null;
		}
		EndEventMap.Clear();
		StartEventMap.Clear();
	}

	public void OnUiShow()
	{
	}

	public void OnUiHide()
	{
	}
}
