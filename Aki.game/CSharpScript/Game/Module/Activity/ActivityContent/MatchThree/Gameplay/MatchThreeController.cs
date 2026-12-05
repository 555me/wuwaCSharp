using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

[Controller(0)]
public class MatchThreeController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCompleteRetryAfterWinAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MatchThreeController _003C_003E4__this;

		private MatchThreeGameplayContext _003CsettledContext_003E5__2;

		private MatchThreeGameplayContext _003CretryContext_003E5__3;

		private MatchThreePresenter _003Cpresenter_003E5__4;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeController matchThreeController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0134;
				}
				_003CsettledContext_003E5__2 = matchThreeController.SettlementContext;
				_003CretryContext_003E5__3 = matchThreeController.PendingRetryContext;
				_003Cpresenter_003E5__4 = matchThreeController.CurrentPresenter;
				if (_003CsettledContext_003E5__2 != null && _003CretryContext_003E5__3 != null && _003Cpresenter_003E5__4 != null && matchThreeController.CurrentPresenter == _003Cpresenter_003E5__4 && matchThreeController.Context == _003CsettledContext_003E5__2)
				{
					goto IL_0134;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("HasSettlementContext", _003CsettledContext_003E5__2 != null);
				buffer[1] = ("HasRetryContext", _003CretryContext_003E5__3 != null);
				buffer[2] = ("HasPresenter", _003Cpresenter_003E5__4 != null);
				buffer[3] = ("ContextMatched", matchThreeController.Context == _003CsettledContext_003E5__2);
				instance.Error((ELogModule)346, (ELogAuthor)118, "[CompleteRetryAfterWinAsync] 重新挑战失败：关闭弹窗后上下文不完整", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_000e;
				IL_0134:
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = _003Cpresenter_003E5__4.RestartAsync().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCompleteRetryAfterWinAsync_003Ed__15>(ref val, ref this);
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
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)346, (ELogAuthor)118, "[CompleteRetryAfterWinAsync] 重新挑战原地重置异常", ex, default(ReadOnlySpan<(string, object)>));
					goto end_IL_000e;
				}
				if (!result)
				{
					Log.Instance.Error((ELogModule)346, (ELogAuthor)118, "[CompleteRetryAfterWinAsync] 重新挑战失败：原地重置未完成", new ReadOnlySpan<(string, object)>(("LevelId", (object)_003CsettledContext_003E5__2.LevelId)));
				}
				else if (matchThreeController.CurrentPresenter == _003Cpresenter_003E5__4 && matchThreeController.SettlementContext == _003CsettledContext_003E5__2 && matchThreeController.Context == _003CsettledContext_003E5__2)
				{
					matchThreeController.Context = _003CretryContext_003E5__3;
					matchThreeController.ClearSettlementState(cancelPending: false);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsettledContext_003E5__2 = null;
				_003CretryContext_003E5__3 = null;
				_003Cpresenter_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsettledContext_003E5__2 = null;
			_003CretryContext_003E5__3 = null;
			_003Cpresenter_003E5__4 = null;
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
	private struct _003CPrepareRetryAfterWinAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MatchThreeController _003C_003E4__this;

		private MatchThreeGameplayContext _003CsettledContext_003E5__2;

		private MatchThreePresenter _003Cpresenter_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<string?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MatchThreeController matchThreeController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0142;
				}
				Awaiter<string> val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_020b;
				}
				_003CsettledContext_003E5__2 = matchThreeController.SettlementContext;
				UniTaskCompletionSource<bool> settlementCompletionSource = matchThreeController.SettlementCompletionSource;
				_003Cpresenter_003E5__3 = matchThreeController.CurrentPresenter;
				if (_003CsettledContext_003E5__2 != null && settlementCompletionSource != null && _003Cpresenter_003E5__3 != null)
				{
					val = settlementCompletionSource.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareRetryAfterWinAsync_003Ed__13>(ref val, ref this);
						return;
					}
					goto IL_0142;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("HasSettlementContext", _003CsettledContext_003E5__2 != null);
				buffer[1] = ("HasSettlementSignal", settlementCompletionSource != null);
				buffer[2] = ("HasPresenter", _003Cpresenter_003E5__3 != null);
				instance.Error((ELogModule)346, (ELogAuthor)118, "[PrepareRetryAfterWinAsync] 重新挑战准备失败：结算上下文不完整", (ReadOnlySpan<(string, object)>)buffer);
				result = false;
				goto end_IL_000e;
				IL_030f:
				result = ((matchThreeController.CurrentPresenter == _003Cpresenter_003E5__3 && matchThreeController.SettlementContext == _003CsettledContext_003E5__2 && matchThreeController.Context == _003CsettledContext_003E5__2) ? true : false);
				goto end_IL_000e;
				IL_0142:
				if (val.GetResult())
				{
					MatchThreeGameplayContext pendingRetryContext = matchThreeController.PendingRetryContext;
					if (pendingRetryContext == null)
					{
						val2 = matchThreeController.RequestStartTraceIdAsync(_003CsettledContext_003E5__2.LevelId, _003CsettledContext_003E5__2.RoleId).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CPrepareRetryAfterWinAsync_003Ed__13>(ref val2, ref this);
							return;
						}
						goto IL_020b;
					}
					goto IL_030f;
				}
				Log.Instance.Error((ELogModule)346, (ELogAuthor)118, "[PrepareRetryAfterWinAsync] 重新挑战准备失败：本局结算未成功", new ReadOnlySpan<(string, object)>(("LevelId", (object)_003CsettledContext_003E5__2.LevelId)));
				result = false;
				goto end_IL_000e;
				IL_020b:
				string result2 = val2.GetResult();
				if (!string.IsNullOrEmpty(result2) && !(result2 == _003CsettledContext_003E5__2.TraceId))
				{
					MatchThreeGameplayContext pendingRetryContext = new MatchThreeGameplayContext(_003CsettledContext_003E5__2.LevelId, result2, _003CsettledContext_003E5__2.RoleId, _003CsettledContext_003E5__2.IsGm);
					matchThreeController.PendingRetryContext = pendingRetryContext;
					goto IL_030f;
				}
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("LevelId", _003CsettledContext_003E5__2.LevelId);
				buffer2[1] = ("RoleId", _003CsettledContext_003E5__2.RoleId);
				buffer2[2] = ("TraceIdChanged", result2 != _003CsettledContext_003E5__2.TraceId);
				instance2.Error((ELogModule)346, (ELogAuthor)118, "[PrepareRetryAfterWinAsync] 重新挑战申请新 TraceId 失败或 TraceId 未变化", (ReadOnlySpan<(string, object)>)buffer2);
				result = false;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsettledContext_003E5__2 = null;
				_003Cpresenter_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsettledContext_003E5__2 = null;
			_003Cpresenter_003E5__3 = null;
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
	private struct _003CRequestStartTraceIdAsync_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<string> _003C_003Et__builder;

		public int levelId;

		public int roleId;

		private Awaiter<string?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			string result;
			try
			{
				Awaiter<string> val;
				if (num != 0)
				{
					UniTaskCompletionSource<string?> completionSource = new UniTaskCompletionSource<string>();
					ActivityMatchThreeController.Instance.SendStartRequest(levelId, roleId, (string? traceId) =>
					{
						completionSource.TrySetResult(traceId);
					});
					val = completionSource.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<string>, _003CRequestStartTraceIdAsync_003Ed__16>(ref val, ref this);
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

	private UniTaskCompletionSource<bool>? SettlementCompletionSource;

	private MatchThreeGameplayContext? SettlementContext;

	private MatchThreeGameplayContext? PendingRetryContext;

	private static MatchThreeController? _Instance;

	public MatchThreeGameplayContext? Context { get; private set; }

	public MatchThreePresenter? CurrentPresenter { get; private set; }

	public static MatchThreeController Instance => _Instance;

	public void Start(MatchThreeGameplayContext context)
	{
		if (CurrentPresenter == null && Context == null)
		{
			ClearSettlementState(cancelPending: false);
			Context = context;
			MatchThreeGame matchThreeGame = MatchThreeGame.Create(context.LevelId, context.RoleId);
			if (matchThreeGame == null)
			{
				Context = null;
				return;
			}
			CurrentPresenter = new MatchThreePresenter(matchThreeGame);
			UiManager.Instance.OpenView(EUiViewName.MatchThreeGameplayView, CurrentPresenter);
		}
	}

	public void SubmitResult(Dictionary<EGoalCondType, int> results)
	{
		MatchThreeGameplayContext context = Context;
		if (context == null)
		{
			return;
		}
		UniTaskCompletionSource<bool> completionSource = new UniTaskCompletionSource<bool>();
		SettlementContext = context;
		SettlementCompletionSource = completionSource;
		if (context.IsGm)
		{
			completionSource.TrySetResult(true);
			return;
		}
		ActivityMatchThreeController.Instance.SendCompleteRequest(context.LevelId, context.TraceId, results, (bool success) =>
		{
			completionSource.TrySetResult(success);
		});
	}

	[AsyncStateMachine(typeof(_003CPrepareRetryAfterWinAsync_003Ed__13))]
	public UniTask<bool> PrepareRetryAfterWinAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareRetryAfterWinAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareRetryAfterWinAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RetryAfterWinAfterClose()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(CompleteRetryAfterWinAsync());
	}

	[AsyncStateMachine(typeof(_003CCompleteRetryAfterWinAsync_003Ed__15))]
	private UniTask CompleteRetryAfterWinAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCompleteRetryAfterWinAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCompleteRetryAfterWinAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestStartTraceIdAsync_003Ed__16))]
	private UniTask<string?> RequestStartTraceIdAsync(int levelId, int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestStartTraceIdAsync_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<string>.Create();
		obj.levelId = levelId;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestStartTraceIdAsync_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Restart(bool lowerDifficulty = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		MatchThreePresenter? currentPresenter = CurrentPresenter;
		if (currentPresenter != null)
		{
			UniTaskExtensions.Forget<bool>(currentPresenter.RestartAsync(lowerDifficulty));
		}
	}

	public void Rewind(int turns = 1)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		MatchThreePresenter? currentPresenter = CurrentPresenter;
		if (currentPresenter != null)
		{
			UniTaskExtensions.Forget(currentPresenter.RewindAsync(turns));
		}
	}

	public void End(bool closeGameplayView = true)
	{
		CurrentPresenter?.Dispose();
		CurrentPresenter = null;
		Context = null;
		ClearSettlementState(cancelPending: true);
		if (closeGameplayView)
		{
			UiManager.Instance.CloseView(EUiViewName.MatchThreeGameplayView);
		}
	}

	private void ClearSettlementState(bool cancelPending)
	{
		if (cancelPending)
		{
			SettlementCompletionSource?.TrySetResult(false);
		}
		SettlementCompletionSource = null;
		SettlementContext = null;
		PendingRetryContext = null;
	}

	public static MatchThreeController GetOrCreateInstance()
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
		_Instance = new MatchThreeController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MatchThreeController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
