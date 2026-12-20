using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameTrialMissionPanel : UiPanelBase
{
	private enum EComponents
	{
		MissionText,
		UnusedProgressText
	}

	private enum ETrialPresentationState
	{
		None,
		ShowingTask,
		AwaitingMark,
		AwaitingNextTask,
		AllStarsActive
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteTaskAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameTrialMissionPanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTrialMissionPanel diceGameTrialMissionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					UniTask val = diceGameTrialMissionPanel.PlayTrackedAnimAsync("Complete", cancellationToken, value);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCompleteTaskAsync_003Ed__21>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				diceGameTrialMissionPanel.State = ETrialPresentationState.AwaitingMark;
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
	private struct _003CFinishCompletedTaskAsync_003Ed__22 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameTrialMissionPanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		public bool allStarsActive;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTrialMissionPanel diceGameTrialMissionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					UniTask val = diceGameTrialMissionPanel.PlayTrackedAnimAsync("Close", cancellationToken, value);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFinishCompletedTaskAsync_003Ed__22>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				diceGameTrialMissionPanel.SetUiActive(visibility: false);
				diceGameTrialMissionPanel.State = (allStarsActive ? ETrialPresentationState.AllStarsActive : ETrialPresentationState.AwaitingNextTask);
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
	private struct _003CPlayMissionAnimAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameTrialMissionPanel _003C_003E4__this;

		public string sequenceName;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTrialMissionPanel diceGameTrialMissionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					UniTask val = UniTaskExtensions.AttachExternalCancellation(diceGameTrialMissionPanel.AnimPlayer.PlaySequenceAsync(sequenceName, new CustomPromise<bool>(), blockClick: false, playReverse: false, value), cancellationToken);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayMissionAnimAsync_003Ed__25>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
				cancellationToken.ThrowIfCancellationRequested();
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
	private struct _003CPlayTrackedAnimAsync_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public CancellationToken cancellationToken;

		public DiceGameTrialMissionPanel _003C_003E4__this;

		public string sequenceName;

		private CancellationTokenSource _003CanimationCancellation_003E5__2;

		private CancellationToken _003CanimationToken_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTrialMissionPanel diceGameTrialMissionPanel = _003C_003E4__this;
			try
			{
				float value = default;
				if (num != 0)
				{
					value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					_003CanimationCancellation_003E5__2 = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
				}
				try
				{
					if (num != 0)
					{
						diceGameTrialMissionPanel.AnimationCancellation = _003CanimationCancellation_003E5__2;
						_003CanimationToken_003E5__3 = _003CanimationCancellation_003E5__2.Token;
					}
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							_003CanimationToken_003E5__3.ThrowIfCancellationRequested();
							UniTask val = diceGameTrialMissionPanel.PlayMissionAnimAsync(sequenceName, _003CanimationToken_003E5__3, value);
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayTrackedAnimAsync_003Ed__23>(ref val2, ref this);
								return;
							}
						}
						else
						{
							val2 = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						val2.GetResult();
					}
					finally
					{
						if (num < 0 && diceGameTrialMissionPanel.AnimationCancellation == _003CanimationCancellation_003E5__2)
						{
							if (_003CanimationToken_003E5__3.IsCancellationRequested)
							{
								diceGameTrialMissionPanel.AnimPlayer.StopCurrentSequence();
							}
							diceGameTrialMissionPanel.AnimationCancellation = null;
						}
					}
				}
				finally
				{
					if (num < 0 && _003CanimationCancellation_003E5__2 != null)
					{
						((IDisposable)_003CanimationCancellation_003E5__2).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CanimationCancellation_003E5__2 = null;
				_003CanimationToken_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CanimationCancellation_003E5__2 = null;
			_003CanimationToken_003E5__3 = default;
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
	private struct _003CShowTaskAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public float? playRate;

		public DiceGameBadgeTrialTaskInfo task;

		public DiceGameTrialMissionPanel _003C_003E4__this;

		public CancellationToken cancellationToken;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameTrialMissionPanel diceGameTrialMissionPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					float value = playRate ?? DiceGameMatchModel.Instance.PlaybackSpeed;
					DiceGameTrialTask value2 = DiceGameConfig.Instance.GetTrialTask(task.TaskId).Value;
					diceGameTrialMissionPanel.RefreshMissionText(value2.Dic, task);
					diceGameTrialMissionPanel.DisplayedTaskId = task.TaskId;
					diceGameTrialMissionPanel.State = ETrialPresentationState.ShowingTask;
					diceGameTrialMissionPanel.SetUiActive(visibility: true);
					UniTask val = diceGameTrialMissionPanel.PlayTrackedAnimAsync("Start", cancellationToken, value);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTaskAsync_003Ed__20>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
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

	private LevelSequencePlayer AnimPlayer;

	private CancellationTokenSource? AnimationCancellation;

	private ETrialPresentationState State;

	internal int DisplayedTaskId { get; private set; }

	internal bool HasDisplayedTask => State == ETrialPresentationState.ShowingTask;

	internal bool IsAwaitingMark => State == ETrialPresentationState.AwaitingMark;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		((UUIItem)GetText(1)).SetUIActive(false);
		AnimPlayer = new LevelSequencePlayer(RootItem);
	}

	internal UUIItem? GetMissionStar()
	{
		return DiceGameUtil.FindUIItem(RootItem, "SprStar");
	}

	internal void Restore(DiceGameBadgeTrialTaskInfo task)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Reset();
		DiceGameTrialTask value = DiceGameConfig.Instance.GetTrialTask(task.TaskId).Value;
		DisplayedTaskId = task.TaskId;
		State = ETrialPresentationState.ShowingTask;
		RefreshMissionText(value.Dic, task);
		SetUiActive(visibility: true);
		AnimPlayer.PlayLevelSequenceByName("Start", blockClick: false, null, bJumpToLastFrame: true);
	}

	internal bool ShouldComplete(DiceGameBadgeTrialTaskInfo task)
	{
		if (HasDisplayedTask)
		{
			if (DisplayedTaskId == task.TaskId)
			{
				if (task.Total > 0)
				{
					return task.Cur >= task.Total;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	internal bool CanShowTask(DiceGameBadgeTrialTaskInfo task)
	{
		if (State != ETrialPresentationState.None)
		{
			if (State == ETrialPresentationState.AwaitingNextTask)
			{
				return DisplayedTaskId != task.TaskId;
			}
			return false;
		}
		return true;
	}

	internal void RefreshProgress(DiceGameBadgeTrialTaskInfo task)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		DiceGameTrialTask value = DiceGameConfig.Instance.GetTrialTask(task.TaskId).Value;
		RefreshMissionText(value.Dic, task);
	}

	[AsyncStateMachine(typeof(_003CShowTaskAsync_003Ed__20))]
	internal UniTask ShowTaskAsync(DiceGameBadgeTrialTaskInfo task, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTaskAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTaskAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCompleteTaskAsync_003Ed__21))]
	internal UniTask CompleteTaskAsync(CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteTaskAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteTaskAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFinishCompletedTaskAsync_003Ed__22))]
	internal UniTask FinishCompletedTaskAsync(bool allStarsActive, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishCompletedTaskAsync_003Ed__22 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.allStarsActive = allStarsActive;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishCompletedTaskAsync_003Ed__22>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayTrackedAnimAsync_003Ed__23))]
	private UniTask PlayTrackedAnimAsync(string sequenceName, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayTrackedAnimAsync_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayTrackedAnimAsync_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RefreshMissionText(string textKey, DiceGameBadgeTrialTaskInfo task)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), textKey, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { task.Cur, task.Total }));
	}

	[AsyncStateMachine(typeof(_003CPlayMissionAnimAsync_003Ed__25))]
	private UniTask PlayMissionAnimAsync(string sequenceName, CancellationToken cancellationToken, float? playRate = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayMissionAnimAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.sequenceName = sequenceName;
		obj.cancellationToken = cancellationToken;
		obj.playRate = playRate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayMissionAnimAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void Clear()
	{
		Reset();
		SetUiActive(visibility: false);
	}

	private void Reset()
	{
		CancellationTokenSource? animationCancellation = AnimationCancellation;
		AnimationCancellation = null;
		animationCancellation?.Cancel();
		AnimPlayer.StopCurrentSequence();
		DisplayedTaskId = 0;
		State = ETrialPresentationState.None;
	}

	protected override void OnBeforeHide()
	{
		Reset();
	}

	protected override void OnBeforeDestroy()
	{
		Reset();
		AnimPlayer.Clear();
	}
}
