using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Gameplay.WuWaGo;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role.Capability;

public class AttackCapability : CapabilityBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass4_0
	{
		public bool hitResolved;

		public CustomPromise<UniTaskVoid> hitPromise;

		public AttackCapability _003C_003E4__this;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPerformAttackAnim_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public AttackCapability _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			AttackCapability attackCapability = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00da;
				}
				List<UAnimMontage> roleAttackAnimations = WuWaGoGlobal.GetRoleAttackAnimations(attackCapability.RoleType);
				UAnimMontage val = WuWaGoUtil.PickRandomMontage(roleAttackAnimations);
				if (val != null)
				{
					float animRootMotionTranslationScale = attackCapability.ComputeRootMotionScale(val);
					attackCapability.Role.SetAnimRootMotionTranslationScale(animRootMotionTranslationScale);
					goto IL_00da;
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("attackerId", attackCapability.Role.Id);
				buffer[1] = ("type", attackCapability.RoleType);
				buffer[2] = ("animationsNum", roleAttackAnimations.Count);
				instance.Warn((ELogModule)351, (ELogAuthor)19, "攻击动画未找到", (ReadOnlySpan<(string, object)>)buffer);
				goto end_IL_000e;
				IL_00da:
				try
				{
					Awaiter val3;
					if (num != 0)
					{
						UniTask val2 = WuWaGoUtil.PlayMontageWithRootMotion(attackCapability.Role, val);
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPerformAttackAnim_003Ed__5>(ref val3, ref this);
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
						attackCapability.Role.SetAnimRootMotionTranslationScale(1f);
					}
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

	private const int DEFAULT_ATTACK_MONTAGE_ORIGINAL_FORWARD_CM = 700;

	private const float ATTACK_RM_SCALE_MIN = 0.1f;

	private const int ATTACK_RM_SCALE_MAX = 5;

	public AttackCapability(WuWaGoRole role)
		: base(role)
	{
	}

	public IAttackSession Attack()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass4_0 CS_0024_003C_003E8__locals8 = new _003C_003Ec__DisplayClass4_0();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.hitPromise = new CustomPromise<UniTaskVoid>();
		CS_0024_003C_003E8__locals8.hitResolved = false;
		Role.RegisterAttackHitListener(ResolveHit);
		UniTask finished = FinishedAsync();
		return new AttackSession
		{
			HitOrFinished = UniTask<UniTaskVoid>.op_Implicit(CS_0024_003C_003E8__locals8.hitPromise.Promise),
			Finished = finished
		};
		[AsyncStateMachine(typeof(_003C_003Ec__DisplayClass4_0._003C_003CAttack_003Eg__FinishedAsync_007C1_003Ed))]
		UniTask FinishedAsync()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass4_0._003C_003CAttack_003Eg__FinishedAsync_007C1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals8;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass4_0._003C_003CAttack_003Eg__FinishedAsync_007C1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
		void ResolveHit()
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			if (!CS_0024_003C_003E8__locals8.hitResolved)
			{
				CS_0024_003C_003E8__locals8.hitResolved = true;
				CS_0024_003C_003E8__locals8.hitPromise.SetResult(default(UniTaskVoid));
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPerformAttackAnim_003Ed__5))]
	private UniTask PerformAttackAnim()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPerformAttackAnim_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPerformAttackAnim_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private float ComputeRootMotionScale(UAnimMontage montage)
	{
		BP_WuWaGo_C setting = WuWaGoGlobal.Setting;
		if (setting == null || !((UnrealObject)setting).IsValid())
		{
			return 1f;
		}
		float num = (float)setting.SingleGridSize / 2f;
		int num2 = 700;
		float num3 = num / (float)num2;
		if (num3 < 0.1f || num3 > 5f)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("montage", montage);
			buffer[1] = ("raw", num3);
			instance.Warn((ELogModule)351, (ELogAuthor)19, "攻击 RM scale 超出安全区间，已 clamp", (ReadOnlySpan<(string, object)>)buffer);
		}
		return Math.Min(5f, Math.Max(0.1f, num3));
	}
}
