using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.FixedHook;
using Aki.Game.NewWorld.Character.Role.Mecha.Stunt;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CodeSkill_Mecha_Burrow_Hook : CodeSkillBase
{
	private enum EBurrowPhase
	{
		None,
		ToHookPoint,
		ToTargetPos
	}

	private const float MAX_SPEED = 3000f;

	private static readonly int PHASE_1_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.机甲通用.特技.钻洞特技.阶段一"];

	private static readonly int PHASE_2_TAG_ID = GameplayTagDefine.EGameplayTagId["角色.机甲通用.特技.钻洞特技.阶段二"];

	private CharacterActorComponent? ActorCompInternal;

	private CharacterBezierMoveComponent? BezierCompInternal;

	private CharacterAnimationComponent? AnimCompInternal;

	private BaseTagComponent? TagCompInternal;

	private readonly Vector HookLocation = Vector.Create();

	private readonly Vector BurrowTargetPos = Vector.Create();

	private readonly Vector StartSpeed = Vector.Create();

	private readonly Vector EndSpeed = Vector.Create();

	private readonly Vector HookDirect = Vector.Create();

	private EBurrowPhase Phase;

	private long HookBuffId;

	private bool SkillBuffAdded;

	private CharacterActorComponent? ActorComp => ActorCompInternal ?? (ActorCompInternal = Entity.GetComponent<CharacterActorComponent>());

	private CharacterBezierMoveComponent? BezierComp => BezierCompInternal ?? (BezierCompInternal = Entity.GetComponent<CharacterBezierMoveComponent>());

	private CharacterAnimationComponent? AnimComp => AnimCompInternal ?? (AnimCompInternal = Entity.GetComponent<CharacterAnimationComponent>());

	private BaseTagComponent? TagComp => TagCompInternal ?? (TagCompInternal = Entity.GetComponent<BaseTagComponent>());

	public CodeSkill_Mecha_Burrow_Hook(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		Phase = EBurrowPhase.None;
		HookBuffId = 0L;
		long hookBuffId = 0L;
		if (TryGetTargetSnapshot(skill.SkillId, out var snapshot))
		{
			Vector hookLocation = HookLocation;
			FVectorDouble hookLocation2 = snapshot.HookLocation;
			hookLocation.FromUeVector(ref hookLocation2);
			Vector burrowTargetPos = BurrowTargetPos;
			hookLocation2 = snapshot.BurrowTargetPos;
			burrowTargetPos.FromUeVector(ref hookLocation2);
			hookBuffId = FixedHookBuffDefine.GetMechaHookBuffId(snapshot);
		}
		else
		{
			if (!TryGetStuntTarget(out Vector targetPos))
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲穿洞钩锁：没有有效的穿洞目标", default(ReadOnlySpan<(string, object)>));
				EndSelf(skill);
				return;
			}
			CharacterActorComponent actorComp = ActorComp;
			if (actorComp == null)
			{
				EndSelf(skill);
				return;
			}
			HookLocation.DeepCopy(actorComp.ActorLocationProxy);
			BurrowTargetPos.DeepCopy(targetPos);
		}
		if (BurrowTargetPos.IsNearlyZero(9.999999747378752E-05))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲穿洞钩锁：出洞点无效", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		CharacterActorComponent actorComp2 = ActorComp;
		CharacterBezierMoveComponent bezierComp = BezierComp;
		if (actorComp2 == null || bezierComp == null)
		{
			EndSelf(skill);
			return;
		}
		Entity.GetComponent<CharacterSkillComponent>()?.SetLastActivateSkillTime(UGameplayStatics.GetGamePlayTimeSeconds((UObject)(object)actorComp2.Actor));
		actorComp2.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 17,
			Context = "[CodeSkill_Mecha_Burrow_Hook.OnBegin]"
		});
		NotifyAnimFixHookDirect(actorComp2, HookLocation);
		BurrowTargetPos.Subtraction(HookLocation, EndSpeed);
		if (EndSpeed.IsNearlyZero(9.999999747378752E-05))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲穿洞钩锁：出洞点与钩索点重合", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		EndSpeed.GetSafeNormal(EndSpeed, 9.99999993922529E-09);
		EndSpeed.MultiplyEqual(3000.0);
		HookLocation.Subtraction(actorComp2.ActorLocationProxy, StartSpeed);
		StartSpeed.GetSafeNormal(StartSpeed, 9.99999993922529E-09);
		StartSpeed.MultiplyEqual(actorComp2.ActorVelocityProxy.Size());
		bezierComp.SetConfig(actorComp2.ActorLocationProxy, HookLocation, StartSpeed, EndSpeed, 3000f, EBezierMoveFacingMode.Facing3D);
		bezierComp.StartBezierMove();
		TagComp?.AddTag(PHASE_1_TAG_ID);
		HookBuffId = hookBuffId;
		Phase = EBurrowPhase.ToHookPoint;
		AddSkillBuff(skill);
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (Phase == EBurrowPhase.None)
		{
			return;
		}
		CharacterBezierMoveComponent bezierComp = BezierComp;
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null || !((EntityComponent)actorComp).Valid || bezierComp == null || !((EntityComponent)bezierComp).Valid)
		{
			EndSelf(skill);
		}
		else if (!bezierComp.Moving)
		{
			if (Phase == EBurrowPhase.ToHookPoint)
			{
				StartMoveToTargetPos(skill);
			}
			else
			{
				EndSelf(skill);
			}
		}
	}

	public override void OnEnd(Skill skill)
	{
		RemoveHookBuff(skill);
		Phase = EBurrowPhase.None;
		BezierComp?.StopBezierMove();
		BaseTagComponent? tagComp = TagComp;
		tagComp?.RemoveTag(PHASE_1_TAG_ID);
		tagComp?.RemoveTag(PHASE_2_TAG_ID);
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
				Reason = "机甲穿洞钩锁技能开始添加Buff"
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
			component?.RemoveBuff(7101002002L, -1, "机甲穿洞钩锁到达钩锁点或技能结束移除Buff", skill.CombatMessageId);
			if (hookBuffId == 7101002002L)
			{
				return;
			}
		}
		if (hookBuffId > 0)
		{
			component?.RemoveBuff(hookBuffId, -1, "机甲穿洞钩锁到达钩锁点或技能结束移除钩锁表现Buff", skill.CombatMessageId);
		}
	}

	private IFixedHookService? GetFixedHookService()
	{
		return SceneInteractSessionHostResolver.ResolveForOwner(Entity)?.FindFixedHookService(((ObjectBase)Entity).Id, ESceneInteractType.MechaBurrowHook);
	}

	private bool TryGetTargetSnapshot(int skillId, out FixedHookTargetSnapshot snapshot)
	{
		IFixedHookService? fixedHookService = GetFixedHookService();
		if (fixedHookService != null && fixedHookService.TryGetTargetSnapshot(out snapshot) && snapshot.SkillId == skillId)
		{
			return true;
		}
		snapshot = default;
		return false;
	}

	private bool TryGetStuntTarget(out Vector targetPos)
	{
		targetPos = null;
		IMechStuntService mechStuntService = SceneInteractSessionHostResolver.ResolveForOwner(Entity)?.FindStuntService();
		if (mechStuntService == null || !mechStuntService.TryGetStuntConfig(out MechStuntConfig config))
		{
			return false;
		}
		Vector targetPosition = config.TargetPosition;
		if (targetPosition == null)
		{
			return false;
		}
		targetPos = targetPosition;
		return true;
	}

	private void NotifyAnimFixHookDirect(CharacterActorComponent actorComp, Vector targetLocation)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (AnimComp?.GetAnimInstance() is IBPI_Animation_C iBPI_Animation_C)
		{
			targetLocation.Subtraction(actorComp.ActorLocationProxy, HookDirect);
			if (HookDirect.IsNearlyZero(9.999999747378752E-05))
			{
				BurrowTargetPos.Subtraction(actorComp.ActorLocationProxy, HookDirect);
			}
			iBPI_Animation_C.InterfaceFixHookDirect(HookDirect.ToUeVectorOld());
		}
	}

	private void StartMoveToTargetPos(Skill skill)
	{
		RemoveHookBuff(skill);
		CharacterActorComponent actorComp = ActorComp;
		StartSpeed.DeepCopy(actorComp.ActorVelocityProxy);
		if (StartSpeed.IsNearlyZero(9.999999747378752E-05))
		{
			CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, Entity, "机甲穿洞钩锁：进洞时速度为 0", default(ReadOnlySpan<(string, object)>));
			EndSelf(skill);
			return;
		}
		NotifyAnimFixHookDirect(actorComp, BurrowTargetPos);
		BezierComp.SetConfig(actorComp.ActorLocationProxy, BurrowTargetPos, StartSpeed, StartSpeed, 3000f, EBezierMoveFacingMode.Facing3D);
		BezierComp.StartBezierMove();
		BaseTagComponent? tagComp = TagComp;
		tagComp?.AddTag(PHASE_2_TAG_ID);
		tagComp?.RemoveTag(PHASE_1_TAG_ID);
		Phase = EBurrowPhase.ToTargetPos;
	}
}
