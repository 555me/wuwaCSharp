using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public abstract class ActivitySubViewBase : UiPanelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeHideSelfAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewBase activitySubViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					activitySubViewBase.ClearTimer();
					UniTask val = activitySubViewBase.OnBeforeHideSelfAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeHideSelfAsync_003Ed__18>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeShowSelfAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivitySubViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivitySubViewBase activitySubViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = activitySubViewBase.OnBeforeShowSelfAsync();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeShowSelfAsync_003Ed__17>(ref val2, ref this);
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

	protected string ActivityRemainTimeText = "";

	protected ActivityBaseData? ActivityBaseData;

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected object? SubViewOpenParam;

	protected sealed override void OnBeforeShowImplement()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(RootItem);
			LevelSequencePlayer.BindSequenceStartEvent(OnSequenceStartPrivate);
			LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClosePrivate);
		}
		StartTimer();
		OnAddEventListener();
	}

	private void OnSequenceStartPrivate(string sequenceName)
	{
		OnSequenceStart(sequenceName);
	}

	protected virtual void OnSequenceStart(string sequenceName)
	{
	}

	private void OnSequenceClosePrivate(string sequenceName)
	{
		OnSequenceClose(sequenceName);
	}

	protected virtual void OnSequenceClose(string sequenceName)
	{
	}

	protected override void OnAfterHideImplement()
	{
		ClearTimer();
		OnRemoveEventListener();
	}

	private void OnTimerRefresh(float delta)
	{
		OnTimer(TimeUtil.Instance.InverseMillisecond);
	}

	public void StartTimer()
	{
		ClearTimer();
		ActivityController.Instance.RegisterRefreshTimerDelegate(OnTimerRefresh);
		OnTimerRefresh(TimeUtil.Instance.InverseMillisecond);
	}

	public void ClearTimer()
	{
		ActivityController.Instance.UnregisterRefreshTimerDelegate(OnTimerRefresh);
	}

	public void SetData(ActivityBaseData data)
	{
		ActivityBaseData = data;
		OnSetData();
	}

	public void SetOpenParam(object param)
	{
		OpenParam = param;
	}

	protected virtual void OnSetData()
	{
	}

	public void RefreshView()
	{
		if (ActivityBaseData != null)
		{
			ActivityModel.Instance.SendActivityTabViewOpenLogData(ActivityBaseData);
		}
		OnRefreshView();
	}

	[AsyncStateMachine(typeof(_003CBeforeShowSelfAsync_003Ed__17))]
	public UniTask BeforeShowSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeShowSelfAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeShowSelfAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CBeforeHideSelfAsync_003Ed__18))]
	public UniTask BeforeHideSelfAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeHideSelfAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeHideSelfAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public virtual void OnCommonViewStateChange(bool show)
	{
	}

	protected virtual void OnAddEventListener()
	{
	}

	protected virtual void OnRemoveEventListener()
	{
	}

	protected virtual void OnRefreshView()
	{
	}

	protected virtual UniTask OnBeforeShowSelfAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	protected virtual UniTask OnBeforeHideSelfAsync()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public virtual string? GetBgm()
	{
		return null;
	}

	public virtual void PlaySubViewSequence(string name, bool blockClick = false)
	{
		if (LevelSequencePlayer.CheckSeqActorIsSeqPlaying(name))
		{
			LevelSequencePlayer.ReplaySequenceByKey(name);
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName(name, blockClick);
		}
	}

	protected virtual (bool, string, long) GetTimeVisibleAndRemainTime()
	{
		return ActivityModel.Instance.GetTimeVisibleAndRemainTime(ActivityBaseData);
	}

	protected virtual string GetCurrentLockConditionText()
	{
		if (ActivityBaseData.IsUnLock())
		{
			return "";
		}
		return LevelGeneralCommons.GetConditionGroupHintText(ActivityBaseData.ConditionGroupId) ?? "";
	}

	protected virtual void OnTimer(float gap)
	{
	}

	protected sealed override void OnBeforeDestroyImplement()
	{
		ClearTimer();
		LevelSequencePlayer?.Clear();
	}
}
