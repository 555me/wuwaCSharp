using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Effect;
using CSharpScript.Game.Module.WuwaGo.Controller.GameMode;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.Module.WuwaGo.Model.Role;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Controller.Role;

public abstract class WuWaGoMonsterControllerBase<TRole>(TRole role, WuWaGoGameData gameData, WuWaGoGameModeBase gameMode) : WuWaGoRoleController<TRole>(role, gameData, gameMode), IWuWaGoMonsterController where TRole : WuWaGoRole
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecutePostMovableFloorAttackJudgement_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoMonsterControllerBase<TRole> _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoMonsterControllerBase<TRole> wuWaGoMonsterControllerBase = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0034;
				}
				if (!wuWaGoMonsterControllerBase.Role.IsDead)
				{
					wuWaGoMonsterControllerBase.HideAttackRangeForBusy("WuWaGo.AttackRange.PostMovableFloorAttack");
					goto IL_0034;
				}
				goto end_IL_000e;
				IL_0034:
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = wuWaGoMonsterControllerBase.TryAttackForward().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CExecutePostMovableFloorAttackJudgement_003Ed__15>(ref val, ref this);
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
				finally
				{
					if (num < 0)
					{
						wuWaGoMonsterControllerBase.RestoreAttackRangeFromBusy("WuWaGo.AttackRange.Idle");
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSpawnAttackRangeEffect_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoMonsterControllerBase<TRole> _003C_003E4__this;

		private int _003Cseq_003E5__2;

		private Awaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoMonsterControllerBase<TRole> wuWaGoMonsterControllerBase = _003C_003E4__this;
			try
			{
				Awaiter<int> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010d;
				}
				string monsterAttackRangeEffect = WuWaGoGlobal.GetMonsterAttackRangeEffect(wuWaGoMonsterControllerBase.Role.Type);
				if (monsterAttackRangeEffect != null && !StringUtils.IsBlank(monsterAttackRangeEffect))
				{
					Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
					UObject actorAsObject = wuWaGoMonsterControllerBase.Role.GetActorAsObject();
					if (originTransform != null && wuWaGoMonsterControllerBase.Role.IsActorValid() && actorAsObject != null)
					{
						_003Cseq_003E5__2 = ++wuWaGoMonsterControllerBase.AttackRangeEffectRequestSeq;
						val = WuWaGoUtil.PlayEffectAtCoordinate(monsterAttackRangeEffect, originTransform, wuWaGoMonsterControllerBase.Role.Coordinate, wuWaGoMonsterControllerBase.GetAttackRangeEffectRotator(), actorAsObject).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int>, _003CSpawnAttackRangeEffect_003Ed__19>(ref val, ref this);
							return;
						}
						goto IL_010d;
					}
				}
				goto end_IL_000e;
				IL_010d:
				int result = val.GetResult();
				if (_003Cseq_003E5__2 != wuWaGoMonsterControllerBase.AttackRangeEffectRequestSeq)
				{
					EffectSystem.Instance.StopEffectById(result, "WuWaGo.AttackRange.Outdated", immediately: true);
				}
				else
				{
					wuWaGoMonsterControllerBase.AttackRangeEffectHandle = result;
					EffectSystem.Instance.SetEffectHidden(result, wuWaGoMonsterControllerBase.IsAttackRangeHidden, wuWaGoMonsterControllerBase.IsAttackRangeHidden ? "WuWaGo.AttackRange.SpawnHide" : "WuWaGo.AttackRange.SpawnShow");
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
	private struct _003CTakeAttack_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public WuWaGoMonsterControllerBase<TRole> _003C_003E4__this;

		public bool playBeHitAnim;

		public UAnimMontage deathMontage;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoMonsterControllerBase<TRole> wuWaGoMonsterControllerBase = _003C_003E4__this;
			try
			{
				if (num != 0)
				{
					wuWaGoMonsterControllerBase.HideAttackRangeForBusy("WuWaGo.AttackRange.Hurt");
				}
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = ((WuWaGoRoleController<TRole>)wuWaGoMonsterControllerBase).TakeAttack(playBeHitAnim, deathMontage);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTakeAttack_003Ed__14>(ref val2, ref this);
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
						wuWaGoMonsterControllerBase.RestoreAttackRangeFromBusy("WuWaGo.AttackRange.Idle");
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

	private int AttackRangeEffectHandle;

	private int AttackRangeEffectRequestSeq;

	private readonly Rotator TempAttackRangeRotator = Rotator.Create();

	private bool IsAttackRangeHidden;

	protected override bool OnCreate()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (!base.OnCreate())
		{
			return false;
		}
		SpawnAttackRangeEffect();
		HideAttackRangeForBusy("WuWaGo.AttackRange.Intro");
		return true;
	}

	public override void OnEnterRunning()
	{
		RestoreAttackRangeFromBusy("WuWaGo.AttackRange.Running");
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		AttackRangeEffectRequestSeq++;
		if (EffectSystem.Instance.IsValid(AttackRangeEffectHandle))
		{
			EffectSystem.Instance.StopEffectById(AttackRangeEffectHandle, "WuWaGo.AttackRange.Clear", immediately: true);
		}
		AttackRangeEffectHandle = 0;
	}

	protected override void OnBeforeExecuteAction()
	{
		HideAttackRangeForBusy("WuWaGo.AttackRange.Acting");
	}

	protected override void OnAfterExecuteAction()
	{
		RestoreAttackRangeFromBusy("WuWaGo.AttackRange.Idle");
	}

	public override void OnRollbackRestore()
	{
		base.OnRollbackRestore();
		SyncAttackRangeEffectTransform();
		if (Role.IsDead)
		{
			HideAttackRangeForBusy("WuWaGo.AttackRange.RollbackRestoreDead");
		}
		else
		{
			RestoreAttackRangeFromBusy("WuWaGo.AttackRange.RollbackRestore");
		}
	}

	public override void SyncRuntimePresentationAfterCoordinateChanged()
	{
		if (EffectSystem.Instance.IsValid(AttackRangeEffectHandle))
		{
			SyncAttackRangeEffectTransform();
		}
	}

	public override void HideAttackRangeEffect(string reason)
	{
		HideAttackRangeForBusy(reason);
	}

	public override void ShowAttackRangeEffect(string reason)
	{
		RestoreAttackRangeFromBusy(reason);
	}

	[AsyncStateMachine(typeof(WuWaGoMonsterControllerBase<>._003CTakeAttack_003Ed__14))]
	public override UniTask TakeAttack(bool playBeHitAnim, UAnimMontage? deathMontage = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTakeAttack_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.playBeHitAnim = playBeHitAnim;
		obj.deathMontage = deathMontage;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTakeAttack_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(WuWaGoMonsterControllerBase<>._003CExecutePostMovableFloorAttackJudgement_003Ed__15))]
	public UniTask ExecutePostMovableFloorAttackJudgement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePostMovableFloorAttackJudgement_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePostMovableFloorAttackJudgement_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideAttackRangeForBusy(string reason)
	{
		if (!IsAttackRangeHidden)
		{
			IsAttackRangeHidden = true;
			if (EffectSystem.Instance.IsValid(AttackRangeEffectHandle))
			{
				EffectSystem.Instance.SetEffectHidden(AttackRangeEffectHandle, bHidden: true, reason);
			}
		}
	}

	private void RestoreAttackRangeFromBusy(string reason)
	{
		if (IsAttackRangeHidden && !Role.IsDead)
		{
			IsAttackRangeHidden = false;
			if (EffectSystem.Instance.IsValid(AttackRangeEffectHandle))
			{
				SyncAttackRangeEffectTransform();
				EffectSystem.Instance.SetEffectHidden(AttackRangeEffectHandle, bHidden: false, reason);
			}
		}
	}

	private Rotator GetAttackRangeEffectRotator()
	{
		Rotator rotator = Role.Rotator;
		TempAttackRangeRotator.Set(rotator.Pitch, rotator.Yaw + 180f, rotator.Roll);
		return TempAttackRangeRotator;
	}

	[AsyncStateMachine(typeof(WuWaGoMonsterControllerBase<>._003CSpawnAttackRangeEffect_003Ed__19))]
	private UniTask SpawnAttackRangeEffect()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSpawnAttackRangeEffect_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSpawnAttackRangeEffect_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void SyncAttackRangeEffectTransform()
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		AActor sureEffectActor = EffectSystem.Instance.GetSureEffectActor(AttackRangeEffectHandle);
		if (sureEffectActor != null && ((UnrealObject)sureEffectActor).IsValid())
		{
			Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
			if (originTransform != null)
			{
				Vector worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, Role.Coordinate);
				Quat val = Quat.Create(0.0, 0.0, 0.0, 1.0);
				originTransform.GetRotation().Multiply(GetAttackRangeEffectRotator().Quaternion((Quat)null), val);
				sureEffectActor.D_K2_SetActorLocationAndRotation(worldPositionByCoordinate.ToUeVector(false), val.Rotator((Rotator)null).ToUeRotator(), false, ref WorldGlobal.SweepHitResult, false);
			}
		}
	}
}
