using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Ui;

public class UiSequencePlayer
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLitePlayAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiSequencePlayer _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		public bool playReverse;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSequencePlayer uiSequencePlayer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				if (uiSequencePlayer.LitePlayingSequenceName != null)
				{
					result = false;
				}
				else
				{
					CustomPromise<bool> val2 = new CustomPromise<bool>();
					if (uiSequencePlayer.LevelSequencePlayer != null)
					{
						uiSequencePlayer.LitePlayingSequenceName = sequenceName;
						uiSequencePlayer.LitePlayingPromise = val2;
						uiSequencePlayer.LevelSequencePlayer.PlaySequencePurely(sequenceName.ToString(), blockClick, playReverse, val2);
						val = val2.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLitePlayAsync_003Ed__35>(ref val, ref this);
							return;
						}
						goto IL_00cd;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_00cd:
				bool result2 = val.GetResult();
				uiSequencePlayer.LitePlayingSequenceName = null;
				uiSequencePlayer.LitePlayingPromise = null;
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLiteReplayAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiSequencePlayer _003C_003E4__this;

		public string sequenceName;

		public bool blockClick;

		public bool playReverse;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSequencePlayer uiSequencePlayer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a7;
				}
				if (num != 1)
				{
					if (uiSequencePlayer.LitePlayingSequenceName != null && uiSequencePlayer.LitePlayingPromise != null)
					{
						uiSequencePlayer.LevelSequencePlayer?.SequenceJumpToStartWhenPlaying(uiSequencePlayer.LitePlayingSequenceName.ToString());
						val = uiSequencePlayer.LitePlayingPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLiteReplayAsync_003Ed__36>(ref val, ref this);
							return;
						}
						goto IL_00a7;
					}
					val = uiSequencePlayer.LitePlayAsync(sequenceName, blockClick, playReverse).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLiteReplayAsync_003Ed__36>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
				goto end_IL_000e;
				IL_00a7:
				bool result2 = val.GetResult();
				uiSequencePlayer.LitePlayingSequenceName = null;
				uiSequencePlayer.LitePlayingPromise = null;
				result = result2;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CLiteWaitFor_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiSequencePlayer _003C_003E4__this;

		public string sequenceName;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSequencePlayer uiSequencePlayer = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0096;
				}
				if (uiSequencePlayer.LevelSequencePlayer == null)
				{
					result = false;
				}
				else
				{
					CustomPromise<bool> currentStopPromise = uiSequencePlayer.LevelSequencePlayer.GetCurrentStopPromise(sequenceName.ToString());
					if (currentStopPromise != null)
					{
						val = currentStopPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLiteWaitFor_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_0096;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0096:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CPlaySequenceAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSequencePlayer _003C_003E4__this;

		public string sequenceName;

		public CustomPromise<bool> stopPromise;

		public bool blockClick;

		public bool playReverse;

		public float? playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSequencePlayer uiSequencePlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b3;
				}
				uiSequencePlayer.RemoveCurrentRunningSequence();
				uiSequencePlayer.AddItemToSequenceMap(sequenceName.ToString());
				if (uiSequencePlayer.LevelSequencePlayer != null)
				{
					UniTask val2 = uiSequencePlayer.LevelSequencePlayer.PlaySequenceAsync(sequenceName.ToString(), stopPromise, blockClick, playReverse, playRate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsync_003Ed__20>(ref val, ref this);
						return;
					}
					goto IL_00b3;
				}
				goto end_IL_000e;
				IL_00b3:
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
	private struct _003CPlaySequenceAsyncNoStopRunning_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiSequencePlayer _003C_003E4__this;

		public string sequenceName;

		public CustomPromise<bool> stopPromise;

		public bool blockClick;

		public bool playReverse;

		public float? playRate;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiSequencePlayer uiSequencePlayer = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0099;
				}
				if (uiSequencePlayer.LevelSequencePlayer != null)
				{
					UniTask val2 = uiSequencePlayer.LevelSequencePlayer.PlaySequenceAsync(sequenceName.ToString(), stopPromise, blockClick, playReverse, playRate);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySequenceAsyncNoStopRunning_003Ed__21>(ref val, ref this);
						return;
					}
					goto IL_0099;
				}
				goto end_IL_000e;
				IL_0099:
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

	private readonly Dictionary<string, ESequenceState> CurrentSequenceStateMap = new Dictionary<string, ESequenceState>();

	private LevelSequencePlayer? LevelSequencePlayer;

	private List<Action<string>>? OnSequenceEndEvent;

	private List<Action<string>>? OnSequenceStartEvent;

	private string? LitePlayingSequenceName;

	private CustomPromise<bool>? LitePlayingPromise;

	public UiSequencePlayer(UUIItem item)
	{
		LevelSequencePlayer = new LevelSequencePlayer(item);
		LevelSequencePlayer.BindSequenceCloseEvent(FinishSequenceEvent);
		LevelSequencePlayer.BindSequenceStartEvent(PlaySequenceStartEvent);
	}

	private void ClearSequenceMapValue(string? key)
	{
		if (key != null)
		{
			CurrentSequenceStateMap.Remove(key);
		}
	}

	private void AddItemToSequenceMap(string key)
	{
		CurrentSequenceStateMap[key] = ESequenceState.Start;
	}

	public void BindOnEndSequenceEvent(Action<string> sequencePlayCloseEvent)
	{
		if (OnSequenceEndEvent == null)
		{
			OnSequenceEndEvent = new List<Action<string>>();
		}
		OnSequenceEndEvent.Add(sequencePlayCloseEvent);
	}

	public void BindOnStartSequenceEvent(Action<string> sequenceStartEvent)
	{
		if (OnSequenceStartEvent == null)
		{
			OnSequenceStartEvent = new List<Action<string>>();
		}
		OnSequenceStartEvent.Add(sequenceStartEvent);
	}

	public bool IsInSequence()
	{
		bool result = false;
		string[] array = new string[CurrentSequenceStateMap.Count];
		CurrentSequenceStateMap.Keys.CopyTo(array, 0);
		int num = array.Length;
		for (int i = 0; i < num; i++)
		{
			if (CurrentSequenceStateMap[array[i]] != ESequenceState.End)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public bool IsSequenceInPlaying(string sequenceName)
	{
		if (CurrentSequenceStateMap.ContainsKey(sequenceName))
		{
			return CurrentSequenceStateMap[sequenceName] == ESequenceState.Playing;
		}
		return false;
	}

	public bool IsSequenceFinish(string sequenceName)
	{
		if (CurrentSequenceStateMap.ContainsKey(sequenceName))
		{
			return CurrentSequenceStateMap[sequenceName] == ESequenceState.End;
		}
		return true;
	}

	public bool IsStartSequenceFinish(string sequenceName)
	{
		if (CurrentSequenceStateMap.TryGetValue(sequenceName, out var value))
		{
			return value > ESequenceState.Start;
		}
		return true;
	}

	public string? GetCurrentSequence()
	{
		return LevelSequencePlayer?.GetCurrentSequence();
	}

	private void FinishSequenceEvent(string sequenceName)
	{
		CurrentSequenceStateMap[sequenceName] = ESequenceState.End;
		if (OnSequenceEndEvent == null)
		{
			return;
		}
		foreach (Action<string> item in OnSequenceEndEvent)
		{
			item(sequenceName);
		}
	}

	private void PlaySequenceStartEvent(string sequenceName)
	{
		CurrentSequenceStateMap[sequenceName] = ESequenceState.Playing;
		if (OnSequenceStartEvent == null)
		{
			return;
		}
		foreach (Action<string> item in OnSequenceStartEvent)
		{
			item(sequenceName);
		}
	}

	public void PlaySequencePurely(string sequenceName, bool blockClick = false, bool isReverse = false)
	{
		LevelSequencePlayer.PlaySequencePurely(sequenceName, blockClick, isReverse);
	}

	public void StopPrevSequence(bool needEvent, bool toLastFrame = false)
	{
		string currentSequence = LevelSequencePlayer.GetCurrentSequence();
		LevelSequencePlayer.StopCurrentSequence(needEvent, toLastFrame);
		ClearSequenceMapValue(currentSequence);
	}

	public void StopCurrentSequenceByName(string sequenceName, bool needEvent, bool toLastFrame = false)
	{
		string currentSequence = LevelSequencePlayer.GetCurrentSequence();
		if (currentSequence == sequenceName)
		{
			LevelSequencePlayer.StopCurrentSequence(needEvent, toLastFrame);
			ClearSequenceMapValue(currentSequence);
		}
	}

	public void PlaySequence(string sequenceName, bool blockClick = false, float? playRate = null)
	{
		RemoveCurrentRunningSequence();
		AddItemToSequenceMap(sequenceName.ToString());
		LevelSequencePlayer.PlayLevelSequenceByName(sequenceName.ToString(), blockClick, playRate);
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsync_003Ed__20))]
	public UniTask PlaySequenceAsync(string sequenceName, CustomPromise<bool> stopPromise, bool blockClick = false, bool playReverse = false, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.stopPromise = stopPromise;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlaySequenceAsyncNoStopRunning_003Ed__21))]
	public UniTask PlaySequenceAsyncNoStopRunning(string sequenceName, CustomPromise<bool> stopPromise, bool blockClick = false, bool playReverse = false, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySequenceAsyncNoStopRunning_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.stopPromise = stopPromise;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySequenceAsyncNoStopRunning_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ReplaySequence(string sequenceName)
	{
		LevelSequencePlayer?.ReplaySequenceByKey(sequenceName);
	}

	public void PlayOrReplaySequenceByName(string sequenceName, bool blockClick = false, float? playRate = null)
	{
		LevelSequencePlayer?.PlayOrReplaySequenceByName(sequenceName, blockClick, playRate);
	}

	private void RemoveCurrentRunningSequence()
	{
		if (IsInSequence())
		{
			string[] array = new string[CurrentSequenceStateMap.Count];
			CurrentSequenceStateMap.Keys.CopyTo(array, 0);
			string key = array[0];
			ClearSequenceMapValue(key);
		}
	}

	public void StopSequenceByKey(string sequenceName, bool needEvent = false, bool toLastFrame = false)
	{
		LevelSequencePlayer.StopSequenceByKey(sequenceName, needEvent, toLastFrame);
	}

	public void SequencePlayReverseByKey(string sequenceName, bool block)
	{
		LevelSequencePlayer.PlaySequencePurely(sequenceName, block, playReverse: true);
	}

	public void PauseSequence()
	{
		LevelSequencePlayer.PauseSequence();
	}

	public void ResumeSequence()
	{
		LevelSequencePlayer.ResumeSequence();
	}

	public void ChangePlaybackDirection(string sequenceName)
	{
		LevelSequencePlayer.ChangePlaybackDirection(sequenceName);
	}

	public void SetActorTag(string sequenceName, FName tag, AActor actor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer.SetActorTag(sequenceName, tag, actor);
	}

	public void SetRelativeTransform(string sequenceName, FTransformDouble transform)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer.SetRelativeTransform(sequenceName, transform);
	}

	public void Clear()
	{
		LevelSequencePlayer.Clear();
		LevelSequencePlayer = null;
	}

	[AsyncStateMachine(typeof(_003CLitePlayAsync_003Ed__35))]
	public UniTask<bool> LitePlayAsync(string sequenceName, bool blockClick = false, bool playReverse = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLitePlayAsync_003Ed__35 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLitePlayAsync_003Ed__35>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLiteReplayAsync_003Ed__36))]
	public UniTask<bool> LiteReplayAsync(string sequenceName, bool blockClick = false, bool playReverse = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLiteReplayAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.blockClick = blockClick;
		obj.playReverse = playReverse;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLiteReplayAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void LiteStop()
	{
		if (LevelSequencePlayer != null && LitePlayingSequenceName != null && LitePlayingPromise != null)
		{
			LevelSequencePlayer.StopSequenceByKey(LitePlayingSequenceName.ToString());
		}
		LitePlayingSequenceName = null;
		LitePlayingPromise = null;
	}

	public void LiteExit()
	{
		LiteStop();
		Clear();
	}

	public void LiteJumpToEnd(string sequenceName)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if (LevelSequencePlayer != null)
		{
			LitePlayAsync(sequenceName, blockClick: true);
			LevelSequencePlayer.EndSequenceLastFrame(sequenceName.ToString());
			LiteStop();
		}
	}

	[AsyncStateMachine(typeof(_003CLiteWaitFor_003Ed__40))]
	public UniTask<bool> LiteWaitFor(string sequenceName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CLiteWaitFor_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLiteWaitFor_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
