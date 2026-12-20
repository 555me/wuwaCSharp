using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

public class HurtCapability : CapabilityBase
{
	private enum EClimbDeathPhase
	{
		BeforeLoop,
		Falling,
		Done
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass13_0
	{
		public UAnimMontage montage;

		public bool resolved;

		public Action<UAnimMontage?, bool> onEnded;

		public UAnimInstance animInstance;

		public CustomPromise<UniTaskVoid> done;

		public EClimbDeathPhase phase;

		public HurtCapability _003C_003E4__this;

		public float? groundZ;

		internal void _003CPerformClimbDeathSequence_003Eb__0(UAnimMontage? endedMontage, bool _)
		{
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			if (endedMontage == montage && !resolved)
			{
				resolved = true;
				if (onEnded != null)
				{
					animInstance.OnMontageEnded.Remove(onEnded);
				}
				done.SetResult(default(UniTaskVoid));
			}
		}

		internal void _003CPerformClimbDeathSequence_003Eb__1(float delta)
		{
			if (phase != EClimbDeathPhase.Done)
			{
				phase = _003C_003E4__this.OnClimbDeathTick(animInstance, montage, groundZ, delta, phase);
			}
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPerformBeAttackAnim_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HurtCapability _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HurtCapability hurtCapability = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0082;
				}
				UAnimMontage val2 = WuWaGoUtil.PickRandomMontage(WuWaGoGlobal.GetRoleBeHitAnimations(hurtCapability.RoleType));
				if (val2 != null)
				{
					UniTask val3 = WuWaGoUtil.PlayMontageOnActor(hurtCapability.Role, val2);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformBeAttackAnim_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_0082;
				}
				goto end_IL_000e;
				IL_0082:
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
	private struct _003CPerformClimbDeathSequence_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UAnimMontage montage;

		public HurtCapability _003C_003E4__this;

		private _003C_003Ec__DisplayClass13_0 _003C_003E8__1;

		private TEnumAsByte<ERootMotionMode> _003CpreviousRootMotionMode_003E5__2;

		private TimerHandle _003CtimerHandle_003E5__3;

		private Awaiter<UniTaskVoid> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			//IL_0307: Unknown result type (might be due to invalid IL or missing references)
			//IL_030f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_036f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0374: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_039a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0221: Unknown result type (might be due to invalid IL or missing references)
			//IL_0227: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b0: Expected Obj, but got Unknown
			int num = _003C_003E1__state;
			HurtCapability hurtCapability = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_02b6;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass13_0();
				_003C_003E8__1.montage = montage;
				_003C_003E8__1._003C_003E4__this = _003C_003E4__this;
				_003C_003E8__1.animInstance = WuWaGoUtil.GetActorAnimInstance(hurtCapability.Role, "PerformClimbDeathSequence");
				if (_003C_003E8__1.animInstance != null)
				{
					UAnimInstance val = _003C_003E8__1.animInstance;
					UKuroAnimInstanceMonster val2 = (UKuroAnimInstanceMonster)(object)((val is UKuroAnimInstanceMonster) ? val : null);
					if (val2 != null)
					{
						val2.bIdleThreeState = false;
					}
					hurtCapability.Role.SetIsClimbing(value: false);
					_003CpreviousRootMotionMode_003E5__2 = _003C_003E8__1.animInstance.RootMotionMode;
					_003C_003E8__1.animInstance.SetRootMotionMode((ERootMotionMode)1);
					_003C_003E8__1.groundZ = hurtCapability.SolveGroundZ();
					if (!_003C_003E8__1.groundZ.HasValue)
					{
						Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "ClimbDeath:地面 trace 未命中，跳过 Loop 下落直接播完", new ReadOnlySpan<(string, object)>(("roleId", (object)hurtCapability.Role.Id)));
					}
					if (!(_003C_003E8__1.animInstance.Montage_Play(_003C_003E8__1.montage, WuWaGoUtil.GetMontagePlayRate(), (EMontagePlayReturnType)0, 0f, true) <= 0f))
					{
						_003C_003E8__1.phase = ((!_003C_003E8__1.groundZ.HasValue) ? EClimbDeathPhase.Done : EClimbDeathPhase.BeforeLoop);
						_003C_003E8__1.done = new CustomPromise<UniTaskVoid>();
						_003C_003E8__1.resolved = false;
						_003C_003E8__1.onEnded = null;
						if (!_003C_003E8__1.groundZ.HasValue)
						{
							_003C_003E8__1.animInstance.Montage_JumpToSection(SectionFall, _003C_003E8__1.montage);
							_003C_003E8__1.done.SetResult(default(UniTaskVoid));
							_003C_003E8__1.resolved = true;
						}
						_003C_003E8__1.onEnded = (UAnimMontage? endedMontage, bool _) =>
						{
							//IL_0040: Unknown result type (might be due to invalid IL or missing references)
							//IL_0046: Unknown result type (might be due to invalid IL or missing references)
							if (endedMontage == _003C_003E8__1.montage && !_003C_003E8__1.resolved)
							{
								_003C_003E8__1.resolved = true;
								if (_003C_003E8__1.onEnded != null)
								{
									_003C_003E8__1.animInstance.OnMontageEnded.Remove(_003C_003E8__1.onEnded);
								}
								_003C_003E8__1.done.SetResult(default(UniTaskVoid));
							}
						};
						if (!_003C_003E8__1.resolved)
						{
							_003C_003E8__1.animInstance.OnMontageEnded.Add(_003C_003E8__1.onEnded);
						}
						_003CtimerHandle_003E5__3 = TimerSystem.Instance.Forever((TTimerAction)((float delta) =>
						{
							if (_003C_003E8__1.phase != EClimbDeathPhase.Done)
							{
								_003C_003E8__1.phase = _003C_003E8__1._003C_003E4__this.OnClimbDeathTick(_003C_003E8__1.animInstance, _003C_003E8__1.montage, _003C_003E8__1.groundZ, delta, _003C_003E8__1.phase);
							}
						}), 20f, 1f, (Stat)null, "WuWaGo.ClimbDeathTick", true);
						goto IL_02b6;
					}
					Log.Instance.Error((ELogModule)351, (ELogAuthor)19, "ClimbDeath:Montage_Play 返回长度<=0，未播放", new ReadOnlySpan<(string, object)>(("montage", (object)_003C_003E8__1.montage)));
					_003C_003E8__1.animInstance.SetRootMotionMode(TEnumAsByte<ERootMotionMode>.op_Implicit(_003CpreviousRootMotionMode_003E5__2));
				}
				goto end_IL_000e;
				IL_02b6:
				try
				{
					Awaiter<UniTaskVoid> val3;
					if (num != 0)
					{
						val3 = _003C_003E8__1.done.Promise.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UniTaskVoid>, _003CPerformClimbDeathSequence_003Ed__13>(ref val3, ref this);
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
				}
				finally
				{
					if (num < 0)
					{
						_003C_003E8__1.phase = EClimbDeathPhase.Done;
						TimerHandle val4 = _003CtimerHandle_003E5__3;
						if (val4 != null && val4.Valid())
						{
							TimerSystem.Instance.Remove(_003CtimerHandle_003E5__3);
						}
						_003C_003E8__1.animInstance.SetRootMotionMode(TEnumAsByte<ERootMotionMode>.op_Implicit(_003CpreviousRootMotionMode_003E5__2));
						UCharacterMovementComponent characterMovement = hurtCapability.Role.CharacterMovement;
						if (characterMovement != null && ((UnrealObject)characterMovement).IsValid() && characterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5))
						{
							characterMovement.SetMovementMode((EMovementMode)1, (byte)0);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CtimerHandle_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CtimerHandle_003E5__3 = null;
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
	private struct _003CPerformDeathAnim_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UAnimMontage deathMontage;

		public HurtCapability _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0137: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HurtCapability hurtCapability = _003C_003E4__this;
			try
			{
				Awaiter val;
				switch (num)
				{
				default:
				{
					UAnimMontage val2 = deathMontage;
					UniTask val3;
					if (val2 != null && ((UnrealObject)val2).IsValid())
					{
						val3 = WuWaGoUtil.PlayMontageOnActor(hurtCapability.Role, deathMontage);
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformDeathAnim_003Ed__12>(ref val, ref this);
							return;
						}
						goto IL_009a;
					}
					List<UAnimMontage> roleDeathAnimations = WuWaGoGlobal.GetRoleDeathAnimations(hurtCapability.RoleType);
					if (roleDeathAnimations.Count != 0)
					{
						if ((int)hurtCapability.RoleType == 0 && hurtCapability.Role.IsClimbing && roleDeathAnimations.Count > 1 && ((UnrealObject)roleDeathAnimations[1]).IsValid())
						{
							val3 = hurtCapability.PerformClimbDeathSequence(roleDeathAnimations[1]);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformDeathAnim_003Ed__12>(ref val, ref this);
								return;
							}
							goto IL_0153;
						}
						UAnimMontage val4 = roleDeathAnimations[0];
						if (val4 != null && ((UnrealObject)val4).IsValid())
						{
							val3 = WuWaGoUtil.PlayMontageOnActor(hurtCapability.Role, val4);
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformDeathAnim_003Ed__12>(ref val, ref this);
								return;
							}
							break;
						}
					}
					goto end_IL_000e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_009a;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0153;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_009a:
					val.GetResult();
					goto end_IL_000e;
					IL_0153:
					val.GetResult();
					goto end_IL_000e;
				}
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
	private struct _003CTakeAttack_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public HurtCapability _003C_003E4__this;

		public bool playBeHitAnim;

		public UAnimMontage deathMontage;

		private bool _003CjustDied_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0123: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			HurtCapability hurtCapability = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!hurtCapability.Role.IsDead)
					{
						bool flag = !hurtCapability.Role.IsDead;
						hurtCapability.Role.SetHp(0);
						_003CjustDied_003E5__2 = flag && hurtCapability.Role.IsDead;
						if (playBeHitAnim)
						{
							val2 = hurtCapability.PerformBeAttackAnim();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttack_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_00c4;
						}
						goto IL_00cb;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c4;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a2;
					}
					IL_01a2:
					val.GetResult();
					break;
					IL_00c4:
					val.GetResult();
					goto IL_00cb;
					IL_00cb:
					if (_003CjustDied_003E5__2)
					{
						if (hurtCapability.ShouldWaitAnimBeforeExit())
						{
							val2 = hurtCapability.PerformDeathAnim(deathMontage);
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttack_003Ed__10>(ref val, ref this);
								return;
							}
							goto IL_013e;
						}
						val2 = hurtCapability.PerformDeathAnim(deathMontage);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttack_003Ed__10>(ref val, ref this);
							return;
						}
						goto IL_01a2;
					}
					goto end_IL_000e;
					IL_013e:
					val.GetResult();
					break;
				}
				EventSystem.Instance.Emit(EEventName.OnWuWaGoRoleDead, hurtCapability.Role.Id);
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

	[StaticVariableRuleIgnore]
	private static readonly FName SectionLoop = new FName("Loop");

	[StaticVariableRuleIgnore]
	private static readonly FName SectionFall = new FName("End");

	private const int FALLBACK_FALL_SPEED = 200;

	private const int GROUND_TRACE_START_OFFSET = 50;

	private const int GROUND_TRACE_END_OFFSET = -5000;

	private const int SECTION_POLL_INTERVAL_MS = 20;

	private const int MS_PER_SECOND = 1000;

	[StaticVariableRuleIgnore]
	private static readonly Vector DeathSnapTempLocation = Vector.Create();

	public HurtCapability(WuWaGoRole role)
		: base(role)
	{
	}

	[AsyncStateMachine(typeof(_003CTakeAttack_003Ed__10))]
	public UniTask TakeAttack(bool playBeHitAnim, UAnimMontage? deathMontage = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTakeAttack_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playBeHitAnim = playBeHitAnim;
		obj.deathMontage = deathMontage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTakeAttack_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPerformBeAttackAnim_003Ed__11))]
	private UniTask PerformBeAttackAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformBeAttackAnim_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformBeAttackAnim_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPerformDeathAnim_003Ed__12))]
	private UniTask PerformDeathAnim(UAnimMontage? deathMontage = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformDeathAnim_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.deathMontage = deathMontage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformDeathAnim_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPerformClimbDeathSequence_003Ed__13))]
	private UniTask PerformClimbDeathSequence(UAnimMontage montage)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformClimbDeathSequence_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.montage = montage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformClimbDeathSequence_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private EClimbDeathPhase OnClimbDeathTick(UAnimInstance animInstance, UAnimMontage montage, float? groundZ, float delta, EClimbDeathPhase phase)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldLocation = Role.GetWorldLocation();
		if (!worldLocation.HasValue)
		{
			return phase;
		}
		FVectorDouble value = worldLocation.Value;
		switch (phase)
		{
		case EClimbDeathPhase.BeforeLoop:
			if (animInstance.Montage_GetCurrentSection(montage) == SectionLoop)
			{
				return EClimbDeathPhase.Falling;
			}
			return phase;
		case EClimbDeathPhase.Falling:
		{
			if (!groundZ.HasValue)
			{
				return phase;
			}
			int? num = WuWaGoGlobal.Setting?.CharacterMoveSpeed;
			float num2 = (float)((num.HasValue && num.GetValueOrDefault() > 0) ? num.Value : 200) * WuWaGoUtil.GetMontagePlayRate() * delta / 1000f;
			double num3 = value.Z - (double)num2;
			if (num3 <= (double)groundZ.Value)
			{
				DeathSnapTempLocation.Set(value.X, value.Y, (double)groundZ.Value);
				Role.SetActorWorldLocation(DeathSnapTempLocation);
				animInstance.Montage_JumpToSection(SectionFall, montage);
				return EClimbDeathPhase.Done;
			}
			DeathSnapTempLocation.Set(value.X, value.Y, num3);
			Role.SetActorWorldLocation(DeathSnapTempLocation);
			return phase;
		}
		default:
			return phase;
		}
	}

	private float? SolveGroundZ()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		Nullable worldLocation = Role.GetWorldLocation();
		if (!worldLocation.HasValue)
		{
			return null;
		}
		FVectorDouble value = worldLocation.Value;
		UWorld world = GlobalData.World;
		UObject? actorAsObject = Role.GetActorAsObject();
		AActor val = (AActor)(object)((actorAsObject is AActor) ? actorAsObject : null);
		if (world == null || val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		UTraceLineElement traceTypeElement = TraceElementModel.Instance.GetTraceTypeElement<UTraceLineElement>(KuroTraceTypeQuery.IkGround, (UObject)(object)world, false, true);
		((UTraceBaseElement)traceTypeElement).ActorsToIgnore.Add(val);
		DeathSnapTempLocation.Set(value.X, value.Y, value.Z + 50.0);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)traceTypeElement, (IVector)(object)DeathSnapTempLocation);
		DeathSnapTempLocation.Set(value.X, value.Y, value.Z + -5000.0);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)traceTypeElement, (IVector)(object)DeathSnapTempLocation);
		if (!TraceElementCommon.Instance.LineTrace(traceTypeElement, "WuWaGo.ClimbDeath.Ground"))
		{
			return null;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)traceTypeElement).HitResult;
		if (hitResult == null)
		{
			return null;
		}
		int num = hitResult.Actors.Num();
		for (int i = 0; i < num; i++)
		{
			AActor val2 = hitResult.Actors.Get(i).Get();
			if (val2 != null && ((UnrealObject)val2).IsValid() && val2 is BP_WuWaGo_LandBox_C)
			{
				return hitResult.ImpactPointZ_Array.Get(i) + Role.GetCapsuleHalfHeight();
			}
		}
		return null;
	}

	private bool ShouldWaitAnimBeforeExit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)RoleType == 0;
	}

	static HurtCapability()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
	}
}
