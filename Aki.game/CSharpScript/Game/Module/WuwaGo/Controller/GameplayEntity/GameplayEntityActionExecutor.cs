using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

public class GameplayEntityActionExecutor : IStaticVariableResetter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_0
	{
		public WuWaGoGameModeBase gameMode;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass8_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass8_1 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass8_1 obj = _003C_003E4__this;
				bool result;
				try
				{
					Awaiter<bool> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0088;
					}
					if (obj.CS_0024_003C_003E8__locals1.gameMode.GetEntityControllerByPbDataId(obj.pbDataId) is PullRodController pullRodController)
					{
						val = pullRodController.WaitForInteractPresentation().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0088;
					}
					result = false;
					goto end_IL_000e;
					IL_0088:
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

		public int pbDataId;

		public _003C_003Ec__DisplayClass8_0 CS_0024_003C_003E8__locals1;

		[AsyncStateMachine(typeof(_003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed))]
		internal UniTask<bool> _003CWaitForLinkedPullRodPresentation_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEndExecutionContextIfNeeded_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public bool isRootExecution;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_0026;
				}
				IGameplayEntityExecutionContext currentExecutionContext = default;
				if (isRootExecution)
				{
					currentExecutionContext = GetCurrentExecutionContext();
					if (currentExecutionContext != null)
					{
						goto IL_0026;
					}
				}
				goto end_IL_0007;
				IL_0026:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTask.WhenAll(new UniTask[2]
						{
							FlushPendingBowTraps(currentExecutionContext),
							FlushPendingMovableFloors(currentExecutionContext)
						});
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CEndExecutionContextIfNeeded_003Ed__14>(ref val2, ref this);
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
					if (num < 0)
					{
						_executionContextStack.RemoveAt(_executionContextStack.Count - 1);
					}
				}
				end_IL_0007:;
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
	private struct _003CExecuteActionList_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase gameMode;

		public IReadOnlyList<ActionInfo> actionList;

		private bool _003CisRootExecution_003E5__2;

		private object _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00fc;
					}
					_003CisRootExecution_003E5__2 = BeginExecutionContextIfNeeded(gameMode);
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap3 = 0;
				}
				UniTask val2;
				try
				{
					if (num != 0)
					{
						val2 = ExecuteActionListInternal(actionList);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteActionList_003Ed__5>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					val.GetResult();
				}
				catch (object obj)
				{
					_003C_003E7__wrap2 = obj;
				}
				val2 = EndExecutionContextIfNeeded(_003CisRootExecution_003E5__2);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteActionList_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_00fc;
				IL_00fc:
				val.GetResult();
				object obj2 = _003C_003E7__wrap2;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				_003C_003E7__wrap2 = null;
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
	private struct _003CExecuteActionListInternal_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<ActionInfo> actionList;

		private IEnumerator<ActionInfo> _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num != 0)
				{
					_003C_003E7__wrap1 = actionList.GetEnumerator();
				}
				try
				{
					if (num != 0)
					{
						goto IL_0086;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
					IL_007f:
					val.GetResult();
					goto IL_0086;
					IL_0086:
					if (_003C_003E7__wrap1.MoveNext())
					{
						UniTask val2 = ExecuteWuWaGoAction(_003C_003E7__wrap1.Current);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteActionListInternal_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_007f;
					}
				}
				finally
				{
					if (num < 0 && _003C_003E7__wrap1 != null)
					{
						_003C_003E7__wrap1.Dispose();
					}
				}
				_003C_003E7__wrap1 = null;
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
	private struct _003CExecuteEntityController_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int pbDataId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00be;
				}
				GameplayEntityControllerBase gameplayEntityControllerBase = (GetCurrentExecutionContext()?.GameMode)?.GetEntityControllerByPbDataId(pbDataId);
				if (gameplayEntityControllerBase != null)
				{
					UniTask val2 = gameplayEntityControllerBase.ExecuteAction();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteEntityController_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00be;
				}
				Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "即时联动找不到目标Controller", new ReadOnlySpan<(string, object)>(("pbDataId", (object)pbDataId)));
				goto end_IL_0007;
				IL_00be:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CExecutePullRodImmediately_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase gameMode;

		public WuWaGoPullRodEntity pullRod;

		private bool _003CisRootExecution_003E5__2;

		private int _003CpullRodGroupRootPbDataId_003E5__3;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private IGameplayEntityLinkService _003ClinkService_003E5__6;

		private IPullRodInteractResult _003CinteractResult_003E5__7;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0366: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_0389: Unknown result type (might be due to invalid IL or missing references)
			//IL_038b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0301: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if ((uint)num > 1u)
				{
					if (num == 2)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_03c0;
					}
					_003CisRootExecution_003E5__2 = BeginExecutionContextIfNeeded(gameMode);
					_003CpullRodGroupRootPbDataId_003E5__3 = pullRod.EntityPbDataId;
					_003C_003E7__wrap3 = null;
					_003C_003E7__wrap4 = 0;
				}
				UniTask val3;
				try
				{
					Awaiter<bool> val2;
					if (num != 0)
					{
						if (num != 1)
						{
							IGameplayEntityExecutionContext currentExecutionContext = GetCurrentExecutionContext();
							if (currentExecutionContext != null)
							{
								_003ClinkService_003E5__6 = gameMode.GameplayEntityLinkService;
								_003CpullRodGroupRootPbDataId_003E5__3 = _003ClinkService_003E5__6.GetLinkedGroupRootPbDataId(pullRod.EntityPbDataId);
								if (currentExecutionContext.ExecutingPullRodGroups.Add(_003CpullRodGroupRootPbDataId_003E5__3))
								{
									EGameplayEntityState targetState = ((((pullRod.State == EGameplayEntityState.Normal) ? 1 : 2) != 1) ? EGameplayEntityState.Normal : EGameplayEntityState.Activated);
									PrepareLinkedPullRodPresentation(pullRod.EntityPbDataId, targetState);
									_003CinteractResult_003E5__7 = pullRod.Interact();
									_003ClinkService_003E5__6.SyncLinkedEntityState(pullRod.EntityPbDataId, _003CinteractResult_003E5__7.CurrentState);
									val2 = WaitForLinkedPullRodPresentation(pullRod.EntityPbDataId).GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecutePullRodImmediately_003Ed__6>(ref val2, ref this);
										return;
									}
									goto IL_0198;
								}
								Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "检测到联通拉杆递归循环，跳过执行", new ReadOnlySpan<(string, object)>(("groupRootPbDataId", (object)_003CpullRodGroupRootPbDataId_003E5__3)));
							}
							goto IL_032f;
						}
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0318;
					}
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0198;
					IL_032f:
					_003C_003E7__wrap4 = 1;
					goto end_IL_0043;
					IL_0318:
					val.GetResult();
					_003ClinkService_003E5__6 = null;
					_003CinteractResult_003E5__7 = null;
					goto end_IL_0043;
					IL_0198:
					if (val2.GetResult())
					{
						IGameplayEntityLinkService gameplayEntityLinkService = _003ClinkService_003E5__6;
						int entityPbDataId = pullRod.EntityPbDataId;
						IWuWaGoInteractStateAction? stateAction = _003CinteractResult_003E5__7.StateAction;
						IReadOnlyList<ActionInfo> actionList = gameplayEntityLinkService.FilterLinkedActionList(entityPbDataId, ((stateAction != null) ? stateAction.ActionList : null) ?? new List<ActionInfo>());
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray5<(string, object)> buffer = default;
						buffer[0] = ("entityId", pullRod.Id);
						buffer[1] = ("pbDataId", pullRod.EntityPbDataId);
						buffer[2] = ("previousState", _003CinteractResult_003E5__7.PreviousState);
						buffer[3] = ("currentState", _003CinteractResult_003E5__7.CurrentState);
						buffer[4] = ("groupRootPbDataId", _003CpullRodGroupRootPbDataId_003E5__3);
						instance.Info((ELogModule)351, (ELogAuthor)19, "立即执行拉杆联动", (ReadOnlySpan<(string, object)>)buffer);
						val3 = ExecuteActionListInternal(actionList);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePullRodImmediately_003Ed__6>(ref val, ref this);
							return;
						}
						goto IL_0318;
					}
					goto IL_032f;
					end_IL_0043:;
				}
				catch (object obj)
				{
					_003C_003E7__wrap3 = obj;
				}
				GetCurrentExecutionContext()?.ExecutingPullRodGroups.Remove(_003CpullRodGroupRootPbDataId_003E5__3);
				val3 = EndExecutionContextIfNeeded(_003CisRootExecution_003E5__2);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 2);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePullRodImmediately_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_03c0;
				IL_03c0:
				val.GetResult();
				object obj2 = _003C_003E7__wrap3;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				int num2 = _003C_003E7__wrap4;
				if (num2 != 1)
				{
					_003C_003E7__wrap3 = null;
				}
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
	private struct _003CExecuteSingleEntityStateChange_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int entityId;

		public string stateTag;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01da: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Invalid comparison between Unknown and I4
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num != 0)
				{
					val = UniTask.CompletedTask.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteSingleEntityStateChange_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				WuWaGoGameplayEntityBase wuWaGoGameplayEntityBase = (GetCurrentExecutionContext()?.GameMode)?.RuntimeGameData.GetGameplayEntityByPbDataId(entityId);
				EGameplayEntityState value;
				if (wuWaGoGameplayEntityBase == null)
				{
					Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "Action目标实体不存在", new ReadOnlySpan<(string, object)>(("targetEntityId", (object)entityId)));
				}
				else if (!EGameplayEntityStateExtensions.TryFromString(stateTag, out value))
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("targetEntityId", entityId);
					buffer[1] = ("stateTag", stateTag);
					instance.Warn((ELogModule)351, (ELogAuthor)19, "Action 目标状态 tag 解析失败", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("targetEntityId", entityId);
					buffer2[1] = ("targetState", value);
					buffer2[2] = ("entityType", wuWaGoGameplayEntityBase.EntityType);
					instance2.Info((ELogModule)351, (ELogAuthor)19, "执行Action切换状态", (ReadOnlySpan<(string, object)>)buffer2);
					bool flag = wuWaGoGameplayEntityBase.SetState(value);
					EWuWaGoEntityType entityType = wuWaGoGameplayEntityBase.EntityType;
					if ((int)entityType != 1)
					{
						if ((int)entityType == 6)
						{
							if (flag && value == EGameplayEntityState.Activated)
							{
								QueuePendingBowTrap(entityId);
							}
						}
						else
						{
							Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "即时联动仅支持弓箭和移动板", new ReadOnlySpan<(string, object)>(("targetEntityId", (object)entityId)));
						}
					}
					else if (flag)
					{
						QueuePendingMovableFloor(entityId);
					}
				}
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
	private struct _003CExecuteWuWaGoAction_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActionInfo actionInfo;

		private IChangeEntityStateBatchDirectly _003Cparams_003E5__2;

		private List<int>.Enumerator _003C_003E7__wrap2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_00a5;
				}
				ActionParams val = actionInfo.Params;
				_003Cparams_003E5__2 = (IChangeEntityStateBatchDirectly)(object)((val is IChangeEntityStateBatchDirectly) ? val : null);
				IChangeEntityStateBatchDirectly val2 = _003Cparams_003E5__2;
				if (((val2 != null) ? val2.EntityIds : null) != null && _003Cparams_003E5__2.EntityIds.Count != 0 && !string.IsNullOrEmpty(_003Cparams_003E5__2.State))
				{
					_003C_003E7__wrap2 = _003Cparams_003E5__2.EntityIds.GetEnumerator();
					goto IL_00a5;
				}
				Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "Action参数不完整", new ReadOnlySpan<(string, object)>(("params", (object)_003Cparams_003E5__2)));
				goto end_IL_0007;
				IL_00a5:
				try
				{
					if (num != 0)
					{
						goto IL_011d;
					}
					Awaiter val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0116;
					IL_0116:
					val3.GetResult();
					goto IL_011d;
					IL_011d:
					if (_003C_003E7__wrap2.MoveNext())
					{
						UniTask val4 = ExecuteSingleEntityStateChange(_003C_003E7__wrap2.Current, _003Cparams_003E5__2.State);
						val3 = val4.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteWuWaGoAction_003Ed__10>(ref val3, ref this);
							return;
						}
						goto IL_0116;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap2/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap2 = default;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cparams_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cparams_003E5__2 = null;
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
	private struct _003CFlushPendingBowTraps_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IGameplayEntityExecutionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				if (num == 0)
				{
					goto IL_0070;
				}
				List<int> list = default;
				if (context.PendingBowTrapPbDataIds.Count != 0)
				{
					list = new List<int>(context.PendingBowTrapPbDataIds);
					context.PendingBowTrapPbDataIds.Clear();
					if (context.GameMode.CanExecuteGameplayEntityAction())
					{
						EventSystem.Instance.Emit(EEventName.OnWuWaGoDamageBatchStateChanged, p1: true, "ImmediateBowTrapActionList");
						goto IL_0070;
					}
				}
				goto end_IL_0007;
				IL_0070:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = UniTask.WhenAll(EnumerableAsyncExtensions.Select<int>((IEnumerable<int>)list, (Func<int, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CFlushPendingBowTraps_003Eb__18_0_003Ed))] (int pbDataId) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CFlushPendingBowTraps_003Eb__18_0_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj.pbDataId = pbDataId;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CFlushPendingBowTraps_003Eb__18_0_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						})));
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushPendingBowTraps_003Ed__18>(ref val2, ref this);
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
					if (num < 0)
					{
						EventSystem.Instance.Emit(EEventName.OnWuWaGoDamageBatchStateChanged, p1: false, "ImmediateBowTrapActionList");
					}
				}
				end_IL_0007:;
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
	private struct _003CFlushPendingMovableFloors_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IGameplayEntityExecutionContext context;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if (context.PendingMovableFloorPbDataIds.Count != 0)
				{
					List<int> pbDataIds = new List<int>(context.PendingMovableFloorPbDataIds);
					context.PendingMovableFloorPbDataIds.Clear();
					UniTask val2 = context.GameMode.ExecuteImmediateMovableFloorBatch(pbDataIds, "ImmediateActionList");
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushPendingMovableFloors_003Ed__19>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				goto end_IL_0007;
				IL_00a9:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CWaitForLinkedPullRodPresentation_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int sourcePbDataId;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0106;
				}
				_003C_003Ec__DisplayClass8_0 obj = new _003C_003Ec__DisplayClass8_0();
				obj.gameMode = GetCurrentExecutionContext()?.GameMode;
				if (obj.gameMode != null)
				{
					IReadOnlyList<int> linkedGroupPbDataIds = obj.gameMode.GameplayEntityLinkService.GetLinkedGroupPbDataIds(sourcePbDataId);
					List<UniTask<bool>> list = new List<UniTask<bool>>();
					IEnumerator<int> enumerator = linkedGroupPbDataIds.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							_003C_003Ec__DisplayClass8_1 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass8_1();
							CS_0024_003C_003E8__locals3.CS_0024_003C_003E8__locals1 = obj;
							CS_0024_003C_003E8__locals3.pbDataId = enumerator.Current;
							list.Add(UniTask.Create<bool>((Func<UniTask<bool>>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass8_1._003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed))] () =>
							{
								//IL_0002: Unknown result type (might be due to invalid IL or missing references)
								//IL_0007: Unknown result type (might be due to invalid IL or missing references)
								//IL_0031: Unknown result type (might be due to invalid IL or missing references)
								_003C_003Ec__DisplayClass8_1._003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed obj2 = default;
								obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
								obj2._003C_003E4__this = CS_0024_003C_003E8__locals3;
								obj2._003C_003E1__state = -1;
								obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass8_1._003C_003CWaitForLinkedPullRodPresentation_003Eb__0_003Ed>(ref obj2);
								return obj2._003C_003Et__builder.Task;
							})));
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CWaitForLinkedPullRodPresentation_003Ed__8>(ref val, ref this);
						return;
					}
					goto IL_0106;
				}
				result = true;
				goto end_IL_0007;
				IL_0106:
				bool[] result2 = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 < result2.Length)
					{
						if (!result2[num2])
						{
							result = false;
							break;
						}
						num2++;
						continue;
					}
					result = true;
					break;
				}
				end_IL_0007:;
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

	private const string DAMAGE_BATCH_REASON_IMMEDIATE_BOW_TRAP = "ImmediateBowTrapActionList";

	private static List<IGameplayEntityExecutionContext>? _executionContextStack;

	static GameplayEntityActionExecutor()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		_executionContextStack = new List<IGameplayEntityExecutionContext>();
	}

	public static void ResetStaticDefaultValue()
	{
		_executionContextStack = null;
	}

	[AsyncStateMachine(typeof(_003CExecuteActionList_003Ed__5))]
	public static UniTask ExecuteActionList(WuWaGoGameModeBase gameMode, IReadOnlyList<ActionInfo> actionList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteActionList_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.gameMode = gameMode;
		obj.actionList = actionList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteActionList_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecutePullRodImmediately_003Ed__6))]
	public static UniTask ExecutePullRodImmediately(WuWaGoGameModeBase gameMode, WuWaGoPullRodEntity pullRod)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePullRodImmediately_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.gameMode = gameMode;
		obj.pullRod = pullRod;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePullRodImmediately_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void PrepareLinkedPullRodPresentation(int sourcePbDataId, EGameplayEntityState targetState)
	{
		WuWaGoGameModeBase wuWaGoGameModeBase = GetCurrentExecutionContext()?.GameMode;
		if (wuWaGoGameModeBase == null)
		{
			return;
		}
		foreach (int linkedGroupPbDataId in wuWaGoGameModeBase.GameplayEntityLinkService.GetLinkedGroupPbDataIds(sourcePbDataId))
		{
			(wuWaGoGameModeBase.GetEntityControllerByPbDataId(linkedGroupPbDataId) as PullRodController)?.PrepareInteractPresentation(targetState);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitForLinkedPullRodPresentation_003Ed__8))]
	private static UniTask<bool> WaitForLinkedPullRodPresentation(int sourcePbDataId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForLinkedPullRodPresentation_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj.sourcePbDataId = sourcePbDataId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForLinkedPullRodPresentation_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteActionListInternal_003Ed__9))]
	private static UniTask ExecuteActionListInternal(IReadOnlyList<ActionInfo> actionList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteActionListInternal_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.actionList = actionList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteActionListInternal_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteWuWaGoAction_003Ed__10))]
	private static UniTask ExecuteWuWaGoAction(ActionInfo actionInfo)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteWuWaGoAction_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.actionInfo = actionInfo;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteWuWaGoAction_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteSingleEntityStateChange_003Ed__11))]
	private static UniTask ExecuteSingleEntityStateChange(int entityId, string stateTag)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteSingleEntityStateChange_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.entityId = entityId;
		obj.stateTag = stateTag;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteSingleEntityStateChange_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteEntityController_003Ed__12))]
	private static UniTask ExecuteEntityController(int pbDataId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteEntityController_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.pbDataId = pbDataId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteEntityController_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool BeginExecutionContextIfNeeded(WuWaGoGameModeBase gameMode)
	{
		if (GetCurrentExecutionContext() != null)
		{
			return false;
		}
		_executionContextStack.Add(new GameplayEntityExecutionContext
		{
			GameMode = gameMode,
			ExecutingPullRodGroups = new HashSet<int>(),
			PendingBowTrapPbDataIds = new HashSet<int>(),
			PendingMovableFloorPbDataIds = new HashSet<int>()
		});
		return true;
	}

	[AsyncStateMachine(typeof(_003CEndExecutionContextIfNeeded_003Ed__14))]
	private static UniTask EndExecutionContextIfNeeded(bool isRootExecution)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CEndExecutionContextIfNeeded_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.isRootExecution = isRootExecution;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEndExecutionContextIfNeeded_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static IGameplayEntityExecutionContext? GetCurrentExecutionContext()
	{
		if (_executionContextStack.Count != 0)
		{
			List<IGameplayEntityExecutionContext>? executionContextStack = _executionContextStack;
			return executionContextStack[executionContextStack.Count - 1];
		}
		return null;
	}

	private static void QueuePendingBowTrap(int pbDataId)
	{
		IGameplayEntityExecutionContext currentExecutionContext = GetCurrentExecutionContext();
		if (currentExecutionContext == null)
		{
			Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "弓箭批量执行上下文不存在", new ReadOnlySpan<(string, object)>(("pbDataId", (object)pbDataId)));
		}
		else
		{
			currentExecutionContext.PendingBowTrapPbDataIds.Add(pbDataId);
		}
	}

	private static void QueuePendingMovableFloor(int pbDataId)
	{
		IGameplayEntityExecutionContext currentExecutionContext = GetCurrentExecutionContext();
		if (currentExecutionContext == null)
		{
			Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "移动板批量执行上下文不存在", new ReadOnlySpan<(string, object)>(("pbDataId", (object)pbDataId)));
		}
		else
		{
			currentExecutionContext.PendingMovableFloorPbDataIds.Add(pbDataId);
		}
	}

	[AsyncStateMachine(typeof(_003CFlushPendingBowTraps_003Ed__18))]
	private static UniTask FlushPendingBowTraps(IGameplayEntityExecutionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushPendingBowTraps_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushPendingBowTraps_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CFlushPendingMovableFloors_003Ed__19))]
	private static UniTask FlushPendingMovableFloors(IGameplayEntityExecutionContext context)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushPendingMovableFloors_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.context = context;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushPendingMovableFloors_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
