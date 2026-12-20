using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayUiFacade
{
	private class PendingTeachingTips
	{
		public readonly EComboTimelineTeachingTipsScene Scene;

		public readonly Action OnFinished;

		public PendingTeachingTips(EComboTimelineTeachingTipsScene scene, Action onFinished)
		{
			Scene = scene;
			OnFinished = onFinished;
		}
	}

	private class ViewSession
	{
		public readonly ComboTimelineReplayViewData Data;

		public ComboTimelineReplayView? View;

		public PendingTeachingTips? PendingTips;

		public ConfirmBoxDataNew? ConfirmData;

		public int? ConfirmViewId;

		public ViewSession(ComboTimelineReplayViewData data)
		{
			Data = data;
		}

		public void SetTarget(ComboTimelineCheckpointInfo target)
		{
			Data.StartSegmentIndex = -1;
			Data.StartFrame = target.Frame;
			Data.RollbackRoleNameTextId = "";
			foreach (ComboTimelineReplayShortcutData shortcut in Data.Shortcuts)
			{
				if (shortcut.CheckpointId == target.Checkpoint.CheckpointId)
				{
					Data.StartSegmentIndex = shortcut.SegmentIndex;
					Data.RollbackRoleNameTextId = shortcut.RoleNameTextId;
					break;
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass9_0
	{
		public ComboTimelineReplayUiFacade _003C_003E4__this;

		public ViewSession session;

		internal void _003COpenSessionViewAsync_003Eb__0(bool success, int viewId)
		{
			_003C_003E4__this.OnViewOpened(session, success, viewId);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COpenSessionViewAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTimelineReplayUiFacade _003C_003E4__this;

		public ViewSession session;

		private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineReplayUiFacade comboTimelineReplayUiFacade = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass9_0();
					_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
					_003C_003E8__1.session = session;
					val = ComboTeachingController.Instance.PrepareTeachingViewAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenSessionViewAsync_003Ed__9>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool result = val.GetResult();
				if (comboTimelineReplayUiFacade.CurrentSession == _003C_003E8__1.session)
				{
					if (!result)
					{
						comboTimelineReplayUiFacade.OnViewOpened(_003C_003E8__1.session, success: false, 0);
					}
					else
					{
						UiManager.Instance.OpenView(EUiViewName.ComboTimelineReplayView, _003C_003E8__1.session.Data, (bool success, int viewId) =>
						{
							_003C_003E8__1._003C_003E4__this.OnViewOpened(_003C_003E8__1.session, success, viewId);
						});
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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

	private ViewSession? CurrentSession;

	public bool IsConfirmOpen => CurrentSession?.ConfirmData != null;

	public bool ShowSkipConfirm(Action onConfirm, Action onExit)
	{
		return ShowConfirm(EConfirmBoxConfigId.ComboTimelineSkipConfirm, onConfirm, onExit);
	}

	public bool ShowRestartConfirm(Action onConfirm)
	{
		return ShowConfirm(EConfirmBoxConfigId.ComboTimelineRestartConfirm, onConfirm);
	}

	private bool ShowConfirm(EConfirmBoxConfigId configId, Action onConfirm, Action? onButton1 = null)
	{
		ViewSession session = CurrentSession;
		if (session == null || session.ConfirmData != null || ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			return false;
		}
		ConfirmBoxDataNew data = new ConfirmBoxDataNew(configId)
		{
			IsEscViewTriggerCallBack = false
		};
		session.ConfirmData = data;
		data.FunctionMap[1] = () =>
		{
			HandleButtonClick(onButton1);
		};
		data.FunctionMap[2] = () =>
		{
			HandleButtonClick(onConfirm);
		};
		data.DestroyFunction = () =>
		{
			if (session.ConfirmData == data)
			{
				session.ConfirmData = null;
				session.ConfirmViewId = null;
			}
		};
		data.FinishOpenFunction = (bool success, int viewId) =>
		{
			if (CurrentSession != session || session.ConfirmData != data)
			{
				if (success && UiManager.Instance.GetView(viewId)?.OpenParam == data)
				{
					UiManager.Instance.CloseViewById(viewId);
				}
			}
			else if (success)
			{
				session.ConfirmViewId = viewId;
			}
			else
			{
				session.ConfirmData = null;
			}
		};
		if (ConfirmBoxController.Instance.ShowConfirmBoxNew(data))
		{
			return true;
		}
		data.DestroyFunction();
		return false;
		void HandleButtonClick(Action? callback)
		{
			if (CurrentSession == session && session.ConfirmData == data)
			{
				session.ConfirmData = null;
				session.ConfirmViewId = null;
				callback?.Invoke();
			}
		}
	}

	public void Begin(ComboTimelineRuntimeData runtimeData, ComboTimelineCheckpointInfo target)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSession != null)
		{
			CloseConfirm(CurrentSession);
		}
		ViewSession viewSession = new ViewSession(ComboTimelineReplayUiCache.Build(runtimeData).CreateViewData());
		viewSession.SetTarget(target);
		CurrentSession = viewSession;
		UniTaskExtensions.Forget(OpenSessionViewAsync(viewSession));
	}

	[AsyncStateMachine(typeof(_003COpenSessionViewAsync_003Ed__9))]
	private UniTask OpenSessionViewAsync(ViewSession session)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COpenSessionViewAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenSessionViewAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnViewOpened(ViewSession session, bool success, int viewId)
	{
		ComboTimelineReplayView comboTimelineReplayView = (success ? (UiManager.Instance.GetView(viewId) as ComboTimelineReplayView) : null);
		if (CurrentSession != session)
		{
			if (comboTimelineReplayView != null && comboTimelineReplayView.OpenParam == session.Data)
			{
				UiManager.Instance.CloseViewById(viewId);
			}
			return;
		}
		if (comboTimelineReplayView == null || comboTimelineReplayView.OpenParam != session.Data)
		{
			CurrentSession = null;
			CloseConfirm(session);
			CloseSessionView(session);
			PendingTeachingTips? pendingTips = session.PendingTips;
			session.PendingTips = null;
			Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][UI] 回放界面创建失败", default(ReadOnlySpan<(string, object)>));
			pendingTips?.OnFinished();
			return;
		}
		session.View = comboTimelineReplayView;
		if (session.Data.Presentation == EComboTimelineReplayPresentation.Finished)
		{
			comboTimelineReplayView.FinishTeaching();
			return;
		}
		comboTimelineReplayView.ResetTo(session.Data.StartSegmentIndex, session.Data.StartFrame);
		PendingTeachingTips pendingTips2 = session.PendingTips;
		session.PendingTips = null;
		if (pendingTips2 != null)
		{
			comboTimelineReplayView.ShowTeachingTips(pendingTips2.Scene, pendingTips2.OnFinished);
		}
		else if (session.Data.Presentation == EComboTimelineReplayPresentation.Replaying)
		{
			comboTimelineReplayView.ShowReplay();
		}
	}

	public void ResetTo(ComboTimelineCheckpointInfo target)
	{
		ViewSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			currentSession.PendingTips = null;
			currentSession.SetTarget(target);
			currentSession.Data.Presentation = EComboTimelineReplayPresentation.Preparing;
			currentSession.View?.ResetTo(currentSession.Data.StartSegmentIndex, currentSession.Data.StartFrame);
		}
	}

	public void ShowTeachingTips(EComboTimelineTeachingTipsScene scene, Action onFinished)
	{
		ViewSession currentSession = CurrentSession;
		if (currentSession == null)
		{
			Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][UI] 显示提示失败，回放界面未初始化", new ReadOnlySpan<(string, object)>(("Scene", (object)scene)));
			onFinished();
			return;
		}
		currentSession.Data.Presentation = EComboTimelineReplayPresentation.TeachingTips;
		if (currentSession.View != null)
		{
			currentSession.View.ShowTeachingTips(scene, onFinished);
		}
		else
		{
			currentSession.PendingTips = new PendingTeachingTips(scene, onFinished);
		}
	}

	public void CancelTeachingTips()
	{
		ViewSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			currentSession.PendingTips = null;
			if (currentSession.Data.Presentation == EComboTimelineReplayPresentation.TeachingTips)
			{
				currentSession.Data.Presentation = EComboTimelineReplayPresentation.Preparing;
			}
			currentSession.View?.CancelTeachingTips();
		}
	}

	public void ShowReplay()
	{
		ViewSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			currentSession.PendingTips = null;
			currentSession.Data.Presentation = EComboTimelineReplayPresentation.Replaying;
			currentSession.View?.ShowReplay();
		}
	}

	public void NotifyOperationApplied(ComboTimelineReplayOperation operation)
	{
		CurrentSession?.View?.MarkOperationApplied(operation.SequenceId);
	}

	public void SetFastForwardState(bool isFastForward, int targetSegmentIndex)
	{
		ViewSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			currentSession.Data.IsFastForward = isFastForward;
			currentSession.Data.FastForwardTargetSegmentIndex = targetSegmentIndex;
			currentSession.View?.RefreshFastForwardState();
		}
	}

	public void SetPaused(bool paused)
	{
		CurrentSession?.View?.SetPaused(paused);
	}

	public void Finish()
	{
		ViewSession currentSession = CurrentSession;
		if (currentSession != null)
		{
			currentSession.PendingTips = null;
			CloseConfirm(currentSession);
			currentSession.Data.Presentation = EComboTimelineReplayPresentation.Finished;
			currentSession.View?.FinishTeaching();
		}
	}

	public void End()
	{
		ViewSession currentSession = CurrentSession;
		CurrentSession = null;
		if (currentSession != null)
		{
			currentSession.PendingTips = null;
			CloseConfirm(currentSession);
			CloseSessionView(currentSession);
		}
	}

	private static void CloseConfirm(ViewSession session)
	{
		ConfirmBoxDataNew confirmData = session.ConfirmData;
		int? confirmViewId = session.ConfirmViewId;
		session.ConfirmData = null;
		session.ConfirmViewId = null;
		if (confirmViewId.HasValue && UiManager.Instance.GetView(confirmViewId.Value)?.OpenParam == confirmData)
		{
			UiManager.Instance.CloseViewById(confirmViewId.Value);
		}
	}

	private static void CloseSessionView(ViewSession session)
	{
		UiViewBase uiViewBase = session.View ?? UiManager.Instance.GetViewByName(EUiViewName.ComboTimelineReplayView);
		if (uiViewBase != null && uiViewBase.OpenParam == session.Data)
		{
			session.View?.CancelTeachingTips();
			UiManager.Instance.CloseViewById(uiViewBase.GetViewId());
		}
	}
}
