using UnrealEngine;

public class CodeSkill_Yangyang_XuliAttack(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private const int CHARGE_MONTAGE_INDEX = 0;

	private const float PRE_DELAY_MS = 270f;

	private const float SCALE_RESET_DELAY_MS = 430f;

	private const float BEHIND_ANGLE_DEG = 170f;

	private const float FAR_DISTANCE = 270f;

	private const float LERP_STEP = 0.1f;

	private const float ROOT_MOTION_SCALE_MAX = 1f;

	private const float ROOT_MOTION_SCALE_MIN = 0f;

	private float Lerp = 1f;

	private bool Switch;

	private bool TickActive;

	private TimerHandle? PreDelayTimer;

	private TimerHandle? ScaleResetTimer;

	private readonly Vector TmpDir = Vector.Create();

	public override void OnBegin(Skill skill)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		Lerp = 1f;
		Switch = false;
		TickActive = false;
		ClearTimers();
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
			return;
		}
		EntityHandle? skillTarget = SkillComp.SkillTarget;
		if (skillTarget != null && skillTarget.Valid)
		{
			PreDelayTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				PreDelayTimer = null;
				StartRootMotionTask();
			}), 270f, (Stat)null, (string)null, true, 1f);
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (!TickActive || Switch)
		{
			return;
		}
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		EntityHandle? skillTarget = SkillComp.SkillTarget;
		object obj;
		if (skillTarget == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = skillTarget.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (component != null && baseActorComponent != null)
		{
			double num = Vector.Dist(component.ActorLocationProxy, baseActorComponent.ActorLocationProxy);
			TmpDir.DeepCopy(baseActorComponent.ActorLocationProxy);
			TmpDir.SubtractionEqual(component.ActorLocationProxy);
			TmpDir.Normalize(9.99999993922529E-09);
			if (GravityUtils.Instance.GetAngleOffsetInGravityAbsForActor(component, component.ActorForwardProxy, TmpDir) > 170f && num > 270.0)
			{
				Lerp = MathUtils.Instance.Clamp(Lerp - 0.1f, 0f, 1f);
				SetRootMotionScale(Lerp);
			}
		}
	}

	public override void OnEnd(Skill skill)
	{
		SetRootMotionScale(1f);
		ClearTimers();
	}

	private void StartRootMotionTask()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		TickActive = true;
		ScaleResetTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			ScaleResetTimer = null;
			SetRootMotionScale(1f);
			Switch = true;
		}), 430f, (Stat)null, (string)null, true, 1f);
	}

	private void SetRootMotionScale(float scale)
	{
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			TsBaseCharacter actor = component.Actor;
			if (actor != null)
			{
				((ACharacter)actor).SetAnimRootMotionTranslationScale(scale);
			}
		}
	}

	private void ClearTimers()
	{
		if (PreDelayTimer != null)
		{
			TimerSystem.Instance.Remove(PreDelayTimer);
			PreDelayTimer = null;
		}
		if (ScaleResetTimer != null)
		{
			TimerSystem.Instance.Remove(ScaleResetTimer);
			ScaleResetTimer = null;
		}
	}
}
