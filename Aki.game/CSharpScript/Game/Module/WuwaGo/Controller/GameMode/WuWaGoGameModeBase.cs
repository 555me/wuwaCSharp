using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Controller.Role;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using CSharpScript.Game.Module.WuwaGo.Movement;
using CSharpScript.Game.Module.WuwaGo.Round;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.GameMode;

public abstract class WuWaGoGameModeBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003C_003CStart_003Eb__30_0_003Ed : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		public IWuWaGoMovableFloorBatchResult result;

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
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = wuWaGoGameModeBase.ExecutePostMovableFloorEnemyAttackJudgement(result);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CStart_003Eb__30_0_003Ed>(ref val2, ref this);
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

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		public Nullable loadPromise;
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass56_0 _003C_003E4__this;

			public Func<UniTask> action;

			public bool advanceRound;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
				//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
				//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				//IL_0052: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass56_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0086;
					}
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0105;
					}
					UniTask val2;
					if (!obj._003C_003E4__this.InterruptCinematicRequested)
					{
						val2 = action();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0086;
					}
					goto end_IL_000e;
					IL_0105:
					val.GetResult();
					goto end_IL_000e;
					IL_0086:
					val.GetResult();
					if (!obj._003C_003E4__this.InterruptCinematicRequested && advanceRound)
					{
						val2 = obj._003C_003E4__this.RoundManager.RunResolutionPhaseAsync();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_0105;
					}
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
		private struct _003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass56_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0024: Unknown result type (might be due to invalid IL or missing references)
				//IL_0038: Unknown result type (might be due to invalid IL or missing references)
				//IL_0039: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass56_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj.mainController.PlayHintInteractAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed>(ref val2, ref this);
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

		public WuWaGoGameModeBase _003C_003E4__this;

		public MainControlRoleController mainController;

		public Func<UniTask> _003C_003E9__4;

		[AsyncStateMachine(typeof(_003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed))]
		internal UniTask _003CPlayPlayTipCinematicAsync_003Eb__0(Func<UniTask> action, bool advanceRound)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.action = action;
			obj.advanceRound = advanceRound;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed))]
		internal UniTask _003CPlayPlayTipCinematicAsync_003Eb__4()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_1
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass56_1 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_007f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0084: Unknown result type (might be due to invalid IL or missing references)
				//IL_008b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0046: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				//IL_004f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_0069: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass56_1 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj.runHintStep([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass56_0._003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec__DisplayClass56_0._003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed obj2 = default;
							obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj2._003C_003E4__this = obj.CS_0024_003C_003E8__locals1;
							obj2._003C_003E1__state = -1;
							obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass56_0._003C_003CPlayPlayTipCinematicAsync_003Eb__4_003Ed>(ref obj2);
							return obj2._003C_003Et__builder.Task;
						}, arg2: false);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed>(ref val2, ref this);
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

		public Func<Func<UniTask>, bool, UniTask> runHintStep;

		public _003C_003Ec__DisplayClass56_0 CS_0024_003C_003E8__locals1;

		public Func<UniTask> _003C_003E9__1;

		[AsyncStateMachine(typeof(_003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed))]
		internal UniTask _003CPlayPlayTipCinematicAsync_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass56_2
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass56_2 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_007a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0081: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_005e: Unknown result type (might be due to invalid IL or missing references)
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass56_2 CS_0024_003C_003E8__locals2 = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals2.runHintStep([AsyncStateMachine(typeof(_003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0031: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}, arg2: true);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed>(ref val2, ref this);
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
		private struct _003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass56_2 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_005f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0064: Unknown result type (might be due to invalid IL or missing references)
				//IL_006b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0048: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass56_2 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj.CS_0024_003C_003E8__locals2.CS_0024_003C_003E8__locals1.mainController.PlayHintMoveAsync(obj.coordinate);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed>(ref val2, ref this);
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

		public Vector coordinate;

		public _003C_003Ec__DisplayClass56_1 CS_0024_003C_003E8__locals2;

		public Func<UniTask> _003C_003E9__3;

		[AsyncStateMachine(typeof(_003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed))]
		internal UniTask _003CPlayPlayTipCinematicAsync_003Eb__2()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed))]
		internal UniTask _003CPlayPlayTipCinematicAsync_003Eb__3()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayPlayTipCinematicAsync_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddRolePetrifyEffect_003Ed__99 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				BP_WuWaGo_C setting = WuWaGoGlobal.Setting;
				if (setting != null)
				{
					List<UniTask> list = new List<UniTask>();
					List<WuWaGoRole>.Enumerator enumerator = wuWaGoGameModeBase.GameData.AllRoles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WuWaGoRole current = enumerator.Current;
							list.Add(current.ApplyPetrifyMaterial(setting));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddRolePetrifyEffect_003Ed__99>(ref val, ref this);
						return;
					}
					goto IL_00c8;
				}
				goto end_IL_000e;
				IL_00c8:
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
	private struct _003CCreateAllAppliques_003Ed__93 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameData gameData;

		private WuWaGoGameData _003C_003E7__wrap1;

		private Awaiter<UStaticMesh> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				Awaiter<UStaticMesh> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0164;
					}
					UStaticMesh? planeMeshCache = gameData.PlaneMeshCache;
					if (planeMeshCache != null && ((UnrealObject)planeMeshCache).IsValid())
					{
						goto IL_00ab;
					}
					_003C_003E7__wrap1 = gameData;
					val2 = LoadPlaneMesh().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UStaticMesh>, _003CCreateAllAppliques_003Ed__93>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				UStaticMesh result = val2.GetResult();
				_003C_003E7__wrap1.PlaneMeshCache = result;
				_003C_003E7__wrap1 = null;
				goto IL_00ab;
				IL_0164:
				val.GetResult();
				goto end_IL_0007;
				IL_00ab:
				List<UniTask> list = new List<UniTask>();
				Dictionary<string, WuWaGoGrid>.Enumerator enumerator = gameData.Girds.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						var (_, wuWaGoGrid2) = enumerator.Current;
						list.Add(UniTask<bool>.op_Implicit(wuWaGoGrid2.Create()));
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
				UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllAppliques_003Ed__93>(ref val, ref this);
					return;
				}
				goto IL_0164;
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
	private struct _003CCreateAllRoles_003Ed__95 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameData gameData;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<WuWaGoRole>.Enumerator enumerator = gameData.AllRoles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WuWaGoRole current = enumerator.Current;
							list.Add(UniTask<bool>.op_Implicit(current.Create()));
							WuWaGoGrid grid = WuWaGoModel.Instance.GetGrid(current.Coordinate);
							if (grid == null)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("coordinate", current.Coordinate);
								buffer[1] = ("roleType", current.Type);
								instance.Error((ELogModule)351, (ELogAuthor)19, "角色所在的grid不存在", (ReadOnlySpan<(string, object)>)buffer);
							}
							else
							{
								current.SetStandGrid(grid);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateAllRoles_003Ed__95>(ref val2, ref this);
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
	private struct _003CDisableCurrentEntityAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private SceneTeamModel _003CsceneTeamModel_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals3;
				Awaiter<int> val;
				if (num != 0)
				{
					_003CsceneTeamModel_003E5__2 = SceneTeamModel.Instance;
					if (!_003CsceneTeamModel_003E5__2.IsTeamReady)
					{
						CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass33_0();
						CS_0024_003C_003E8__locals3.loadPromise = _003CsceneTeamModel_003E5__2.LoadTeamPromise?.Promise;
						if (CS_0024_003C_003E8__locals3.loadPromise.HasValue)
						{
							val = UniTask.WhenAny(new UniTask[2]
							{
								AwaitLoadPromise(),
								TimerSystem.Instance.Wait(5000f, (Stat)null)
							}).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CDisableCurrentEntityAsync_003Ed__33>(ref val, ref this);
								return;
							}
							goto IL_00f4;
						}
					}
					goto IL_00fc;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00f4;
				IL_00f4:
				val.GetResult();
				goto IL_00fc;
				IL_00fc:
				WorldEntity worldEntity = _003CsceneTeamModel_003E5__2.GetCurrentEntity?.Entity;
				if (worldEntity != null)
				{
					wuWaGoGameModeBase.DisabledEntity = worldEntity;
					wuWaGoGameModeBase.DisableId = ((Entity)worldEntity).Disable("WuWaGo");
				}
				[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass33_0._003C_003CDisableCurrentEntityAsync_003Eg__AwaitLoadPromise_007C0_003Ed))]
				UniTask AwaitLoadPromise()
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass33_0._003C_003CDisableCurrentEntityAsync_003Eg__AwaitLoadPromise_007C0_003Ed obj = default;
					obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
					obj._003C_003E1__state = -1;
					obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass33_0._003C_003CDisableCurrentEntityAsync_003Eg__AwaitLoadPromise_007C0_003Ed>(ref obj);
					return obj._003C_003Et__builder.Task;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CsceneTeamModel_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CsceneTeamModel_003E5__2 = null;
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
	private struct _003CExecuteImmediateMovableFloorBatch_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		public IReadOnlyList<int> pbDataIds;

		public string batchSource;

		private Awaiter<IWuWaGoMovableFloorBatchResult> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<IWuWaGoMovableFloorBatchResult> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ed;
					}
					List<MovableFloorController> movableFloorControllersByPbDataIds = wuWaGoGameModeBase.GetMovableFloorControllersByPbDataIds(pbDataIds);
					val2 = wuWaGoGameModeBase.GridMutationService.ExecuteMovableFloorBatch(movableFloorControllersByPbDataIds, batchSource).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IWuWaGoMovableFloorBatchResult>, _003CExecuteImmediateMovableFloorBatch_003Ed__81>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				IWuWaGoMovableFloorBatchResult result = val2.GetResult();
				UniTask val3 = wuWaGoGameModeBase.ExecutePostMovableFloorEnemyAttackJudgement(result);
				val = val3.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteImmediateMovableFloorBatch_003Ed__81>(ref val, ref this);
					return;
				}
				goto IL_00ed;
				IL_00ed:
				val.GetResult();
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
	private struct _003CExecutePostMovableFloorEnemyAttackJudgement_003Ed__82 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IWuWaGoMovableFloorBatchResult result;

		public WuWaGoGameModeBase _003C_003E4__this;

		private Dictionary<int, WuWaGoRoleController>.Enumerator _003C_003E7__wrap1;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0047;
				}
				if (result.Committed && result.MovedRoleIds.Count != 0)
				{
					_003C_003E7__wrap1 = wuWaGoGameModeBase.AllRoleControllers.GetEnumerator();
					goto IL_0047;
				}
				goto end_IL_000e;
				IL_0047:
				try
				{
					if (num != 0)
					{
						goto IL_00ed;
					}
					Awaiter val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
					IL_00dc:
					val.GetResult();
					if (!wuWaGoGameModeBase.ShouldStopPostMovableFloorEnemyAttackJudgement())
					{
						goto IL_00ed;
					}
					goto end_IL_000e;
					IL_00ed:
					while (_003C_003E7__wrap1.MoveNext())
					{
						_003C_003E7__wrap1.Current.Deconstruct(out int _, out WuWaGoRoleController value);
						if (!(value is IWuWaGoMonsterController wuWaGoMonsterController))
						{
							continue;
						}
						if (!wuWaGoGameModeBase.ShouldStopPostMovableFloorEnemyAttackJudgement())
						{
							UniTask val2 = wuWaGoMonsterController.ExecutePostMovableFloorAttackJudgement();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecutePostMovableFloorEnemyAttackJudgement_003Ed__82>(ref val, ref this);
								return;
							}
							goto IL_00dc;
						}
						goto end_IL_000e;
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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
	private struct _003CLoadPlaneMesh_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UStaticMesh> _003C_003Et__builder;

		private Awaiter<UStaticMesh> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UStaticMesh result;
			try
			{
				Awaiter<UStaticMesh> val;
				if (num != 0)
				{
					CustomPromise<UStaticMesh> promise = new CustomPromise<UStaticMesh>();
					ResourceSystem.Instance.LoadAsync<UStaticMesh>("/Engine/BasicShapes/Plane.Plane", (Action<UStaticMesh, string>)((UStaticMesh? res, string _) =>
					{
						promise.SetResult(res);
					}), 100, "js_undefined");
					val = promise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UStaticMesh>, _003CLoadPlaneMesh_003Ed__94>(ref val, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayPlayTipCinematicAsync_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private _003C_003Ec__DisplayClass56_1 _003C_003E8__1;

		private IReadOnlyList<IWuWaGoHintStepBase> _003Csteps_003E5__2;

		private List<IRollbackCapture> _003CpreClickCaptures_003E5__3;

		private object _003C_003E7__wrap3;

		private int _003C_003E7__wrap4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0325: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0343: Unknown result type (might be due to invalid IL or missing references)
			//IL_0345: Unknown result type (might be due to invalid IL or missing references)
			//IL_035e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0363: Unknown result type (might be due to invalid IL or missing references)
			//IL_036b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Expected Obj, but got Unknown
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c3: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				if ((uint)num <= 1u)
				{
					goto IL_00c0;
				}
				Awaiter val;
				if (num == 2)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_037a;
				}
				_003C_003Ec__DisplayClass56_0 obj = new _003C_003Ec__DisplayClass56_0();
				obj._003C_003E4__this = _003C_003E4__this;
				if (!wuWaGoGameModeBase.CinematicPlaying)
				{
					_003Csteps_003E5__2 = wuWaGoGameModeBase.CurrentHintSource?.HintSteps;
					if (_003Csteps_003E5__2 != null && _003Csteps_003E5__2.Count != 0)
					{
						obj.mainController = wuWaGoGameModeBase.GetMainControlRoleController();
						if (obj.mainController != null)
						{
							wuWaGoGameModeBase.SetCinematicPlaying(playing: true);
							wuWaGoGameModeBase.GameData.TipCount++;
							_003CpreClickCaptures_003E5__3 = CSharpScript.Game.Module.WuwaGo.Controller.RollbackManager.CaptureAllUnits(wuWaGoGameModeBase.GameData);
							_003C_003E7__wrap3 = null;
							_003C_003E7__wrap4 = 0;
							goto IL_00c0;
						}
					}
				}
				goto end_IL_000e;
				IL_037a:
				val.GetResult();
				wuWaGoGameModeBase.SetCinematicPlaying(playing: false);
				object obj2 = _003C_003E7__wrap3;
				if (obj2 != null)
				{
					ExceptionDispatchInfo.Capture((obj2 as Exception) ?? throw obj2).Throw();
				}
				_003C_003E7__wrap3 = null;
				goto end_IL_000e;
				IL_00c0:
				UniTask val2;
				try
				{
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02f8;
						}
						_003C_003E8__1 = new _003C_003Ec__DisplayClass56_1();
						_003C_003E8__1.CS_0024_003C_003E8__locals1 = obj;
						IReadOnlyList<IRollbackCapture> savePointSnapshot = wuWaGoGameModeBase.RollbackManager.GetSavePointSnapshot();
						if (savePointSnapshot == null)
						{
							goto IL_0158;
						}
						val2 = wuWaGoGameModeBase.RollbackManager.RestoreCapturesAsync(savePointSnapshot);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPlayTipCinematicAsync_003Ed__56>(ref val, ref this);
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
					goto IL_0158;
					IL_02f8:
					val.GetResult();
					_003C_003E8__1 = null;
					goto end_IL_00c0;
					IL_0158:
					UniTask val3 = UniTask.CompletedTask;
					_003C_003E8__1.runHintStep = [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass56_0._003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed))] (Func<UniTask> action, bool advanceRound) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0041: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass56_0._003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed obj4 = default;
						obj4._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj4._003C_003E4__this = _003C_003E8__1.CS_0024_003C_003E8__locals1;
						obj4.action = action;
						obj4.advanceRound = advanceRound;
						obj4._003C_003E1__state = -1;
						obj4._003C_003Et__builder.Start<_003C_003Ec__DisplayClass56_0._003C_003CPlayPlayTipCinematicAsync_003Eb__0_003Ed>(ref obj4);
						return obj4._003C_003Et__builder.Task;
					};
					IEnumerator<IWuWaGoHintStepBase> enumerator = _003Csteps_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							IWuWaGoHintStepBase current = enumerator.Current;
							if ((int)current.Type == 0)
							{
								_003C_003Ec__DisplayClass56_2 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass56_2();
								CS_0024_003C_003E8__locals6.CS_0024_003C_003E8__locals2 = _003C_003E8__1;
								IWuWaGoHintStepMove val4 = (IWuWaGoHintStepMove)current;
								CS_0024_003C_003E8__locals6.coordinate = Vector.Create();
								CS_0024_003C_003E8__locals6.coordinate.X = val4.Position.X.GetValueOrDefault();
								CS_0024_003C_003E8__locals6.coordinate.Y = val4.Position.Y.GetValueOrDefault();
								CS_0024_003C_003E8__locals6.coordinate.Z = val4.Position.Z.GetValueOrDefault();
								val3 = UniTaskExtensions.ContinueWith(val3, (Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass56_2._003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed))] () =>
								{
									//IL_0002: Unknown result type (might be due to invalid IL or missing references)
									//IL_0007: Unknown result type (might be due to invalid IL or missing references)
									//IL_0031: Unknown result type (might be due to invalid IL or missing references)
									_003C_003Ec__DisplayClass56_2._003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed obj4 = default;
									obj4._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
									obj4._003C_003E4__this = CS_0024_003C_003E8__locals6;
									obj4._003C_003E1__state = -1;
									obj4._003C_003Et__builder.Start<_003C_003Ec__DisplayClass56_2._003C_003CPlayPlayTipCinematicAsync_003Eb__2_003Ed>(ref obj4);
									return obj4._003C_003Et__builder.Task;
								}));
							}
							else
							{
								val3 = UniTaskExtensions.ContinueWith(val3, (Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass56_1._003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed))] () =>
								{
									//IL_0002: Unknown result type (might be due to invalid IL or missing references)
									//IL_0007: Unknown result type (might be due to invalid IL or missing references)
									//IL_0031: Unknown result type (might be due to invalid IL or missing references)
									_003C_003Ec__DisplayClass56_1._003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed obj4 = default;
									obj4._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
									obj4._003C_003E4__this = _003C_003E8__1;
									obj4._003C_003E1__state = -1;
									obj4._003C_003Et__builder.Start<_003C_003Ec__DisplayClass56_1._003C_003CPlayPlayTipCinematicAsync_003Eb__1_003Ed>(ref obj4);
									return obj4._003C_003Et__builder.Task;
								}));
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPlayTipCinematicAsync_003Ed__56>(ref val, ref this);
						return;
					}
					goto IL_02f8;
					end_IL_00c0:;
				}
				catch (object obj3)
				{
					_003C_003E7__wrap3 = obj3;
				}
				val2 = wuWaGoGameModeBase.RollbackManager.RestoreCapturesAsync(_003CpreClickCaptures_003E5__3);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 2);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPlayTipCinematicAsync_003Ed__56>(ref val, ref this);
					return;
				}
				goto IL_037a;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Csteps_003E5__2 = null;
				_003CpreClickCaptures_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Csteps_003E5__2 = null;
			_003CpreClickCaptures_003E5__3 = null;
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
	private struct _003CPreloadBpClass_003Ed__96 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CPreloadBpClass_003Eb__96_0_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0029: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CPreloadBpClass_003Eb__96_0_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CPreloadBpClass_003Eb__96_0_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						})),
						UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CPreloadBpClass_003Eb__96_1_003Ed))] () =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0029: Unknown result type (might be due to invalid IL or missing references)
							_003C_003Ec._003C_003CPreloadBpClass_003Eb__96_1_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CPreloadBpClass_003Eb__96_1_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}))
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPreloadBpClass_003Ed__96>(ref val2, ref this);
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
	private struct _003CRollbackToLastStepAsync_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (!wuWaGoGameModeBase.IsDamageBatchActive())
				{
					wuWaGoGameModeBase.GameData.BackCount++;
					UniTask val2 = wuWaGoGameModeBase.RollbackManager.RollbackToLastStepAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRollbackToLastStepAsync_003Ed__58>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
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
	private struct _003CRollbackToSavePointAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008a;
				}
				if (!wuWaGoGameModeBase.IsDamageBatchActive())
				{
					wuWaGoGameModeBase.GameData.ResetCount++;
					UniTask val2 = wuWaGoGameModeBase.RollbackManager.RollbackToSavePointAsync();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRollbackToSavePointAsync_003Ed__59>(ref val, ref this);
						return;
					}
					goto IL_008a;
				}
				goto end_IL_000e;
				IL_008a:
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
	private struct _003CRunDeathSequenceAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private CustomPromise<UniTaskVoid> _003Cpromise_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UniTaskVoid> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter<UniTaskVoid> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0108;
					}
					_003Cpromise_003E5__2 = new CustomPromise<UniTaskVoid>();
					wuWaGoGameModeBase.DeathPopupClosedPromise = _003Cpromise_003E5__2;
					UiManager.Instance.OpenView(EUiViewName.WuWaGoPopupView);
					if (wuWaGoGameModeBase.RollbackManager == null)
					{
						goto IL_00ab;
					}
					UniTask val2 = wuWaGoGameModeBase.RollbackManager.RollbackToLastStepAsync();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunDeathSequenceAsync_003Ed__47>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				goto IL_00ab;
				IL_0108:
				val.GetResult();
				goto end_IL_000e;
				IL_00ab:
				val = _003Cpromise_003E5__2.Promise.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CRunDeathSequenceAsync_003Ed__47>(ref val, ref this);
					return;
				}
				goto IL_0108;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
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
	private struct _003CRunDeathSequenceWithResetAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = wuWaGoGameModeBase.RunDeathSequenceAsync();
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunDeathSequenceWithResetAsync_003Ed__46>(ref val2, ref this);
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
						wuWaGoGameModeBase.DeathSequenceActiveInner = false;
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
	private struct _003CStart_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		public WuWaGoGameData gameData;

		private Awaiter _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_022f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0309: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0143: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase CS_0024_003C_003E8__locals20 = _003C_003E4__this;
			bool result;
			try
			{
				UniTask val3;
				Awaiter val;
				Awaiter<int?> val2;
				switch (num)
				{
				default:
					CS_0024_003C_003E8__locals20.GameData = gameData;
					CS_0024_003C_003E8__locals20.GridMutationService = new WuWaGoGridMutationService(gameData);
					CS_0024_003C_003E8__locals20.GameplayEntityLinkServiceInner = new GameplayEntityLinkService(gameData);
					CS_0024_003C_003E8__locals20.RollbackManager = new RollbackManager(CS_0024_003C_003E8__locals20, gameData);
					CS_0024_003C_003E8__locals20.CreateAllGridControllers(gameData);
					val3 = CS_0024_003C_003E8__locals20.CreateAllAppliques(gameData);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_00d6;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d6;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013b;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_019a;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0245;
				case 4:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bb;
				case 5:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_019a:
					val.GetResult();
					CS_0024_003C_003E8__locals20.RoundManager.Init(gameData, CS_0024_003C_003E8__locals20.GridMutationService, [AsyncStateMachine(typeof(_003C_003CStart_003Eb__30_0_003Ed))] (IWuWaGoMovableFloorBatchResult result2) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003CStart_003Eb__30_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals20;
						obj.result = result2;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003CStart_003Eb__30_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					CS_0024_003C_003E8__locals20.AddEventListeners();
					CS_0024_003C_003E8__locals20.CreateAllRoleControllers(gameData);
					CS_0024_003C_003E8__locals20.CreateAllEntityControllers(gameData);
					gameData.UnlockAllEntities();
					val3 = CS_0024_003C_003E8__locals20.DisableCurrentEntityAsync();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0245;
					IL_00d6:
					val.GetResult();
					val3 = CS_0024_003C_003E8__locals20.CreateAllRoles(gameData);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_013b;
					IL_02bb:
					val2.GetResult();
					val3 = CS_0024_003C_003E8__locals20.AddRolePetrifyEffect();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 5);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__30>(ref val, ref this);
						return;
					}
					break;
					IL_013b:
					val.GetResult();
					val3 = CS_0024_003C_003E8__locals20.PreloadBpClass();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStart_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_019a;
					IL_0245:
					val.GetResult();
					val2 = UiManager.Instance.OpenViewAsync(EUiViewName.WuWaGoView).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CStart_003Ed__30>(ref val2, ref this);
						return;
					}
					goto IL_02bb;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals20.InitCurrentHintSource();
				CS_0024_003C_003E8__locals20.RefreshPlayTipAvailable();
				result = CS_0024_003C_003E8__locals20.OnStart();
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
	private struct _003CWaitPlayIntroAsync_003Ed__100 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGameModeBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGameModeBase wuWaGoGameModeBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<WuWaGoRole>.Enumerator enumerator = wuWaGoGameModeBase.GameData.AllRoles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							WuWaGoRole current = enumerator.Current;
							list.Add(current.PlayPetrifyDissolve());
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitPlayIntroAsync_003Ed__100>(ref val2, ref this);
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

	private const string WUWAGO = "WuWaGo";

	private const int DISABLE_ENTITY_WAIT_TIMEOUT_MS = 5000;

	protected readonly RoundManager RoundManager = new RoundManager();

	private RollbackManager RollbackManager;

	protected WuWaGoGameData GameData;

	private WuWaGoGridMutationService GridMutationService;

	private IGameplayEntityLinkService GameplayEntityLinkServiceInner;

	private readonly Dictionary<int, WuWaGoRoleController> AllRoleControllers = new Dictionary<int, WuWaGoRoleController>();

	private readonly HashSet<WuWaGoRoleController> DeactivatedDeadRoleControllers = new HashSet<WuWaGoRoleController>();

	private readonly Dictionary<int, GameplayEntityControllerBase> AllEntityControllers = new Dictionary<int, GameplayEntityControllerBase>();

	private readonly Dictionary<int, WuWaGoGridController> AllGridControllers = new Dictionary<int, WuWaGoGridController>();

	private readonly HashSet<IExecutableUnit> TickListeners = new HashSet<IExecutableUnit>();

	private bool LastEmittedPlayTipAvailable;

	private WuWaGoTraversalGridEntity? CurrentHintSource;

	private bool CinematicPlaying;

	private bool InterruptCinematicRequested;

	private WorldEntity? DisabledEntity;

	private int DisableId;

	private CustomPromise<UniTaskVoid>? DeathPopupClosedPromise;

	private bool DeathSequenceActiveInner;

	private readonly Dictionary<string, int> ActiveDamageBatchReasons = new Dictionary<string, int>();

	private int? PendingMainRoleDeadId;

	public WuWaGoGameData RuntimeGameData => GameData;

	public IGameplayEntityLinkService GameplayEntityLinkService => GameplayEntityLinkServiceInner;

	public bool IsCinematicPlaying => CinematicPlaying;

	public bool IsDeathSequenceActive => DeathSequenceActiveInner;

	public bool IsRollbackRestoring => RollbackManager.IsRestoring;

	[AsyncStateMachine(typeof(_003CStart_003Ed__30))]
	public UniTask<bool> Start(WuWaGoGameData gameData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CStart_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.gameData = gameData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStart_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool End()
	{
		WuWaGoTimeStop.CancelAll("GameMode.End");
		try
		{
			UiManager.Instance.CloseView(EUiViewName.WuWaGoView);
			EnableDisabledEntity();
			RemoveEventListeners();
			CancelPendingDeathPopupWait();
			DeathSequenceActiveInner = false;
			ActiveDamageBatchReasons.Clear();
			PendingMainRoleDeadId = null;
			DestroyAllDeactivatedRoleControllers();
			int key;
			foreach (KeyValuePair<int, WuWaGoRoleController> allRoleController in AllRoleControllers)
			{
				allRoleController.Deconstruct(out key, out var value);
				value.Destroy();
			}
			AllRoleControllers.Clear();
			foreach (KeyValuePair<int, GameplayEntityControllerBase> allEntityController in AllEntityControllers)
			{
				allEntityController.Deconstruct(out key, out var value2);
				value2.Destroy();
			}
			AllEntityControllers.Clear();
			TickListeners.Clear();
			RollbackManager.Clear();
			RoundManager.Clear();
			AllGridControllers.Clear();
			DestroyAllRuntimeActors();
			RollbackManager = null;
			GridMutationService = null;
			GameplayEntityLinkServiceInner = null;
			return OnEnd();
		}
		finally
		{
			WuWaGoTimeStop.Clear();
		}
	}

	public void Tick(float delta)
	{
		RollbackManager.TickYield();
		if (!RollbackManager.IsRestoring)
		{
			OnTick(delta);
			TickRegisteredListeners(delta);
		}
	}

	[AsyncStateMachine(typeof(_003CDisableCurrentEntityAsync_003Ed__33))]
	private UniTask DisableCurrentEntityAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDisableCurrentEntityAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDisableCurrentEntityAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void EnableDisabledEntity()
	{
		if (DisabledEntity != null)
		{
			((Entity)DisabledEntity).Enable(DisableId, "WuWaGo");
			DisabledEntity = null;
			DisableId = 0;
		}
	}

	protected abstract bool OnStart();

	protected virtual void OnTick(float delta)
	{
	}

	protected abstract bool OnEnd();

	private void AddEventListeners()
	{
		EventSystem.Instance.Add<int>(EEventName.OnWuWaGoRoleDead, OnRoleDead);
		EventSystem.Instance.Add<bool, string>(EEventName.OnWuWaGoDamageBatchStateChanged, OnDamageBatchStateChanged);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnAnyViewClose);
		EventSystem.Instance.Add<AActor, int>(EEventName.OnAnimNotifyMaterialControllerHandleAdded, OnAnimNotifyMaterialHandleAdded);
	}

	private void RemoveEventListeners()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnWuWaGoRoleDead, OnRoleDead);
		EventSystem.Instance.Remove<bool, string>(EEventName.OnWuWaGoDamageBatchStateChanged, OnDamageBatchStateChanged);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnAnyViewClose);
		EventSystem.Instance.Remove<AActor, int>(EEventName.OnAnimNotifyMaterialControllerHandleAdded, OnAnimNotifyMaterialHandleAdded);
	}

	private void OnAnimNotifyMaterialHandleAdded(AActor actor, int handle)
	{
		foreach (var (_, wuWaGoRoleController2) in AllRoleControllers)
		{
			if ((object)wuWaGoRoleController2.BaseRole.GetActorAsObject() == actor)
			{
				wuWaGoRoleController2.BaseRole.AddMaterialHandle(handle);
				break;
			}
		}
	}

	private void OnRoleDead(int roleId)
	{
		if (!AllRoleControllers.TryGetValue(roleId, out WuWaGoRoleController value) || (CinematicPlaying && !value.BaseRole.IsMonster))
		{
			return;
		}
		if (value.BaseRole.IsMonster)
		{
			if (!DeactivatedDeadRoleControllers.Contains(value))
			{
				DeactivateDeadRoleController(value);
				DeactivatedDeadRoleControllers.Add(value);
			}
		}
		else if (IsDamageBatchActive())
		{
			PendingMainRoleDeadId = roleId;
		}
		else
		{
			HandleMainRoleDead(value.BaseRole as WuWaGoMainControlRole);
		}
	}

	private void OnDamageBatchStateChanged(bool isActive, string reason)
	{
		if (isActive)
		{
			ActiveDamageBatchReasons[reason] = ((!ActiveDamageBatchReasons.TryGetValue(reason, out var value)) ? 1 : (value + 1));
			return;
		}
		if (!ActiveDamageBatchReasons.TryGetValue(reason, out var value2))
		{
			Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "收到未开始的批处理伤害机关结束事件", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
			return;
		}
		if (value2 <= 1)
		{
			ActiveDamageBatchReasons.Remove(reason);
		}
		else
		{
			ActiveDamageBatchReasons[reason] = value2 - 1;
		}
		if (!IsDamageBatchActive())
		{
			FlushPendingMainRoleDead();
		}
	}

	public bool IsDamageBatchActive()
	{
		return ActiveDamageBatchReasons.Count > 0;
	}

	private void FlushPendingMainRoleDead()
	{
		int? pendingMainRoleDeadId = PendingMainRoleDeadId;
		if (pendingMainRoleDeadId.HasValue)
		{
			PendingMainRoleDeadId = null;
			if (AllRoleControllers.TryGetValue(pendingMainRoleDeadId.Value, out WuWaGoRoleController value) && !value.BaseRole.IsMonster && value.BaseRole.IsDead)
			{
				HandleMainRoleDead(value.BaseRole as WuWaGoMainControlRole);
			}
		}
	}

	private void HandleMainRoleDead(WuWaGoMainControlRole mainRole)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (!DeathSequenceActiveInner)
		{
			mainRole.DeathCount++;
			RefreshPlayTipAvailable();
			RollbackManager.FlushPendingPlayerActionTracking();
			DeathSequenceActiveInner = true;
			UniTaskExtensions.Forget(RunDeathSequenceWithResetAsync());
		}
	}

	[AsyncStateMachine(typeof(_003CRunDeathSequenceWithResetAsync_003Ed__46))]
	private UniTask RunDeathSequenceWithResetAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunDeathSequenceWithResetAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunDeathSequenceWithResetAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunDeathSequenceAsync_003Ed__47))]
	private UniTask RunDeathSequenceAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunDeathSequenceAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunDeathSequenceAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnAnyViewClose(EUiViewName viewName, int viewId)
	{
		if (!(viewName != EUiViewName.WuWaGoPopupView))
		{
			CancelPendingDeathPopupWait();
		}
	}

	private void CancelPendingDeathPopupWait()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (DeathPopupClosedPromise != null)
		{
			DeathPopupClosedPromise.SetResult(default(UniTaskVoid));
			DeathPopupClosedPromise = null;
		}
	}

	private void DeactivateDeadRoleController(WuWaGoRoleController controller)
	{
		RoundManager.RemoveController(controller);
		TickListeners.Remove(controller);
		controller.BaseRole.SetStandGrid(null);
		controller.BaseRole.SetHiddenInGame(hidden: true);
	}

	private void DestroyAllDeactivatedRoleControllers()
	{
		foreach (WuWaGoRoleController deactivatedDeadRoleController in DeactivatedDeadRoleControllers)
		{
			DestroyDeactivatedRoleController(deactivatedDeadRoleController);
		}
		DeactivatedDeadRoleControllers.Clear();
	}

	private void DestroyDeactivatedRoleController(WuWaGoRoleController controller)
	{
		WuWaGoRole baseRole = controller.BaseRole;
		AllRoleControllers.Remove(baseRole.Id);
		TickListeners.Remove(controller);
		GameData.RemoveRole(baseRole);
		controller.Destroy();
	}

	public void RestoreDeactivatedRoleControllersFromRollback()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (WuWaGoRoleController deactivatedDeadRoleController in DeactivatedDeadRoleControllers)
		{
			if (!deactivatedDeadRoleController.BaseRole.IsDead)
			{
				ERoundStep roleStep = GetRoleStep(deactivatedDeadRoleController.BaseRole.Type);
				RoundManager.RegisterUnit(roleStep, deactivatedDeadRoleController);
				TryRegisterTick(deactivatedDeadRoleController);
				deactivatedDeadRoleController.BaseRole.SetHiddenInGame(hidden: false);
				DeactivatedDeadRoleControllers.Remove(deactivatedDeadRoleController);
			}
		}
		foreach (var (_, wuWaGoRoleController2) in AllRoleControllers)
		{
			if (wuWaGoRoleController2.BaseRole.IsMonster && !DeactivatedDeadRoleControllers.Contains(wuWaGoRoleController2) && wuWaGoRoleController2.BaseRole.IsDead)
			{
				DeactivateDeadRoleController(wuWaGoRoleController2);
				DeactivatedDeadRoleControllers.Add(wuWaGoRoleController2);
			}
		}
	}

	public void NotifyAllControllersRollbackRestore()
	{
		int key;
		foreach (KeyValuePair<int, WuWaGoRoleController> allRoleController in AllRoleControllers)
		{
			allRoleController.Deconstruct(out key, out var value);
			value.OnRollbackRestore();
		}
		foreach (KeyValuePair<int, GameplayEntityControllerBase> allEntityController in AllEntityControllers)
		{
			allEntityController.Deconstruct(out key, out var value2);
			value2.OnRollbackRestore();
		}
	}

	public void NotifyGameplayEntityLinkServiceRollbackRestore()
	{
		GameplayEntityLinkServiceInner.OnRollbackRestore();
	}

	[AsyncStateMachine(typeof(_003CPlayPlayTipCinematicAsync_003Ed__56))]
	public UniTask PlayPlayTipCinematicAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPlayTipCinematicAsync_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPlayTipCinematicAsync_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestInterruptPlayTipCinematic()
	{
		if (CinematicPlaying)
		{
			InterruptCinematicRequested = true;
		}
	}

	[AsyncStateMachine(typeof(_003CRollbackToLastStepAsync_003Ed__58))]
	public UniTask RollbackToLastStepAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRollbackToLastStepAsync_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRollbackToLastStepAsync_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRollbackToSavePointAsync_003Ed__59))]
	public UniTask RollbackToSavePointAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRollbackToSavePointAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRollbackToSavePointAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void NotifyArrivedSavePoint(WuWaGoGrid grid)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (!CinematicPlaying)
		{
			WuWaGoGameplayEntityBase gameplayEntityByPbDataId = GameData.GetGameplayEntityByPbDataId(grid.EntityPbDataId);
			CurrentHintSource = gameplayEntityByPbDataId as WuWaGoTraversalGridEntity;
			if ((int)grid.EntityType.GetValueOrDefault() == 7)
			{
				RollbackManager.ResetForSavePoint();
				DestroyAllDeactivatedRoleControllers();
			}
			RefreshPlayTipAvailable();
		}
	}

	public bool IsRollbackAvailable()
	{
		if (!IsDamageBatchActive())
		{
			return RollbackManager.IsAvailable;
		}
		return false;
	}

	public bool CanUsePlayTip()
	{
		if (!IsCinematicPlaying && !IsDamageBatchActive() && !IsDeathSequenceActive && !IsRollbackRestoring)
		{
			return GameData.MainControlRole?.IsAcceptingInput ?? false;
		}
		return false;
	}

	public bool CanExecuteGameplayEntityAction()
	{
		if (!IsDeathSequenceActive && !IsRollbackRestoring)
		{
			return !RoundManager.ShouldAbortCurrentRound();
		}
		return false;
	}

	public void OnRollbackTriggered()
	{
		WuWaGoTimeStop.CancelAll("WuWaGo.Rollback");
		RoundManager.ResetForRollback();
	}

	public void ResetPlayerActionCaptures()
	{
		RollbackManager.ResetPlayerActionCaptures();
	}

	public void FlushPendingPlayerActionTracking()
	{
		RollbackManager.FlushPendingPlayerActionTracking();
	}

	public void BeginPlayerActionTracking()
	{
		RollbackManager.BeginPlayerActionTracking();
	}

	public void NotifyMainControlInputAcceptingChanged(bool accept)
	{
		RollbackManager.SetAcceptingInput(accept);
		EventSystem.Instance.Emit(EEventName.OnWuWaGoMainControlInputAcceptingChanged, accept);
	}

	public void SetMainControlInputAccepting(bool accept)
	{
		GetMainControlRoleController()?.SetInputAcceptingFromExternal(accept);
	}

	private void RefreshPlayTipAvailable()
	{
		bool flag = ComputePlayTipAvailable();
		if (flag != LastEmittedPlayTipAvailable)
		{
			LastEmittedPlayTipAvailable = flag;
			EventSystem.Instance.Emit(EEventName.OnWuWaGoPlayTipAvailable, flag);
		}
	}

	private bool ComputePlayTipAvailable()
	{
		if (CinematicPlaying)
		{
			return false;
		}
		int num = GameData.MainControlRole?.DeathCount ?? 0;
		int num2 = WuWaGoGlobal.Setting?.TipButtonShowDeadCount ?? 0;
		if (num < num2)
		{
			return false;
		}
		IReadOnlyList<IWuWaGoHintStepBase> readOnlyList = CurrentHintSource?.HintSteps;
		if (readOnlyList != null)
		{
			return readOnlyList.Count > 0;
		}
		return false;
	}

	private void SetCinematicPlaying(bool playing)
	{
		if (CinematicPlaying != playing)
		{
			CinematicPlaying = playing;
			if (playing)
			{
				InterruptCinematicRequested = false;
			}
			EventSystem.Instance.Emit(EEventName.OnWuWaGoCinematicPlayingChanged, playing);
			RefreshPlayTipAvailable();
		}
	}

	private void InitCurrentHintSource()
	{
		foreach (WuWaGoGameplayEntityBase item in GameData.GetGameplayEntitiesByType((EWuWaGoEntityType)9))
		{
			if (item is WuWaGoTraversalGridEntity currentHintSource)
			{
				CurrentHintSource = currentHintSource;
				RollbackManager.CaptureSavePointSnapshot();
				break;
			}
		}
	}

	private MainControlRoleController? GetMainControlRoleController()
	{
		foreach (KeyValuePair<int, WuWaGoRoleController> allRoleController in AllRoleControllers)
		{
			allRoleController.Deconstruct(out var _, out var value);
			if (value is MainControlRoleController result)
			{
				return result;
			}
		}
		return null;
	}

	public GameplayEntityControllerBase? GetEntityControllerByPbDataId(int pbDataId)
	{
		WuWaGoGameplayEntityBase gameplayEntityByPbDataId = GameData.GetGameplayEntityByPbDataId(pbDataId);
		if (gameplayEntityByPbDataId == null)
		{
			return null;
		}
		return AllEntityControllers.GetValueOrDefault(gameplayEntityByPbDataId.Id);
	}

	public WuWaGoRoleController? GetRoleController(int roleId)
	{
		return AllRoleControllers.GetValueOrDefault(roleId);
	}

	public WuWaGoGridController? GetGridControllerById(int gridId)
	{
		return AllGridControllers.GetValueOrDefault(gridId);
	}

	public void NotifyMoveMonsterActed()
	{
		RoundManager.NotifyMoveMonsterActed();
	}

	[AsyncStateMachine(typeof(_003CExecuteImmediateMovableFloorBatch_003Ed__81))]
	public UniTask ExecuteImmediateMovableFloorBatch(IReadOnlyList<int> pbDataIds, string batchSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteImmediateMovableFloorBatch_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pbDataIds = pbDataIds;
		obj.batchSource = batchSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteImmediateMovableFloorBatch_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecutePostMovableFloorEnemyAttackJudgement_003Ed__82))]
	public UniTask ExecutePostMovableFloorEnemyAttackJudgement(IWuWaGoMovableFloorBatchResult result)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePostMovableFloorEnemyAttackJudgement_003Ed__82 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.result = result;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePostMovableFloorEnemyAttackJudgement_003Ed__82>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool ShouldStopPostMovableFloorEnemyAttackJudgement()
	{
		WuWaGoMainControlRole mainControlRole = GameData.MainControlRole;
		if (mainControlRole == null || mainControlRole.IsDead)
		{
			return true;
		}
		return GameData.GetGridById(mainControlRole.StandGridId)?.IsEndPoint ?? false;
	}

	private void CreateAllRoleControllers(WuWaGoGameData gameData)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		foreach (WuWaGoRole allRole in gameData.AllRoles)
		{
			WuWaGoRoleController wuWaGoRoleController = CreateRoleController(allRole);
			if (wuWaGoRoleController != null)
			{
				wuWaGoRoleController.Create();
				AllRoleControllers.Add(allRole.Id, wuWaGoRoleController);
				ERoundStep roleStep = GetRoleStep(allRole.Type);
				RoundManager.RegisterUnit(roleStep, wuWaGoRoleController);
				TryRegisterTick(wuWaGoRoleController);
			}
		}
	}

	private WuWaGoRoleController? CreateRoleController(WuWaGoRole role)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		EWuWaGoRoleType type = role.Type;
		switch ((int)type)
		{
		case 0:
			return new MainControlRoleController(role, GameData, this);
		case 1:
			if (role is WuWaGoStaticMonster role3)
			{
				return new StaticMonsterController(role3, GameData, this);
			}
			return null;
		case 2:
			if (role is WuWaGoMoveMonster role2)
			{
				return new MoveMonsterController(role2, GameData, this);
			}
			return null;
		default:
			return null;
		}
	}

	private void CreateAllEntityControllers(WuWaGoGameData gameData)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		foreach (var (_, wuWaGoGameplayEntityBase2) in gameData.AllGameplayEntities)
		{
			GameplayEntityControllerBase gameplayEntityControllerBase = CreateEntityController(wuWaGoGameplayEntityBase2);
			if (gameplayEntityControllerBase != null && gameplayEntityControllerBase.Create())
			{
				AllEntityControllers.Add(wuWaGoGameplayEntityBase2.Id, gameplayEntityControllerBase);
				ERoundStep? entityStep = GetEntityStep(wuWaGoGameplayEntityBase2.EntityType);
				if (entityStep.HasValue)
				{
					RoundManager.RegisterUnit(entityStep.Value, gameplayEntityControllerBase);
				}
				TryRegisterTick(gameplayEntityControllerBase);
			}
		}
	}

	private GameplayEntityControllerBase? CreateEntityController(WuWaGoGameplayEntityBase entity)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected I4, but got Unknown
		EWuWaGoEntityType entityType = entity.EntityType;
		switch (entityType - 1)
		{
		case 4:
			return new SpikeTrapController(entity, GameData, this);
		case 5:
			return new BowTrapController(entity, GameData, this);
		case 3:
			return new GearTrapController(entity, GameData, this);
		case 2:
			return new PressureTriggerController(entity, GameData, this);
		case 1:
			return new PullRodController(entity, GameData, this);
		case 0:
			return new MovableFloorController(entity, GameData, this);
		case 6:
		case 7:
		case 8:
			return new TraversalGridController(entity, GameData, this);
		default:
			return null;
		}
	}

	private void CreateAllGridControllers(WuWaGoGameData gameData)
	{
		AllGridControllers.Clear();
		foreach (var (_, wuWaGoGrid2) in gameData.Girds)
		{
			AllGridControllers.Add(wuWaGoGrid2.Id, new WuWaGoGridController(wuWaGoGrid2));
		}
	}

	private void TryRegisterTick(IExecutableUnit controller)
	{
		if (controller.GetType().GetField("EnableTick", BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)?.GetValue(null) as bool? == true)
		{
			TickListeners.Add(controller);
		}
	}

	private void TickRegisteredListeners(float delta)
	{
		foreach (IExecutableUnit tickListener in TickListeners)
		{
			tickListener.OnTick(delta);
		}
	}

	private ERoundStep GetRoleStep(EWuWaGoRoleType roleType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)roleType != 0)
		{
			if (roleType - 1 <= 1)
			{
				return ERoundStep.MonsterAction;
			}
			return ERoundStep.MonsterAction;
		}
		return ERoundStep.PlayerAction;
	}

	private ERoundStep? GetEntityStep(EWuWaGoEntityType entityType)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected I4, but got Unknown
		return (entityType - 1) switch
		{
			4 => (ERoundStep?)ERoundStep.SpikeTrap, 
			2 => ERoundStep.PressureTrigger, 
			5 => ERoundStep.BowTrap, 
			0 => ERoundStep.MovableFloor, 
			3 => ERoundStep.GearTrap, 
			_ => null, 
		};
	}

	[AsyncStateMachine(typeof(_003CCreateAllAppliques_003Ed__93))]
	private UniTask CreateAllAppliques(WuWaGoGameData gameData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllAppliques_003Ed__93 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.gameData = gameData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllAppliques_003Ed__93>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadPlaneMesh_003Ed__94))]
	private static UniTask<UStaticMesh> LoadPlaneMesh()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPlaneMesh_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UStaticMesh>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPlaneMesh_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCreateAllRoles_003Ed__95))]
	private UniTask CreateAllRoles(WuWaGoGameData gameData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateAllRoles_003Ed__95 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.gameData = gameData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateAllRoles_003Ed__95>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadBpClass_003Ed__96))]
	private UniTask PreloadBpClass()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadBpClass_003Ed__96 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadBpClass_003Ed__96>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void DestroyAllRuntimeActors()
	{
		foreach (WuWaGoRole allRole in GameData.AllRoles)
		{
			allRole.Destroy();
		}
		foreach (KeyValuePair<string, WuWaGoGrid> gird in GameData.Girds)
		{
			gird.Deconstruct(out var _, out var value);
			value.Destroy();
		}
		foreach (var (_, wuWaGoGameplayEntityBase2) in GameData.AllGameplayEntities)
		{
			wuWaGoGameplayEntityBase2.RestoreInitialStateForGameOver();
			wuWaGoGameplayEntityBase2.Destroy();
		}
	}

	private List<MovableFloorController> GetMovableFloorControllersByPbDataIds(IReadOnlyList<int> pbDataIds)
	{
		HashSet<int> hashSet = new HashSet<int>(pbDataIds);
		List<MovableFloorController> list = new List<MovableFloorController>();
		foreach (KeyValuePair<int, GameplayEntityControllerBase> allEntityController in AllEntityControllers)
		{
			allEntityController.Deconstruct(out var _, out var value);
			if (value is MovableFloorController movableFloorController && hashSet.Contains(movableFloorController.Entity.EntityPbDataId))
			{
				list.Add(movableFloorController);
			}
		}
		foreach (int pbDataId in hashSet)
		{
			if (list.Find((MovableFloorController controller) => controller.Entity.EntityPbDataId == pbDataId) == null)
			{
				Log.Instance.Warn((ELogModule)351, (ELogAuthor)19, "移动板批量执行找不到目标Controller", new ReadOnlySpan<(string, object)>(("pbDataId", (object)pbDataId)));
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CAddRolePetrifyEffect_003Ed__99))]
	private UniTask AddRolePetrifyEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddRolePetrifyEffect_003Ed__99 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddRolePetrifyEffect_003Ed__99>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitPlayIntroAsync_003Ed__100))]
	public UniTask WaitPlayIntroAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitPlayIntroAsync_003Ed__100 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitPlayIntroAsync_003Ed__100>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnEnterIntro()
	{
		foreach (KeyValuePair<int, WuWaGoRoleController> allRoleController in AllRoleControllers)
		{
			allRoleController.Deconstruct(out var _, out var value);
			value.OnPlayIntroBegin();
		}
	}

	public void OnEnterRunning()
	{
		foreach (KeyValuePair<int, WuWaGoRoleController> allRoleController in AllRoleControllers)
		{
			allRoleController.Deconstruct(out var _, out var value);
			value.OnEnterRunning();
		}
	}
}
