using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CodeSkill_Mecha_Hook : CodeSkillBase
{
	private const float HOOK_MOVE_SPEED = 3000f;

	private const float FACE_TARGET_BUFFER_TIME = 200f;

	private const float HOOK_ARRIVE_MAX_OFFSET = 100f;

	private const float HOOK_ARRIVE_MAX_OFFSET_SQUARED = 10000f;

	private const float BLOCK_CHECK_INTERVAL_MS = 1000f;

	private const float BLOCK_STUCK_MAX_DISTANCE = 100f;

	private const float BLOCK_STUCK_MAX_DISTANCE_SQUARED = 10000f;

	private IFixedHookService? FixedHookService;

	private readonly Vector HookLocation = Vector.Create();

	private float MaxMoveSpeed = 3000f;

	private UCurveFloat? SpeedSampleCurve;

	private CharacterActorComponent? ActorCompInternal;

	private CharacterMoveComponent? MoveCompInternal;

	private CharacterAnimationComponent? AnimCompInternal;

	private readonly Vector HookDirect = Vector.Create();

	private readonly Vector ToTarget = Vector.Create();

	private readonly Vector ParallelOffset = Vector.Create();

	private readonly Vector PerpendicularOffset = Vector.Create();

	private readonly Vector MoveVelocity = Vector.Create();

	private readonly Rotator FaceRotator = Rotator.Create();

	private bool Hooking;

	private long HookBuffId;

	private bool SkillBuffAdded;

	private readonly Vector BlockAnchorLocation = Vector.Create();

	private bool HasBlockAnchor;

	private float BlockCheckElapsedMs;

	private bool InterruptToHover;

	private readonly Vector BlockOffset = Vector.Create();

	private CharacterActorComponent? ActorComp => ActorCompInternal ?? (ActorCompInternal = Entity.GetComponent<CharacterActorComponent>());

	private CharacterMoveComponent? MoveComp => MoveCompInternal ?? (MoveCompInternal = Entity.GetComponent<CharacterMoveComponent>());

	private CharacterAnimationComponent? AnimComp => AnimCompInternal ?? (AnimCompInternal = Entity.GetComponent<CharacterAnimationComponent>());

	public CodeSkill_Mecha_Hook(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		Hooking = false;
		HookBuffId = 0L;
		ResetBlockDetect();
		FixedHookService = GetFixedHookService();
		if (!TryGetTargetSnapshot(skill.SkillId, out var snapshot))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲钩锁：没有有效的钩索目标", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		Vector hookLocation = HookLocation;
		FVectorDouble hookLocation2 = snapshot.HookLocation;
		hookLocation.FromUeVector(ref hookLocation2);
		ResolveMoveSpeedConfig(snapshot.MechHookAcceleration);
		CharacterActorComponent actorComp = ActorComp;
		if (actorComp == null || MoveComp == null)
		{
			EndSelf(skill);
			return;
		}
		Entity.GetComponent<CharacterSkillComponent>()?.SetLastActivateSkillTime(UGameplayStatics.GetGamePlayTimeSeconds((UObject)(object)actorComp.Actor));
		HookLocation.Subtraction(actorComp.ActorLocationProxy, ToTarget);
		if (ToTarget.IsNearlyZero(9.999999747378752E-05))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲钩锁：角色已在钩索点上", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		ToTarget.GetSafeNormal(HookDirect, 9.99999993922529E-09);
		actorComp.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)5,
			Context = "[CodeSkill_Mecha_Hook.OnBegin]"
		});
		FaceHookTargetWithModelBuffer();
		NotifyAnimFixHookDirect();
		HookBuffId = FixedHookBuffDefine.GetMechaHookBuffId(snapshot);
		Hooking = true;
		AddSkillBuff(skill);
	}

	public override void OnTick(float delta, Skill skill)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (!Hooking)
		{
			return;
		}
		CharacterActorComponent actorComp = ActorComp;
		CharacterMoveComponent moveComp = MoveComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid || moveComp == null || !((EntityComponent)moveComp).Valid || !TryGetTargetSnapshot(skill.SkillId, out var snapshot))
		{
			EndSelf(skill);
			return;
		}
		Vector hookLocation = HookLocation;
		FVectorDouble hookLocation2 = snapshot.HookLocation;
		hookLocation.FromUeVector(ref hookLocation2);
		HookLocation.Subtraction(actorComp.ActorLocationProxy, ToTarget);
		if (ToTarget.DotProduct(HookDirect) <= 0.0 && GetPerpendicularOffsetSizeSquared() < 10000.0)
		{
			EndSelf(skill);
		}
		else if (!CheckBlockInterrupt(delta, skill, actorComp, moveComp))
		{
			ToTarget.GetSafeNormal(HookDirect, 9.99999993922529E-09);
			FaceHookTarget();
			MoveVelocity.DeepCopy(HookDirect);
			MoveVelocity.MultiplyEqual((double)CalcMoveSpeed(delta, actorComp));
			moveComp.SetForceSpeed((IVector)(object)MoveVelocity);
		}
	}

	public override void OnEnd(Skill skill)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		RemoveHookBuff(skill);
		Hooking = false;
		FixedHookService = null;
		bool interruptToHover = InterruptToHover;
		ResetBlockDetect();
		byte customMode = (byte)(interruptToHover ? 16 : 17);
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = customMode,
			Context = (interruptToHover ? "[CodeSkill_Mecha_Hook.OnEnd]阻挡打断转Hover" : "[CodeSkill_Mecha_Hook.OnEnd]")
		});
	}

	private void AddSkillBuff(Skill skill)
	{
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		if (component != null)
		{
			SkillBuffAdded = true;
			component.AddBuff(7101002002L, new AddBuffParam
			{
				InstigatorId = component.CreatureDataId,
				OuterStackCount = 1,
				PreMessageId = skill.CombatMessageId,
				Reason = "机甲钩锁技能开始添加Buff"
			});
		}
	}

	private void RemoveHookBuff(Skill skill)
	{
		long hookBuffId = HookBuffId;
		HookBuffId = 0L;
		CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
		if (SkillBuffAdded)
		{
			SkillBuffAdded = false;
			component?.RemoveBuff(7101002002L, -1, "机甲钩锁技能结束移除Buff", skill.CombatMessageId);
			if (hookBuffId == 7101002002L)
			{
				return;
			}
		}
		if (hookBuffId > 0)
		{
			component?.RemoveBuff(hookBuffId, -1, "机甲钩锁技能结束移除钩锁表现Buff", skill.CombatMessageId);
		}
	}

	private void ResolveMoveSpeedConfig(IMechHookAcceleration? acceleration)
	{
		MaxMoveSpeed = ((acceleration != null && acceleration.MaxSpeed > 0) ? ((float)acceleration.MaxSpeed) : 3000f);
		SpeedSampleCurve = null;
		string text = ((acceleration != null) ? acceleration.SpeedSampleCurve : null);
		if (!string.IsNullOrEmpty(text))
		{
			SpeedSampleCurve = ResourceSystem.Instance.Load<UCurveFloat>(text, "js_undefined");
			if (SpeedSampleCurve == null)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, $"机甲钩锁：速度采样曲线加载失败，按 {MaxMoveSpeed} 匀速，Path={text}", default(ReadOnlySpan<(string, object)>));
			}
		}
	}

	private float CalcMoveSpeed(float delta, CharacterActorComponent actorComp)
	{
		UCurveFloat speedSampleCurve = SpeedSampleCurve;
		if (speedSampleCurve == null)
		{
			return MaxMoveSpeed;
		}
		float num = MathUtils.Instance.Clamp((float)(actorComp.ActorVelocityProxy.Size() / (double)MaxMoveSpeed), 0f, 1f);
		float num2 = 0f;
		if (!UKuroSceneItemMoveComponent.FindTimeByValueIn01Curve(speedSampleCurve, num, ref num2, 100, 1E-06f))
		{
			SpeedSampleCurve = null;
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, $"机甲钩锁：速度采样曲线反查失败，改为按 {MaxMoveSpeed} 匀速，SpeedRatio={num}", default(ReadOnlySpan<(string, object)>));
			return MaxMoveSpeed;
		}
		return MaxMoveSpeed * speedSampleCurve.GetFloatValue(num2 + delta / 1000f);
	}

	private bool CheckBlockInterrupt(float delta, Skill skill, CharacterActorComponent actorComp, CharacterMoveComponent moveComp)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UCharacterMovementComponent characterMovement = moveComp.CharacterMovement;
		if (characterMovement == null)
		{
			ResetBlockDetect();
			return false;
		}
		FVector val = characterMovement.Kuro_GetBlockDirectWhenMove();
		if (val.SizeSquared() <= 0f)
		{
			ResetBlockDetect();
			return false;
		}
		if (!HasBlockAnchor)
		{
			BlockAnchorLocation.DeepCopy(actorComp.ActorLocationProxy);
			HasBlockAnchor = true;
			BlockCheckElapsedMs = 0f;
			return false;
		}
		BlockCheckElapsedMs += delta;
		if (BlockCheckElapsedMs < 1000f)
		{
			return false;
		}
		BlockCheckElapsedMs = 0f;
		actorComp.ActorLocationProxy.Subtraction(BlockAnchorLocation, BlockOffset);
		if (BlockOffset.SizeSquared() <= 10000.0)
		{
			CombatLog.Instance.Info(CombatLog.EDebugModule.Skill, Entity, "机甲钩锁：遭遇阻挡自动打断，转入Hover", default(ReadOnlySpan<(string, object)>));
			InterruptToHover = true;
			EndSelf(skill);
			return true;
		}
		BlockAnchorLocation.DeepCopy(actorComp.ActorLocationProxy);
		return false;
	}

	private void ResetBlockDetect()
	{
		HasBlockAnchor = false;
		BlockCheckElapsedMs = 0f;
		InterruptToHover = false;
	}

	private double GetPerpendicularOffsetSizeSquared()
	{
		ToTarget.ProjectOnToNormal(HookDirect, ParallelOffset);
		ToTarget.Subtraction(ParallelOffset, PerpendicularOffset);
		return PerpendicularOffset.SizeSquared();
	}

	private void CalcFaceRotator()
	{
		MathUtils.Instance.LookRotationUpFirst(ToTarget, MoveComp.GravityUp, (object)FaceRotator);
	}

	private void FaceHookTargetWithModelBuffer()
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		CalcFaceRotator();
		if (AnimComp == null)
		{
			ActorComp.SetActorRotation(FaceRotator.ToUeRotator(), "机甲钩锁面向目标", sweep: true);
		}
		else
		{
			AnimComp.SetLocationAndRotatorWithModelBuffer(ActorComp.ActorLocationProxy.ToUeVector(false), FaceRotator.ToUeRotator(), 200f, "机甲钩锁面向目标", ESetRotationPriority.Skill, sweep: false);
		}
	}

	private void FaceHookTarget()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		CalcFaceRotator();
		ActorComp.SetActorRotation(FaceRotator.ToUeRotator(), "机甲钩锁面向目标", sweep: false);
	}

	private IFixedHookService? GetFixedHookService()
	{
		return SceneInteractSessionHostResolver.ResolveForOwner(Entity)?.FindFixedHookService(((ObjectBase)Entity).Id, ESceneInteractType.MechaFixedHook);
	}

	private bool TryGetTargetSnapshot(int skillId, out FixedHookTargetSnapshot snapshot)
	{
		IFixedHookService? fixedHookService = FixedHookService;
		if (fixedHookService != null && fixedHookService.TryGetTargetSnapshot(out snapshot) && snapshot.SkillId == skillId)
		{
			return true;
		}
		snapshot = default;
		return false;
	}

	private void NotifyAnimFixHookDirect()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp?.GetAnimInstance() is IBPI_Animation_C iBPI_Animation_C)
		{
			iBPI_Animation_C.InterfaceFixHookDirect(ToTarget.ToUeVectorOld());
		}
	}
}
