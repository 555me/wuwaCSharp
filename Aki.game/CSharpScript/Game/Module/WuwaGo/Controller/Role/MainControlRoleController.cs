using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.Item;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.Capability;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role;

[Controller(0)]
public class MainControlRoleController : WuWaGoRoleController<WuWaGoRole>
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass41_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CExecuteOnGrid_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<EPlayerInputActionResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass41_0 _003C_003E4__this;

			private Awaiter<EPlayerInputActionResult> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass41_0 obj = _003C_003E4__this;
				EPlayerInputActionResult result;
				try
				{
					Awaiter<EPlayerInputActionResult> val;
					if (num != 0)
					{
						val = obj._003C_003E4__this.ExecuteActionImp(obj.grid).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlayerInputActionResult>, _003C_003CExecuteOnGrid_003Eb__0_003Ed>(ref val, ref this);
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

		public MainControlRoleController _003C_003E4__this;

		public WuWaGoGrid grid;

		[AsyncStateMachine(typeof(_003C_003CExecuteOnGrid_003Eb__0_003Ed))]
		internal UniTask<EPlayerInputActionResult> _003CExecuteOnGrid_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CExecuteOnGrid_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlayerInputActionResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CExecuteOnGrid_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRunInteraction_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<EPlayerInputActionResult> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass45_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
				//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_0083: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				//IL_0092: Unknown result type (might be due to invalid IL or missing references)
				//IL_0094: Unknown result type (might be due to invalid IL or missing references)
				//IL_009b: Unknown result type (might be due to invalid IL or missing references)
				//IL_009d: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
				//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass45_0 obj = _003C_003E4__this;
				EPlayerInputActionResult result;
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f9;
					}
					WuWaGoPullRodEntity wuWaGoPullRodEntity = obj._003C_003E4__this.FindPullRodEntity(obj.grid);
					if (wuWaGoPullRodEntity != null)
					{
						UniTask val2 = obj._003C_003E4__this.PlayPullRodInteractMontage(wuWaGoPullRodEntity);
						UniTask val3 = GameplayEntityActionExecutor.ExecutePullRodImmediately(obj._003C_003E4__this.GameMode, wuWaGoPullRodEntity);
						UniTask val4 = UniTask.WhenAll(new UniTask[2] { val2, val3 });
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRunInteraction_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00f9;
					}
					Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "拉杆实体不存在", new ReadOnlySpan<(string, object)>(("gridId", (object)obj.grid.Id)));
					result = EPlayerInputActionResult.Invalid;
					goto end_IL_000e;
					IL_00f9:
					val.GetResult();
					obj._003C_003E4__this.LinkGrids = obj._003C_003E4__this.FindLinkGrid();
					result = EPlayerInputActionResult.Valid;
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

		public MainControlRoleController _003C_003E4__this;

		public WuWaGoGrid grid;

		[AsyncStateMachine(typeof(_003C_003CRunInteraction_003Eb__0_003Ed))]
		internal UniTask<EPlayerInputActionResult> _003CRunInteraction_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRunInteraction_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlayerInputActionResult>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRunInteraction_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteActionImp_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<EPlayerInputActionResult> _003C_003Et__builder;

		public WuWaGoGrid hitGrid;

		public MainControlRoleController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0179: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0147: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			EPlayerInputActionResult result;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (hitGrid.IsOccupied)
					{
						val2 = mainControlRoleController.TryAttackOnGrid(hitGrid).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteActionImp_003Ed__43>(ref val2, ref this);
							return;
						}
						goto IL_008f;
					}
					goto IL_00bf;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008f;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011d;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_011d:
					if (!val2.GetResult())
					{
						UniTask val3 = mainControlRoleController.MoveCapability.MoveToGrid(hitGrid);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteActionImp_003Ed__43>(ref val, ref this);
							return;
						}
						break;
					}
					result = EPlayerInputActionResult.Finish;
					goto end_IL_000e;
					IL_00bf:
					val2 = mainControlRoleController.TryHandleClimb(hitGrid).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecuteActionImp_003Ed__43>(ref val2, ref this);
						return;
					}
					goto IL_011d;
					IL_008f:
					if (val2.GetResult())
					{
						goto IL_00bf;
					}
					Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "攻击失败", default(ReadOnlySpan<(string, object)>));
					result = EPlayerInputActionResult.Invalid;
					goto end_IL_000e;
				}
				val.GetResult();
				result = EPlayerInputActionResult.Finish;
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
	private struct _003CExecuteOnGrid_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		public WuWaGoGrid grid;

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
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass41_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass41_0();
					CS_0024_003C_003E8__locals3._003C_003E4__this = _003C_003E4__this;
					CS_0024_003C_003E8__locals3.grid = grid;
					UniTask val = mainControlRoleController.RunPlayerInputAction([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass41_0._003C_003CExecuteOnGrid_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass41_0._003C_003CExecuteOnGrid_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlayerInputActionResult>.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass41_0._003C_003CExecuteOnGrid_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteOnGrid_003Ed__41>(ref val2, ref this);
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
	private struct _003COnBeforeAttack_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		public WuWaGoGrid targetGrid;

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
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((WuWaGoRoleController<WuWaGoRole>)mainControlRoleController).OnBeforeAttack(targetGrid);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeAttack_003Ed__30>(ref val2, ref this);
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
				mainControlRoleController.MoveCapability.FaceTowardsGrid(targetGrid);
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
	private struct _003COnExecuteAction_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UniTaskVoid> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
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
						goto IL_0104;
					}
					mainControlRoleController.LinkGrids = mainControlRoleController.FindLinkGrid();
					UniTask val2 = mainControlRoleController.ShowLinkGrids();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__29>(ref val3, ref this);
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
				mainControlRoleController.GameMode.BeginPlayerActionTracking();
				mainControlRoleController.WaitActionFinishPromise = new CustomPromise<UniTaskVoid>();
				mainControlRoleController.SetInputAccepting(accept: true);
				if (mainControlRoleController.WaitActionFinishPromise != null)
				{
					val = mainControlRoleController.WaitActionFinishPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003COnExecuteAction_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0104;
				}
				goto IL_010c;
				IL_0104:
				val.GetResult();
				goto IL_010c;
				IL_010c:
				mainControlRoleController.SetInputAccepting(accept: false);
				mainControlRoleController.ClearAllHoverEffects(immediately: true);
				mainControlRoleController.HideAllLinkGrid();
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
	private struct _003CPlayGridHoverEffect_003Ed__58 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoGrid grid;

		public MainControlRoleController _003C_003E4__this;

		private int _003Cseq_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0114;
				}
				BP_WuWaGo_C setting = WuWaGoGlobal.Setting;
				if (setting != null && ((UnrealObject)setting).IsValid())
				{
					AActor? applique = grid.Applique;
					if (applique != null && ((UnrealObject)applique).IsValid())
					{
						WuWaGoGameData gameData = WuWaGoModel.Instance.GameData;
						if (gameData.OriginTransform != null)
						{
							string path = ((FSoftObjectPtr)setting.GridHoverEffect).ToAssetPathName();
							_003Cseq_003E5__2 = ++mainControlRoleController.HoverEffectRequestSeq;
							val = WuWaGoUtil.PlayEffectAtCoordinate(path, gameData.OriginTransform, grid.Coordinate, grid.Rotator, (UObject)(object)grid.Applique).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayGridHoverEffect_003Ed__58>(ref val, ref this);
								return;
							}
							goto IL_0114;
						}
					}
				}
				goto end_IL_000e;
				IL_0114:
				int result = val.GetResult();
				if (_003Cseq_003E5__2 != mainControlRoleController.HoverEffectRequestSeq || mainControlRoleController.HoverGrid != grid)
				{
					EffectSystem.Instance.StopEffectById(result, "WuWaGo.Hover.Outdated", immediately: true);
				}
				else
				{
					mainControlRoleController.HoverEffectHandle = result;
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
	[CompilerGenerated]
	private struct _003CPlayHintInteractAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(mainControlRoleController.Role.StandGridId);
				if (gridById != null && mainControlRoleController.IsPullRodGrid(gridById))
				{
					WuWaGoPullRodEntity wuWaGoPullRodEntity = mainControlRoleController.FindPullRodEntity(gridById);
					if (wuWaGoPullRodEntity != null)
					{
						UniTask val2 = mainControlRoleController.PlayPullRodInteractMontage(wuWaGoPullRodEntity);
						UniTask val3 = GameplayEntityActionExecutor.ExecutePullRodImmediately(mainControlRoleController.GameMode, wuWaGoPullRodEntity);
						UniTask val4 = UniTask.WhenAll(new UniTask[2] { val2, val3 });
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayHintInteractAsync_003Ed__47>(ref val, ref this);
							return;
						}
						goto IL_00d1;
					}
				}
				goto end_IL_000e;
				IL_00d1:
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
	private struct _003CPlayHintMoveAsync_003Ed__46 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Vector targetCoordinate;

		public MainControlRoleController _003C_003E4__this;

		private Awaiter<EPlayerInputActionResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter<EPlayerInputActionResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00dc;
				}
				WuWaGoModel instance = WuWaGoModel.Instance;
				Vector val2 = Vector.Create();
				val2.DeepCopy(targetCoordinate);
				WuWaGoGrid grid = instance.GetGrid(val2);
				if (grid == null)
				{
					Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "播片提示步未命中格", new ReadOnlySpan<(string, object)>(("coordinate", (object)((object)targetCoordinate).ToString())));
				}
				else if (grid.Id != mainControlRoleController.Role.StandGridId)
				{
					val = mainControlRoleController.ExecuteActionImp(grid).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlayerInputActionResult>, _003CPlayHintMoveAsync_003Ed__46>(ref val, ref this);
						return;
					}
					goto IL_00dc;
				}
				goto end_IL_000e;
				IL_00dc:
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
	private struct _003CPlayPullRodInteractMontage_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoPullRodEntity pullRodEntity;

		public MainControlRoleController _003C_003E4__this;

		private UAnimMontage _003Cmontage_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00de;
				}
				_003Cmontage_003E5__2 = WuWaGoGlobal.GetMainControlPullRodMontageByState(pullRodEntity.State);
				if (_003Cmontage_003E5__2 != null)
				{
					Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
					if (mainControlRoleController.Role.IsActorValid() && pullRodEntity.IsActorValid() && originTransform != null)
					{
						Vector facingTargetWorldPosition = pullRodEntity.GetFacingTargetWorldPosition();
						if (facingTargetWorldPosition != null)
						{
							WuWaGoUtil.ComputeFaceTowardsRotations(mainControlRoleController.Role, facingTargetWorldPosition, originTransform, WorldRotationTemp, LocalRotationTemp);
							mainControlRoleController.Role.SetActorWorldRotation(WorldRotationTemp);
							mainControlRoleController.Role.SetRotator(LocalRotationTemp);
						}
					}
					if (pullRodEntity.State != EGameplayEntityState.Normal)
					{
						_ = pullRodEntity.State;
						_ = 2;
					}
					mainControlRoleController.StopPullRodInteractMontage("ReplayPullRodMontage");
					mainControlRoleController.PlayingPullRodMontage = _003Cmontage_003E5__2;
					goto IL_00de;
				}
				goto end_IL_000e;
				IL_00de:
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = WuWaGoUtil.PlayMontageOnActor(mainControlRoleController.Role, _003Cmontage_003E5__2);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayPullRodInteractMontage_003Ed__48>(ref val2, ref this);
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
					if (num < 0 && mainControlRoleController.PlayingPullRodMontage == _003Cmontage_003E5__2)
					{
						mainControlRoleController.PlayingPullRodMontage = null;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmontage_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmontage_003E5__2 = null;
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
	private struct _003CPlayRedArrowEffect_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoRole monster;

		public MainControlRoleController _003C_003E4__this;

		private int _003Cseq_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_011d;
				}
				BP_WuWaGo_C setting = WuWaGoGlobal.Setting;
				if (setting != null && ((UnrealObject)setting).IsValid())
				{
					UObject actorAsObject = monster.GetActorAsObject();
					if (monster.IsActorValid() && actorAsObject != null)
					{
						WuWaGoGameData gameData = WuWaGoModel.Instance.GameData;
						if (gameData.OriginTransform != null)
						{
							string path = ((FSoftObjectPtr)setting.GridHoverRedArrowEffect).ToAssetPathName();
							float worldHeightOffset = monster.GetCapsuleHalfHeight() * 2f;
							_003Cseq_003E5__2 = ++mainControlRoleController.RedArrowEffectRequestSeq;
							val = WuWaGoUtil.PlayEffectAtCoordinate(path, gameData.OriginTransform, monster.Coordinate, monster.Rotator, actorAsObject, worldHeightOffset).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CPlayRedArrowEffect_003Ed__61>(ref val, ref this);
								return;
							}
							goto IL_011d;
						}
					}
				}
				goto end_IL_000e;
				IL_011d:
				int result = val.GetResult();
				if (_003Cseq_003E5__2 != mainControlRoleController.RedArrowEffectRequestSeq || mainControlRoleController.RedArrowHoverMonster != monster)
				{
					EffectSystem.Instance.StopEffectById(result, "WuWaGo.RedArrow.Outdated", immediately: true);
				}
				else
				{
					mainControlRoleController.RedArrowEffectHandle = result;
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
	[CompilerGenerated]
	private struct _003CRunInteraction_003Ed__45 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		public WuWaGoGrid grid;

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
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass45_0();
					CS_0024_003C_003E8__locals3._003C_003E4__this = _003C_003E4__this;
					CS_0024_003C_003E8__locals3.grid = grid;
					UniTask val = mainControlRoleController.RunPlayerInputAction([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass45_0._003C_003CRunInteraction_003Eb__0_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass45_0._003C_003CRunInteraction_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlayerInputActionResult>.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass45_0._003C_003CRunInteraction_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunInteraction_003Ed__45>(ref val2, ref this);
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
	private struct _003CRunPlayerInputAction_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		public Func<UniTask<EPlayerInputActionResult>> action;

		private EPlayerInputActionResult _003Cresult_003E5__2;

		private Awaiter<EPlayerInputActionResult> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_004c;
				}
				Awaiter val;
				if (num == 1)
				{
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0157;
				}
				if (mainControlRoleController.IsAcceptingInput)
				{
					mainControlRoleController.StopPullRodInteractMontage("RunPlayerInputAction");
					mainControlRoleController.SetInputAccepting(accept: false);
					mainControlRoleController.HideAllLinkGrid();
					mainControlRoleController.ClearAllHoverEffects(immediately: false);
					_003Cresult_003E5__2 = EPlayerInputActionResult.Invalid;
					goto IL_004c;
				}
				goto end_IL_000e;
				IL_0157:
				val.GetResult();
				mainControlRoleController.SetInputAccepting(accept: true);
				goto end_IL_000e;
				IL_004c:
				try
				{
					Awaiter<EPlayerInputActionResult> val2;
					if (num != 0)
					{
						val2 = action().GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<EPlayerInputActionResult>, _003CRunPlayerInputAction_003Ed__42>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					EPlayerInputActionResult result = val2.GetResult();
					_003Cresult_003E5__2 = result;
				}
				finally
				{
					if (num < 0)
					{
						if (_003Cresult_003E5__2 == EPlayerInputActionResult.Invalid)
						{
							mainControlRoleController.GameMode.ResetPlayerActionCaptures();
						}
						else if (_003Cresult_003E5__2 == EPlayerInputActionResult.Valid)
						{
							mainControlRoleController.GameMode.FlushPendingPlayerActionTracking();
						}
					}
				}
				if (_003Cresult_003E5__2 != EPlayerInputActionResult.Finish)
				{
					UniTask val3 = mainControlRoleController.ShowLinkGrids();
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunPlayerInputAction_003Ed__42>(ref val, ref this);
						return;
					}
					goto IL_0157;
				}
				mainControlRoleController.FinishExecuteAction();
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
	private struct _003CShowLinkGrids_003Ed__66 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		private List<(Vector Position, Rotator Rotator)> _003CshowList_003E5__2;

		private Awaiter<AActor[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0233: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0261: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_026f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0284: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			try
			{
				Awaiter<AActor[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_02bb;
				}
				WuWaGoModel instance = WuWaGoModel.Instance;
				WuWaGoGrid gridById = instance.GetGridById(mainControlRoleController.Role.StandGridId);
				if (gridById != null)
				{
					WuWaGoGameData gameData = instance.GameData;
					_003CshowList_003E5__2 = new List<(Vector, Rotator)>();
					int? num2 = mainControlRoleController.LinkGrids?.Count;
					if (num2.HasValue && num2.GetValueOrDefault() != 0)
					{
						List<WuWaGoGrid>.Enumerator enumerator = mainControlRoleController.LinkGrids.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								WuWaGoGrid current = enumerator.Current;
								if (current.Id != mainControlRoleController.Role.StandGridId)
								{
									_003CshowList_003E5__2.Add((WuWaGoUtil.GetWorldPositionByCoordinate(gameData.OriginTransform, current.Coordinate), mainControlRoleController.CalcCanMoveTipsAppliqueWorldRotator(current, gridById, gameData.OriginTransform, Rotator.Create())));
									_003CshowList_003E5__2.Add((WuWaGoUtil.GetWorldPositionByCoordinate(gameData.OriginTransform, gridById.Coordinate), mainControlRoleController.CalcCanMoveTipsAppliqueWorldRotator(gridById, current, gameData.OriginTransform, Rotator.Create())));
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
					}
					int i;
					for (i = 0; i < _003CshowList_003E5__2.Count && i < mainControlRoleController.CanMoveTipsApplique.Count; i++)
					{
						AActor val2 = mainControlRoleController.CanMoveTipsApplique[i];
						if (((UnrealObject)val2).IsValid())
						{
							(Vector, Rotator) tuple = _003CshowList_003E5__2[i];
							val2.D_K2_SetActorLocationAndRotation(tuple.Item1.ToUeVector(false), tuple.Item2.ToUeRotator(), false, ref WorldGlobal.SweepHitResult, true);
							val2.SetActorHiddenInGame(false);
						}
					}
					List<UniTask<AActor>> list = new List<UniTask<AActor>>();
					for (int j = i; j < _003CshowList_003E5__2.Count; j++)
					{
						(Vector, Rotator) tuple2 = _003CshowList_003E5__2[j];
						list.Add(WuWaGoFactory.CreateCanMoveTipsApplique(tuple2.Item1, tuple2.Item2, gameData.PlaneMeshCache));
					}
					if (list.Count > 0)
					{
						val = UniTask.WhenAll<AActor>((IEnumerable<UniTask<AActor>>)list).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<AActor[]>, _003CShowLinkGrids_003Ed__66>(ref val, ref this);
							return;
						}
						goto IL_02bb;
					}
					goto IL_02fe;
				}
				Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "ShowLinkGrids：当前所在的Grid不存在", new ReadOnlySpan<(string, object)>(("StandGridId", (object)mainControlRoleController.Role.StandGridId)));
				mainControlRoleController.HideAllLinkGrid();
				goto end_IL_000e;
				IL_02fe:
				for (int k = _003CshowList_003E5__2.Count; k < mainControlRoleController.CanMoveTipsApplique.Count; k++)
				{
					AActor val3 = mainControlRoleController.CanMoveTipsApplique[k];
					if (((UnrealObject)val3).IsValid())
					{
						val3.SetActorHiddenInGame(true);
					}
				}
				goto end_IL_000e;
				IL_02bb:
				AActor[] result = val.GetResult();
				foreach (AActor val4 in result)
				{
					if (val4 != null && ((UnrealObject)val4).IsValid())
					{
						mainControlRoleController.CanMoveTipsApplique.Add(val4);
					}
				}
				goto IL_02fe;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CshowList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CshowList_003E5__2 = null;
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
	private struct _003CTryHandleClimb_003Ed__44 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public MainControlRoleController _003C_003E4__this;

		public WuWaGoGrid hitGrid;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Invalid comparison between Unknown and I4
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Invalid comparison between Unknown and I4
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MainControlRoleController mainControlRoleController = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
				{
					WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(mainControlRoleController.Role.StandGridId);
					if (gridById == null)
					{
						result = false;
						break;
					}
					if (hitGrid.IsOccupied && hitGrid.OccupiedUnitId != mainControlRoleController.Role.Id)
					{
						result = false;
						break;
					}
					bool flag = (int)gridById.GridShape == 0;
					bool flag2 = (int)hitGrid.GridShape == 0;
					UniTask val2;
					if (!flag & flag2)
					{
						val2 = mainControlRoleController.ClimbCapability.GroundToWall(hitGrid);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryHandleClimb_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_00f7;
					}
					if (flag && !flag2)
					{
						val2 = mainControlRoleController.ClimbCapability.WallToGround(hitGrid);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryHandleClimb_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_0173;
					}
					if (flag & flag2)
					{
						val2 = mainControlRoleController.ClimbCapability.MoveOnWall(hitGrid);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryHandleClimb_003Ed__44>(ref val, ref this);
							return;
						}
						goto IL_01eb;
					}
					result = false;
					break;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f7;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0173;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01eb;
					}
					IL_00f7:
					val.GetResult();
					result = true;
					break;
					IL_0173:
					val.GetResult();
					result = true;
					break;
					IL_01eb:
					val.GetResult();
					result = true;
					break;
				}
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

	private readonly MoveCapability MoveCapability;

	private readonly ClimbCapability ClimbCapability;

	private CustomPromise<UniTaskVoid>? WaitActionFinishPromise;

	private List<WuWaGoGrid>? LinkGrids;

	private bool IsAcceptingInput;

	private bool LastEmittedInteractionAvailable;

	private ScreenPositionTraceCapability? ScreenTrace;

	private UKuroHitResult KuroHitResult = new UKuroHitResult();

	private readonly Vector ScratchScreenPos = Vector.Create();

	private readonly Vector HitActorCoordinate = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator WorldRotationTemp = Rotator.Create();

	[StaticVariableRuleIgnore]
	private static readonly Rotator LocalRotationTemp = Rotator.Create();

	private WuWaGoGrid? HoverGrid;

	private int HoverEffectHandle;

	private int HoverEffectRequestSeq;

	private WuWaGoRole? RedArrowHoverMonster;

	private int RedArrowEffectHandle;

	private int RedArrowEffectRequestSeq;

	private readonly List<AActor> CanMoveTipsApplique = new List<AActor>();

	private readonly Vector TipsForwardTemp = Vector.Create();

	private readonly Vector TipsNormalLocalTemp = Vector.Create();

	private readonly Vector TipsNormalWorldTemp = Vector.Create();

	private readonly Vector TipsTargetWorldTemp = Vector.Create();

	private readonly Vector TipsSelfWorldTemp = Vector.Create();

	private static readonly float PullRodMontageBlendOutTime = 0.1f;

	private UAnimMontage? PlayingPullRodMontage;

	public MainControlRoleController(WuWaGoRole role, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode)
		: base(role, gameData, gameMode)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		MoveCapability = new MoveCapability(role);
		ClimbCapability = new ClimbCapability(role);
		ScreenTrace = new ScreenPositionTraceCapability();
		ScreenTrace.GetLineTrace(bIsSingle: false, KuroTraceTypeQuery.AcrossBlock);
		ScreenTrace.Activate();
	}

	protected override bool OnCreate()
	{
		if (!base.OnCreate())
		{
			return false;
		}
		Role.AddStandGridChangedListener(HandleStandGridChanged);
		return true;
	}

	protected override void OnDestroy()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Role.RemoveStandGridChangedListener(HandleStandGridChanged);
		SetInputAccepting(accept: false);
		ScreenTrace?.Deactivate();
		ScreenTrace = null;
		ClearAllHoverEffects(immediately: true);
		StopPullRodInteractMontage("Destroy");
		ClimbCapability.ExitClimbIdle();
		WaitActionFinishPromise?.SetResult(default(UniTaskVoid));
		WaitActionFinishPromise = null;
		LinkGrids = null;
		foreach (AActor item in CanMoveTipsApplique)
		{
			if (((UnrealObject)item).IsValid())
			{
				WuWaGoFactory.DestroyApplique(item);
			}
		}
		CanMoveTipsApplique.Clear();
		base.OnDestroy();
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__29))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeAttack_003Ed__30))]
	protected override UniTask OnBeforeAttack(WuWaGoGrid targetGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeAttack_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetGrid = targetGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeAttack_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void FinishExecuteAction()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		WaitActionFinishPromise?.SetResult(default(UniTaskVoid));
	}

	private void HandleStandGridChanged(WuWaGoRole role, WuWaGoGrid? prevGrid, WuWaGoGrid? currentGrid)
	{
		RefreshProgress(currentGrid);
		CheckArriveEndPoint(currentGrid);
	}

	private void RefreshProgress(WuWaGoGrid? currentGrid)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Invalid comparison between Unknown and I4
		if (GameMode.IsCinematicPlaying)
		{
			return;
		}
		WuWaGoGameData gameData = WuWaGoModel.Instance.GameData;
		int progressTotalGridCount = gameData.ProgressTotalGridCount;
		Nullable val = currentGrid?.EntityType;
		if (currentGrid != null && ((int)val.GetValueOrDefault() == 7 || (int)val.GetValueOrDefault() == 8))
		{
			bool flag = !gameData.VisitedProgressGridIds.Contains(currentGrid.Id);
			gameData.VisitedProgressGridIds.Add(currentGrid.Id);
			if (flag)
			{
				WuWaGoController.Instance.NotifyArrivedSavePoint(currentGrid);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnWuWaGoProgressUpdate, gameData.VisitedProgressGridIds.Count, progressTotalGridCount);
	}

	private void CheckArriveEndPoint(WuWaGoGrid? currentGrid)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if (currentGrid != null && (int)currentGrid.EntityType.GetValueOrDefault() == 8)
		{
			WuWaGoController.Instance.EndGameplay(isWin: true);
		}
	}

	private void SetInputAccepting(bool accept)
	{
		if (IsAcceptingInput != accept)
		{
			IsAcceptingInput = accept;
			(Role as WuWaGoMainControlRole).IsAcceptingInput = accept;
			GameMode.NotifyMainControlInputAcceptingChanged(accept);
			if (accept)
			{
				EventSystem.Instance.Add<int, int>(EEventName.OnWuWaGoUserPickScreen, OnUserPickScreen);
				EventSystem.Instance.Add<int, int>(EEventName.OnWuWaGoUserPreviewScreen, OnUserPreviewScreen);
				EventSystem.Instance.Add<double, double>(EEventName.OnWuWaGoUserPickDirection, OnUserPickDirection);
				EventSystem.Instance.Add(EEventName.OnWuWaGoUserUseInteraction, (Action)OnUserUseInteraction);
			}
			else
			{
				EventSystem.Instance.Remove<int, int>(EEventName.OnWuWaGoUserPickScreen, OnUserPickScreen);
				EventSystem.Instance.Remove<int, int>(EEventName.OnWuWaGoUserPreviewScreen, OnUserPreviewScreen);
				EventSystem.Instance.Remove<double, double>(EEventName.OnWuWaGoUserPickDirection, OnUserPickDirection);
				EventSystem.Instance.Remove(EEventName.OnWuWaGoUserUseInteraction, (Action)OnUserUseInteraction);
			}
			RefreshInteractionAvailable();
		}
	}

	public void SetInputAcceptingFromExternal(bool accept)
	{
		SetInputAccepting(accept);
	}

	private void OnUserPickScreen(int screenX, int screenY)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!GameMode.IsRollbackRestoring)
		{
			WuWaGoGrid wuWaGoGrid = RaycastToLinkGrid(screenX, screenY);
			if (wuWaGoGrid != null)
			{
				ExecuteOnGrid(wuWaGoGrid);
			}
		}
	}

	private void OnUserPreviewScreen(int screenX, int screenY)
	{
		if (!GameMode.IsRollbackRestoring)
		{
			WuWaGoGrid wuWaGoGrid = RaycastToLinkGrid(screenX, screenY);
			WuWaGoGrid grid = ((wuWaGoGrid != null && wuWaGoGrid.Id == 0) ? null : wuWaGoGrid);
			UpdateGridHoverEffect(grid);
			UpdateRedArrowHoverEffect(grid);
		}
	}

	private void OnUserPickDirection(double dx, double dy)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (GameMode.IsRollbackRestoring)
		{
			return;
		}
		WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(Role.StandGridId);
		bool flag = gridById == null;
		if (!flag)
		{
			int? num = LinkGrids?.Count;
			bool flag2 = ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			WuWaGoGrid wuWaGoGrid = FindLinkGridByDirection(dx, dy, gridById);
			if (wuWaGoGrid != null)
			{
				ExecuteOnGrid(wuWaGoGrid);
			}
		}
	}

	private void OnUserUseInteraction()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (!GameMode.IsRollbackRestoring)
		{
			WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(Role.StandGridId);
			if (gridById != null && IsPullRodGrid(gridById))
			{
				RunInteraction(gridById);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CExecuteOnGrid_003Ed__41))]
	private UniTask ExecuteOnGrid(WuWaGoGrid grid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteOnGrid_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.grid = grid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteOnGrid_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunPlayerInputAction_003Ed__42))]
	private UniTask RunPlayerInputAction(Func<UniTask<EPlayerInputActionResult>> action)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunPlayerInputAction_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.action = action;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunPlayerInputAction_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteActionImp_003Ed__43))]
	private UniTask<EPlayerInputActionResult> ExecuteActionImp(WuWaGoGrid hitGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteActionImp_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<EPlayerInputActionResult>.Create();
		obj._003C_003E4__this = this;
		obj.hitGrid = hitGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteActionImp_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CTryHandleClimb_003Ed__44))]
	private UniTask<bool> TryHandleClimb(WuWaGoGrid hitGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryHandleClimb_003Ed__44 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.hitGrid = hitGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryHandleClimb_003Ed__44>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRunInteraction_003Ed__45))]
	private UniTask RunInteraction(WuWaGoGrid grid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRunInteraction_003Ed__45 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.grid = grid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunInteraction_003Ed__45>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHintMoveAsync_003Ed__46))]
	public UniTask PlayHintMoveAsync(Vector targetCoordinate)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHintMoveAsync_003Ed__46 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetCoordinate = targetCoordinate;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHintMoveAsync_003Ed__46>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayHintInteractAsync_003Ed__47))]
	public UniTask PlayHintInteractAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayHintInteractAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayHintInteractAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayPullRodInteractMontage_003Ed__48))]
	private UniTask PlayPullRodInteractMontage(WuWaGoPullRodEntity pullRodEntity)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayPullRodInteractMontage_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pullRodEntity = pullRodEntity;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayPullRodInteractMontage_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void StopPullRodInteractMontage(string reason)
	{
		UAnimMontage playingPullRodMontage = PlayingPullRodMontage;
		if (playingPullRodMontage != null)
		{
			UAnimInstance actorAnimInstance = WuWaGoUtil.GetActorAnimInstance(Role, "StopPullRodInteractMontage");
			PlayingPullRodMontage = null;
			if (actorAnimInstance != null && (actorAnimInstance.GetCurrentActiveMontage() == playingPullRodMontage || actorAnimInstance.Montage_IsPlaying(playingPullRodMontage)))
			{
				actorAnimInstance.Montage_Stop(PullRodMontageBlendOutTime, playingPullRodMontage);
			}
		}
	}

	private void RefreshInteractionAvailable()
	{
		bool flag = ComputeInteractionAvailable();
		if (flag != LastEmittedInteractionAvailable)
		{
			LastEmittedInteractionAvailable = flag;
			EventSystem.Instance.Emit(EEventName.OnWuWaGoInteractionAvailable, flag);
		}
	}

	private bool ComputeInteractionAvailable()
	{
		if (!IsAcceptingInput)
		{
			return false;
		}
		WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(Role.StandGridId);
		if (gridById != null)
		{
			return IsPullRodGrid(gridById);
		}
		return false;
	}

	private WuWaGoGrid? RaycastToLinkGrid(int screenX, int screenY)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ScreenTrace == null;
		if (!flag)
		{
			int? num = LinkGrids?.Count;
			bool flag2 = ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return null;
		}
		Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
		if (originTransform == null)
		{
			return null;
		}
		ScratchScreenPos.Set((double)screenX, (double)screenY, 0.0);
		if (!ScreenTrace.GetHitResultAtScreenPosition(ScratchScreenPos, ref KuroHitResult, "WuWaGo.Raycast"))
		{
			return null;
		}
		UKuroHitResult kuroHitResult = KuroHitResult;
		int num2 = kuroHitResult.Actors.Num();
		for (int i = 0; i < num2; i++)
		{
			AActor val = kuroHitResult.Actors.Get(i).Get();
			if (val != null && ((UnrealObject)val).IsValid() && (val is BP_WuWaGo_LandBox_C || val is BP_WuWaGo_WallBox_C || IsGameplayEntityActor(val)))
			{
				WuWaGoUtil.ConvertWorldPositionToCoordinate(originTransform, Vector.Create((IVector)(object)val.D_K2_GetActorLocation()), HitActorCoordinate);
				WuWaGoUtil.SnapVectorToHalf(HitActorCoordinate);
				WuWaGoGrid wuWaGoGrid = LinkGrids.Find((WuWaGoGrid grid) => grid.Coordinate.Equals(HitActorCoordinate, 9.999999747378752E-05));
				if (wuWaGoGrid != null)
				{
					return wuWaGoGrid;
				}
			}
		}
		return null;
	}

	private WuWaGoGrid? FindLinkGridByDirection(double dx, double dy, WuWaGoGrid standGrid)
	{
		int? num = LinkGrids?.Count;
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			return null;
		}
		double num2 = Math.Sqrt(dx * dx + dy * dy);
		if (num2 < 0.001)
		{
			return null;
		}
		Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
		if (originTransform == null)
		{
			return null;
		}
		double num3 = dx / num2;
		double num4 = dy / num2;
		(float, float)? tuple = ProjectGridToScreen(standGrid, originTransform);
		if (!tuple.HasValue)
		{
			return null;
		}
		WuWaGoGrid result = null;
		double num5 = 0.0;
		foreach (WuWaGoGrid linkGrid in LinkGrids)
		{
			if (linkGrid.Id == standGrid.Id)
			{
				continue;
			}
			(float, float)? tuple2 = ProjectGridToScreen(linkGrid, originTransform);
			if (!tuple2.HasValue)
			{
				continue;
			}
			float num6 = tuple2.Value.Item1 - tuple.Value.Item1;
			float num7 = tuple2.Value.Item2 - tuple.Value.Item2;
			double num8 = Math.Sqrt(num6 * num6 + num7 * num7);
			if (!(num8 < 1.0))
			{
				double num9 = ((double)num6 * num3 + (double)num7 * num4) / num8;
				if (num9 > num5)
				{
					num5 = num9;
					result = linkGrid;
				}
			}
		}
		return result;
	}

	private (float X, float Y)? ProjectGridToScreen(WuWaGoGrid grid, Transform originTransform)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		APlayerController playerController = Global.PlayerController;
		if (playerController == null)
		{
			return null;
		}
		FVectorDouble val = WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, grid.Coordinate).ToUeVector(false);
		FVector2D val2 = new FVector2D();
		if (!UGameplayStatics.D_ProjectWorldToScreen(playerController, ref val, ref val2, false))
		{
			return null;
		}
		return (val2.X, val2.Y);
	}

	private AActor? GetGameplayEntityRootActor(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		AActor attachParentActor = actor.GetAttachParentActor();
		if (attachParentActor == null)
		{
			return null;
		}
		attachParentActor = attachParentActor.GetAttachParentActor();
		if (!(attachParentActor is BP_BaseItem_C))
		{
			return null;
		}
		return attachParentActor;
	}

	private bool IsGameplayEntityActor(AActor actor)
	{
		return GetGameplayEntityRootActor(actor) != null;
	}

	private void UpdateGridHoverEffect(WuWaGoGrid? grid)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (grid != HoverGrid)
		{
			ClearGridHoverEffect(immediately: true);
			if (grid != null)
			{
				HoverGrid = grid;
				PlayGridHoverEffect(grid);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayGridHoverEffect_003Ed__58))]
	private UniTask PlayGridHoverEffect(WuWaGoGrid grid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayGridHoverEffect_003Ed__58 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.grid = grid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayGridHoverEffect_003Ed__58>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearGridHoverEffect(bool immediately)
	{
		HoverEffectRequestSeq++;
		if (EffectSystem.Instance.IsValid(HoverEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(HoverEffectHandle, "WuWaGo.Hover.Clear", immediately);
		}
		HoverEffectHandle = 0;
		HoverGrid = null;
	}

	private void UpdateRedArrowHoverEffect(WuWaGoGrid? grid)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		WuWaGoRole canAttackMonsterOnGrid = GetCanAttackMonsterOnGrid(grid);
		if (canAttackMonsterOnGrid != RedArrowHoverMonster)
		{
			ClearRedArrowEffect(immediately: true);
			if (canAttackMonsterOnGrid != null)
			{
				RedArrowHoverMonster = canAttackMonsterOnGrid;
				PlayRedArrowEffect(canAttackMonsterOnGrid);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPlayRedArrowEffect_003Ed__61))]
	private UniTask PlayRedArrowEffect(WuWaGoRole monster)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRedArrowEffect_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.monster = monster;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRedArrowEffect_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ClearRedArrowEffect(bool immediately)
	{
		RedArrowEffectRequestSeq++;
		if (EffectSystem.Instance.IsValid(RedArrowEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(RedArrowEffectHandle, "WuWaGo.RedArrow.Clear", immediately);
		}
		RedArrowEffectHandle = 0;
		RedArrowHoverMonster = null;
	}

	private void ClearAllHoverEffects(bool immediately)
	{
		ClearGridHoverEffect(immediately);
		ClearRedArrowEffect(immediately);
	}

	private WuWaGoRole? GetCanAttackMonsterOnGrid(WuWaGoGrid? grid)
	{
		if (grid == null)
		{
			return null;
		}
		WuWaGoRole hostileRoleOnGrid = GetHostileRoleOnGrid(grid);
		if (hostileRoleOnGrid == null || !hostileRoleOnGrid.IsMonster)
		{
			return null;
		}
		if (!CanAttackTarget(hostileRoleOnGrid))
		{
			return null;
		}
		return hostileRoleOnGrid;
	}

	private List<WuWaGoGrid>? FindLinkGrid()
	{
		WuWaGoModel instance = WuWaGoModel.Instance;
		WuWaGoGrid gridById = instance.GetGridById(Role.StandGridId);
		if (gridById == null)
		{
			Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "FindLinkGrid：当前所在的Grid不存在", new ReadOnlySpan<(string, object)>(("StandGridId", (object)Role.StandGridId)));
			return null;
		}
		List<WuWaGoGrid> list = new List<WuWaGoGrid>();
		Vector val = Vector.Create();
		foreach (Vector linkedDirection in gridById.LinkedDirections)
		{
			gridById.Coordinate.Addition(linkedDirection, val);
			WuWaGoGrid grid = instance.GetGrid(val);
			if (grid != null && grid.IsBidirectionalLinkedTo(gridById))
			{
				list.Add(grid);
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CShowLinkGrids_003Ed__66))]
	private UniTask ShowLinkGrids()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CShowLinkGrids_003Ed__66 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowLinkGrids_003Ed__66>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideAllLinkGrid()
	{
		foreach (AActor item in CanMoveTipsApplique)
		{
			if (((UnrealObject)item).IsValid())
			{
				item.SetActorHiddenInGame(true);
			}
		}
	}

	private Rotator CalcCanMoveTipsAppliqueWorldRotator(WuWaGoGrid grid, WuWaGoGrid curStandGrid, Transform originTransform, Rotator @out)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, grid.Coordinate, TipsTargetWorldTemp);
		WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, curStandGrid.Coordinate, TipsSelfWorldTemp);
		TipsSelfWorldTemp.Subtraction(TipsTargetWorldTemp, TipsForwardTemp);
		if ((int)grid.GridShape == 1)
		{
			Vector tipsNormalLocalTemp = TipsNormalLocalTemp;
			FVectorDouble val = FVectorDouble.op_Implicit(ref Vector.UpVector);
			tipsNormalLocalTemp.DeepCopy(ref val);
		}
		else
		{
			IWallFrame wallFrame = grid.WallFrame;
			if (wallFrame == null)
			{
				return WuWaGoUtil.GetWorldRotator(originTransform, grid.GetLinkRotator(), @out);
			}
			TipsNormalLocalTemp.Set((double)(-wallFrame.WallNormalX * wallFrame.OwnerSign), (double)(-wallFrame.WallNormalY * wallFrame.OwnerSign), 0.0);
		}
		originTransform.GetRotation().RotateVector(TipsNormalLocalTemp, TipsNormalWorldTemp);
		double num = TipsForwardTemp.DotProduct(TipsNormalWorldTemp);
		Vector tipsForwardTemp = TipsForwardTemp;
		tipsForwardTemp.X -= TipsNormalWorldTemp.X * num;
		Vector tipsForwardTemp2 = TipsForwardTemp;
		tipsForwardTemp2.Y -= TipsNormalWorldTemp.Y * num;
		Vector tipsForwardTemp3 = TipsForwardTemp;
		tipsForwardTemp3.Z -= TipsNormalWorldTemp.Z * num;
		if (TipsForwardTemp.IsNearlyZero(9.999999747378752E-05))
		{
			return WuWaGoUtil.GetWorldRotator(originTransform, grid.GetLinkRotator(), @out);
		}
		TipsForwardTemp.Normalize(9.99999993922529E-09);
		FVector val2 = TipsForwardTemp.ToUeVectorOld();
		FVector val3 = TipsNormalWorldTemp.ToUeVectorOld();
		FRotator val4 = UKismetMathLibrary.MakeRotFromXZ(ref val2, ref val3);
		@out.Set(val4.Pitch, val4.Yaw, val4.Roll);
		return @out;
	}

	public override void OnRollbackRestore()
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		base.OnRollbackRestore();
		SetInputAccepting(accept: false);
		ClearAllHoverEffects(immediately: true);
		HideAllLinkGrid();
		if (Role.IsClimbing)
		{
			ClimbCapability.EnterClimbIdle();
		}
		else
		{
			ClimbCapability.ExitClimbIdle();
		}
		LinkGrids = null;
		WaitActionFinishPromise?.SetResult(default(UniTaskVoid));
		WaitActionFinishPromise = null;
	}

	private WuWaGoPullRodEntity? FindPullRodEntity(WuWaGoGrid grid)
	{
		if (!(WuWaGoModel.Instance.GameData.GetGameplayEntityByGrid(grid, (EWuWaGoEntityType)2) is WuWaGoPullRodEntity result))
		{
			return null;
		}
		return result;
	}

	private bool IsPullRodGrid(WuWaGoGrid grid)
	{
		return WuWaGoModel.Instance.GameData.GetGameplayEntityByGrid(grid, (EWuWaGoEntityType)2) is WuWaGoPullRodEntity;
	}
}
