using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role;

[Controller(0)]
public class MoveMonsterController(WuWaGoMoveMonster role, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode) : WuWaGoMonsterControllerBase<WuWaGoMoveMonster>(role, gameData, gameMode)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAdvanceOneStep_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveMonsterController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveMonsterController moveMonsterController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0122;
				}
				if (moveMonsterController.Role.Footprints.Count == 0)
				{
					moveMonsterController.ResetTracking("足迹为空");
				}
				else
				{
					WuWaGoGrid wuWaGoGrid = moveMonsterController.Role.Footprints[0];
					WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(moveMonsterController.Role.StandGridId);
					if (gridById == null)
					{
						moveMonsterController.ResetTracking("找不到玩家所在grid");
					}
					else if (!gridById.IsBidirectionalLinkedTo(wuWaGoGrid))
					{
						moveMonsterController.ResetTracking("next与自身格不再双向连通");
					}
					else
					{
						if (!wuWaGoGrid.IsOccupied || wuWaGoGrid.OccupiedUnitId == moveMonsterController.Role.Id)
						{
							moveMonsterController.Role.ShiftFootprint();
							UniTask val2 = moveMonsterController.MoveCapability.MoveToGrid(wuWaGoGrid);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAdvanceOneStep_003Ed__12>(ref val, ref this);
								return;
							}
							goto IL_0122;
						}
						moveMonsterController.ResetTracking("next已被其它单位占据");
					}
				}
				goto end_IL_000e;
				IL_0122:
				val.GetResult();
				WuWaGoGrid wuWaGoGrid2 = null;
				if (moveMonsterController.Role.Footprints.Count > 0)
				{
					wuWaGoGrid2 = moveMonsterController.Role.Footprints[0];
				}
				if (wuWaGoGrid2 != null)
				{
					moveMonsterController.MoveCapability.FaceTowardsGrid(wuWaGoGrid2);
				}
				moveMonsterController.GameMode.NotifyMoveMonsterActed();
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
	private struct _003COnBeforeAttack_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveMonsterController _003C_003E4__this;

		public WuWaGoGrid targetGrid;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0155: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveMonsterController moveMonsterController = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0171;
					}
					val2 = ((WuWaGoRoleController<WuWaGoMoveMonster>)moveMonsterController).OnBeforeAttack(targetGrid);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeAttack_003Ed__8>(ref val, ref this);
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
				WuWaGoRole hostileRoleOnGrid = moveMonsterController.GetHostileRoleOnGrid(targetGrid);
				if (hostileRoleOnGrid != null && hostileRoleOnGrid.IsActorValid())
				{
					Nullable worldLocation = hostileRoleOnGrid.GetWorldLocation();
					if (worldLocation.HasValue)
					{
						BP_WuWaGo_C setting = WuWaGoGlobal.Setting;
						float num2 = setting?.BeforeAttackMoveDistance ?? ((float)setting.SingleGridSize * 0.5f);
						if (!(num2 <= 0f))
						{
							Vector val3 = Vector.Create();
							FVectorDouble value = worldLocation.Value;
							val3.Set(value.X, value.Y, value.Z);
							val2 = moveMonsterController.MoveCapability.MoveActorVisuallyTowardsAsync(val3, num2);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeAttack_003Ed__8>(ref val, ref this);
								return;
							}
							goto IL_0171;
						}
					}
				}
				goto end_IL_000e;
				IL_0171:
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
	private struct _003COnExecuteAction_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveMonsterController _003C_003E4__this;

		private WuWaGoGrid _003CplayerGrid_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0209: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveMonsterController moveMonsterController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<bool> val;
				switch (num)
				{
				default:
					val = moveMonsterController.TryAttackForward().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnExecuteAction_003Ed__7>(ref val, ref this);
						return;
					}
					goto IL_007f;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				case 1:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0161;
				case 2:
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01de;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_01de:
					val2.GetResult();
					if (!moveMonsterController.ShouldInterrupt())
					{
						val = moveMonsterController.TryAttackForward().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 3);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnExecuteAction_003Ed__7>(ref val, ref this);
							return;
						}
						break;
					}
					moveMonsterController.Role.SetLastSeenPlayerGridId(_003CplayerGrid_003E5__2.Id);
					goto end_IL_000e;
					IL_007f:
					if (!val.GetResult() && !moveMonsterController.ShouldInterrupt())
					{
						WuWaGoRole playerRole = moveMonsterController.GetPlayerRole();
						if (playerRole == null)
						{
							moveMonsterController.ResetTracking("玩家不存在");
						}
						else
						{
							WuWaGoModel instance = WuWaGoModel.Instance;
							_003CplayerGrid_003E5__2 = instance.GetGridById(playerRole.StandGridId);
							if (_003CplayerGrid_003E5__2 != null)
							{
								moveMonsterController.UpdateFootprintsByObservation(_003CplayerGrid_003E5__2);
								UniTask val3;
								if (!moveMonsterController.Role.IsTracking)
								{
									val3 = moveMonsterController.TryEnterTracking(_003CplayerGrid_003E5__2);
									val2 = val3.GetAwaiter();
									if (!val2.IsCompleted)
									{
										num = (_003C_003E1__state = 1);
										_003C_003Eu__2 = val2;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__7>(ref val2, ref this);
										return;
									}
									goto IL_0161;
								}
								val3 = moveMonsterController.AdvanceOneStep();
								val2 = val3.GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecuteAction_003Ed__7>(ref val2, ref this);
									return;
								}
								goto IL_01de;
							}
							moveMonsterController.ResetTracking("找不到玩家所在grid");
						}
					}
					goto end_IL_000e;
					IL_0161:
					val2.GetResult();
					moveMonsterController.Role.SetLastSeenPlayerGridId(_003CplayerGrid_003E5__2.Id);
					goto end_IL_000e;
				}
				val.GetResult();
				moveMonsterController.Role.SetLastSeenPlayerGridId(_003CplayerGrid_003E5__2.Id);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerGrid_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerGrid_003E5__2 = null;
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
	private struct _003CPlayAlertMontage_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveMonsterController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveMonsterController moveMonsterController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b8;
				}
				UAnimMontage alertMontage = WuWaGoGlobal.GetAlertMontage();
				if (alertMontage != null)
				{
					UniTask val2 = WuWaGoUtil.PlayMontageOnActor(moveMonsterController.Role, alertMontage);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayAlertMontage_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00b8;
				}
				Log.Instance.Warn((ELogModule)348, (ELogAuthor)19, "MoveMonster：警戒动画未找到", new ReadOnlySpan<(string, object)>(("monsterId", (object)moveMonsterController.Role.Id)));
				goto end_IL_000e;
				IL_00b8:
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
	private struct _003CTryEnterTracking_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MoveMonsterController _003C_003E4__this;

		public WuWaGoGrid playerGrid;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MoveMonsterController moveMonsterController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f6;
				}
				WuWaGoGrid wuWaGoGrid = moveMonsterController.FindRoleFrontGrid(moveMonsterController.Role);
				WuWaGoGrid wuWaGoGrid2 = moveMonsterController.FindRoleFrontGrid(moveMonsterController.Role, 2);
				if (wuWaGoGrid != null && wuWaGoGrid2 != null && wuWaGoGrid2.Id == playerGrid.Id)
				{
					moveMonsterController.Role.ClearFootprints();
					moveMonsterController.Role.PushFootprint(wuWaGoGrid);
					moveMonsterController.Role.PushFootprint(playerGrid);
					moveMonsterController.Role.SetHasObservedPlayer(value: true);
					moveMonsterController.Role.SetIsTracking(value: true);
					moveMonsterController.StopIdleMontage("EnterTracking");
					UniTask val2 = moveMonsterController.PlayAlertMontage();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTryEnterTracking_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00f6;
				}
				goto end_IL_000e;
				IL_00f6:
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

	private static readonly float IdleMontageBlendOutTime = 0.1f;

	private readonly MoveCapability MoveCapability = new MoveCapability(role);

	private UAnimMontage? PlayingIdleMontage;

	protected override bool OnCreate()
	{
		if (!base.OnCreate())
		{
			return false;
		}
		PlayIdleMontage();
		return true;
	}

	protected override void OnDestroy()
	{
		StopIdleMontage("Destroy");
		base.OnDestroy();
	}

	public override void OnRollbackRestore()
	{
		base.OnRollbackRestore();
		if (Role.HasObservedPlayer)
		{
			StopIdleMontage("RollbackRestore");
		}
		else
		{
			PlayIdleMontage();
		}
	}

	[AsyncStateMachine(typeof(_003COnExecuteAction_003Ed__7))]
	protected override UniTask OnExecuteAction()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecuteAction_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecuteAction_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeAttack_003Ed__8))]
	protected override UniTask OnBeforeAttack(WuWaGoGrid targetGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeAttack_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.targetGrid = targetGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeAttack_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void UpdateFootprintsByObservation(WuWaGoGrid playerGrid)
	{
		if (Role.IsTracking && Role.LastSeenPlayerGridId != 0 && playerGrid.Id != Role.LastSeenPlayerGridId)
		{
			WuWaGoGrid gridById = WuWaGoModel.Instance.GetGridById(Role.LastSeenPlayerGridId);
			if (gridById != null && gridById.IsBidirectionalLinkedTo(playerGrid))
			{
				Role.PushFootprint(playerGrid);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CTryEnterTracking_003Ed__10))]
	private UniTask TryEnterTracking(WuWaGoGrid playerGrid)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CTryEnterTracking_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playerGrid = playerGrid;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTryEnterTracking_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayAlertMontage_003Ed__11))]
	private UniTask PlayAlertMontage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayAlertMontage_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayAlertMontage_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAdvanceOneStep_003Ed__12))]
	private UniTask AdvanceOneStep()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAdvanceOneStep_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAdvanceOneStep_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private WuWaGoRole? GetPlayerRole()
	{
		WuWaGoMainControlRole mainControlRole = WuWaGoModel.Instance.GameData.MainControlRole;
		if (mainControlRole == null || mainControlRole.IsDead)
		{
			return null;
		}
		return mainControlRole;
	}

	private void ResetTracking(string reason)
	{
		WuWaGoMoveMonster role = Role;
		if (role != null && !role.IsTracking)
		{
			IReadOnlyList<WuWaGoGrid> footprints = role.Footprints;
			if (footprints != null && footprints.Count == 0)
			{
				return;
			}
		}
		Role.SetIsTracking(value: false);
		Role.ClearFootprints();
	}

	private void PlayIdleMontage()
	{
		if (Role.HasObservedPlayer || Role.IsDead || !Role.IsActorValid())
		{
			return;
		}
		UAnimMontage idleMontage = WuWaGoGlobal.GetIdleMontage();
		if (idleMontage == null)
		{
			Log.Instance.Warn((ELogModule)348, (ELogAuthor)19, "MoveMonster：待机动画未找到", new ReadOnlySpan<(string, object)>(("monsterId", (object)Role.Id)));
			return;
		}
		UAnimInstance actorAnimInstance = WuWaGoUtil.GetActorAnimInstance(Role, "StartIdleMontage");
		if (actorAnimInstance != null && (PlayingIdleMontage != idleMontage || !actorAnimInstance.Montage_IsPlaying(idleMontage)))
		{
			WuWaGoUtil.ResetRoleRootMotionState(Role, "MoveMonster.PlayIdleMontage");
			if (actorAnimInstance.Montage_Play(idleMontage, WuWaGoUtil.GetMontagePlayRate(), (EMontagePlayReturnType)0, 0f, true) <= 0f)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("monsterId", Role.Id);
				buffer[1] = ("montage", idleMontage);
				instance.Warn((ELogModule)348, (ELogAuthor)19, "MoveMonster：待机动画播放失败", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				PlayingIdleMontage = idleMontage;
				actorAnimInstance.OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnIdleMontageEnded);
				actorAnimInstance.OnMontageEnded.Add((Action<UAnimMontage, bool>)OnIdleMontageEnded);
			}
		}
	}

	private void StopIdleMontage(string reason)
	{
		UAnimMontage playingIdleMontage = PlayingIdleMontage;
		if (playingIdleMontage != null)
		{
			UKuroAnimInstanceChar animInstance = Role.GetAnimInstance();
			PlayingIdleMontage = null;
			if (animInstance != null)
			{
				((UAnimInstance)animInstance).OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnIdleMontageEnded);
			}
			if (animInstance != null && ((UnrealObject)animInstance).IsValid() && ((UAnimInstance)animInstance).Montage_IsPlaying(playingIdleMontage))
			{
				((UAnimInstance)animInstance).Montage_Stop(IdleMontageBlendOutTime, playingIdleMontage);
			}
		}
	}

	private void OnIdleMontageEnded(UAnimMontage? montage, bool bInterrupted)
	{
		if (montage == PlayingIdleMontage)
		{
			UKuroAnimInstanceChar? animInstance = Role.GetAnimInstance();
			PlayingIdleMontage = null;
			if (animInstance != null)
			{
				((UAnimInstance)animInstance).OnMontageEnded.Remove((Action<UAnimMontage, bool>)OnIdleMontageEnded);
			}
			PlayIdleMontage();
		}
	}
}
