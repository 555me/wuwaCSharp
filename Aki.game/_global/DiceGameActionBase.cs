using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

internal abstract class DiceGameActionBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass20_0
	{
		public UniTaskCompletionSource<bool> tcs;

		public int standaloneId;

		public CancellationToken cancellationToken;

		internal void _003CPlayGuideStepAsync_003Eb__0(bool finished)
		{
			tcs.TrySetResult(finished);
		}

		internal void _003CPlayGuideStepAsync_003Eb__1()
		{
			GuideController.Instance.StopStandaloneStep(standaloneId);
			tcs.TrySetCanceled(cancellationToken);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameActionBase _003C_003E4__this;

		public CancellationToken cancellationToken;

		private DiceGameBattleMainView _003Cview_003E5__2;

		private bool _003CformalPresentation_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0230: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Invalid comparison between Unknown and I4
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_027f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_028d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActionBase diceGameActionBase = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					diceGameActionBase.CancellationToken = cancellationToken;
					diceGameActionBase.ExecutionMatchVersion = diceGameActionBase.Model.MatchVersion;
					cancellationToken.ThrowIfCancellationRequested();
					if (Log.Instance.CheckInfo())
					{
						DiceGameMatchStageBase currentState = diceGameActionBase.Model.Fsm.GetCurrentState();
						string text = ((object)diceGameActionBase.Action).ToString();
						if (text.Length > 4096)
						{
							int length = text.Length;
							text = text.Substring(0, 4096) + $"... [truncated, originalLength={length}]";
						}
						Log.Instance.Info((ELogModule)202, (ELogAuthor)59, $"[DiceGame][ActionStart] MatchId={diceGameActionBase.Model.MatchId} MatchVersion={diceGameActionBase.ExecutionMatchVersion} Stage={currentState?.GetType().Name} DicePhase={diceGameActionBase.Model.Fsm.DicePhase} IsSelfTurn={diceGameActionBase.Model.IsSelfTurn} Action={diceGameActionBase.Action.ActionType} Handler={diceGameActionBase.GetType().Name} DataCase={diceGameActionBase.Action.DataCase} ProducerIncId={diceGameActionBase.Action.ProducerIncId} Protocol={text}", default(ReadOnlySpan<(string, object)>));
					}
					_003Cview_003E5__2 = DiceGameMatchController.Instance.BattleMainView;
					_003CformalPresentation_003E5__3 = (int)diceGameActionBase.Action.ActionType != 6 && !(diceGameActionBase.Model.Fsm.GetCurrentState() is DiceGameSelectDiceStage);
					if (_003CformalPresentation_003E5__3)
					{
						_003Cview_003E5__2?.BeginActionPresentation();
					}
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = diceGameActionBase.ExecuteCoreAsync(cancellationToken);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteAsync_003Ed__14>(ref val2, ref this);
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
					if (diceGameActionBase.ExecutionMatchVersion != diceGameActionBase.Model.MatchVersion)
					{
						throw new OperationCanceledException();
					}
				}
				finally
				{
					if (num < 0 && _003CformalPresentation_003E5__3 && diceGameActionBase.IsCurrent() && _003Cview_003E5__2 == DiceGameMatchController.Instance.BattleMainView)
					{
						_003Cview_003E5__2?.FinishActionPresentation();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cview_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cview_003E5__2 = null;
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
	private struct _003CPlayGuideStepAsync_003Ed__20 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public CancellationToken cancellationToken;

		public int stepId;

		public DiceGameActionBase _003C_003E4__this;

		private DiceGameMatchInitStage _003CinitStage_003E5__2;

		private CancellationTokenRegistration _003CcancelRegistration_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameActionBase diceGameActionBase = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00ac;
				}
				_003C_003Ec__DisplayClass20_0 obj = new _003C_003Ec__DisplayClass20_0();
				obj.cancellationToken = cancellationToken;
				obj.cancellationToken.ThrowIfCancellationRequested();
				obj.tcs = new UniTaskCompletionSource<bool>();
				obj.standaloneId = GuideController.Instance.StartStandaloneStep(stepId, obj._003CPlayGuideStepAsync_003Eb__0);
				if (obj.standaloneId != 0)
				{
					_003CinitStage_003E5__2 = diceGameActionBase.Model.Fsm.GetInitStage();
					_003CinitStage_003E5__2.PauseTimeout();
					_003CcancelRegistration_003E5__3 = obj.cancellationToken.Register(obj._003CPlayGuideStepAsync_003Eb__1);
					goto IL_00ac;
				}
				result = false;
				goto end_IL_000e;
				IL_00ac:
				try
				{
					try
					{
						Awaiter<bool> val;
						if (num != 0)
						{
							val = obj.tcs.Task.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayGuideStepAsync_003Ed__20>(ref val, ref this);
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
					finally
					{
						if (num < 0)
						{
							_003CinitStage_003E5__2.ResumeTimeout();
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003CcancelRegistration_003E5__3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CinitStage_003E5__2 = null;
				_003CcancelRegistration_003E5__3 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CinitStage_003E5__2 = null;
			_003CcancelRegistration_003E5__3 = default;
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

	protected CancellationToken CancellationToken;

	private int ExecutionMatchVersion;

	internal DiceGameMatchActionMsg Action { get; }

	internal DiceGameMatchModel Model { get; }

	protected DiceGameBoardPresentation? Board { get; }

	protected DiceGameActionBase(DiceGameMatchActionMsg action)
	{
		Action = action;
		Model = DiceGameMatchModel.Instance;
		Board = DiceGameMatchController.Instance.BoardPresentation;
	}

	internal bool IsSelfTurn()
	{
		return Model.IsSelfTurn;
	}

	internal bool IsCurrent()
	{
		if (!CancellationToken.IsCancellationRequested && ExecutionMatchVersion == Model.MatchVersion)
		{
			return Model == DiceGameMatchModel.Instance;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CExecuteAsync_003Ed__14))]
	internal UniTask ExecuteAsync(CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected abstract UniTask ExecuteCoreAsync(CancellationToken cancellationToken);

	internal DiceGameEntityDataComponent? GetProducerData()
	{
		if (!Model.EntitiesByIncId.TryGetValue(Action.ProducerIncId, out DiceGameEntityDataComponent value))
		{
			return null;
		}
		return value;
	}

	internal DiceGamePlayerDataComponent? GetProducerPlayer()
	{
		DiceGameEntityDataComponent producerData = GetProducerData();
		if (producerData is DiceGamePlayerDataComponent result)
		{
			return result;
		}
		return producerData?.OwnerPlayer;
	}

	protected bool IsCancelled()
	{
		if (!CancellationToken.IsCancellationRequested)
		{
			return Board?.IsCancelled() ?? false;
		}
		return true;
	}

	protected DiceGameBattleMainView? GetBattleView()
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		CancellationToken.ThrowIfCancellationRequested();
		if (!IsCurrent())
		{
			throw new OperationCanceledException();
		}
		DiceGameBattleMainView? battleMainView = DiceGameMatchController.Instance.BattleMainView;
		if (battleMainView == null && GlobalData.GameInstance != null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame] battle view missing Action={Action.ActionType} ProducerIncId={Action.ProducerIncId} MatchId={Model.MatchId}", default(ReadOnlySpan<(string, object)>));
		}
		return battleMainView;
	}

	[AsyncStateMachine(typeof(_003CPlayGuideStepAsync_003Ed__20))]
	protected UniTask<bool> PlayGuideStepAsync(int stepId, CancellationToken cancellationToken)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayGuideStepAsync_003Ed__20 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.stepId = stepId;
		obj.cancellationToken = cancellationToken;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayGuideStepAsync_003Ed__20>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
