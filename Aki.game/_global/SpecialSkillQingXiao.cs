using System;
using UnrealEngine;

public class SpecialSkillQingXiao(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private const string PROFILE_KEY = "SpecialSkillQingXiao";

	private const int DETECT_FLOOR_HEIGHT = 60;

	private bool InSwordRidingState;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private BaseAnimationComponent? AnimComp;

	private ITagTask? SpecialTagListener;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Vector TmpVector3 = Vector.Create();

	private readonly Vector TmpVector4 = Vector.Create();

	public override void OnStart()
	{
		Entity entity = ((EntityComponent)SpecialSkillComponent).Entity;
		TagComp = entity.GetComponent<BaseTagComponent>();
		ActorComp = entity.GetComponent<CharacterActorComponent>();
		AnimComp = entity.GetComponent<BaseAnimationComponent>();
		SpecialTagListener = TagComp?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.状态标识.御剑飞行状态"], OnSpecialTagChanged);
	}

	public override void OnTick(float delta)
	{
		if (InSwordRidingState)
		{
			UpdateSwordRidingMix();
		}
	}

	private void UpdateSwordRidingMix()
	{
		TmpVector4.DeepCopy(ActorComp.ActorForwardProxy);
		TmpVector4.MultiplyEqual((double)ActorComp.ScaledRadius);
		TmpVector.DeepCopy(ActorComp.ActorLocationProxy);
		TmpVector.AdditionEqual(TmpVector4);
		UKuroHitResult val = DetectFloor(TmpVector);
		if (val == null)
		{
			return;
		}
		TraceElementCommon.Instance.GetHitLocation(val, 0, (IVector)(object)TmpVector3);
		TmpVector.DeepCopy(ActorComp.ActorLocationProxy);
		TmpVector.SubtractionEqual(TmpVector4);
		UKuroHitResult val2 = DetectFloor(TmpVector);
		TraceElementCommon.Instance.GetHitLocation(val2, 0, (IVector)(object)TmpVector4);
		if (val2 == null)
		{
			return;
		}
		TmpVector.DeepCopy(TmpVector3);
		TmpVector.SubtractionEqual(TmpVector4);
		TmpVector2.DeepCopy(ActorComp.ActorGravityDirectProxy);
		TmpVector2.Normalize(9.99999993922529E-09);
		double num = TmpVector.DotProduct(TmpVector);
		if (!(num < 1E-06))
		{
			double num2 = TmpVector.DotProduct(TmpVector2);
			double x = Math.Sqrt(Math.Max(0.0, num - num2 * num2));
			double num3 = Math.Atan2(0.0 - num2, x);
			double num4 = MathUtils.Instance.RangeClamp(num3, -Math.PI, Math.PI, -1.0, 1.0);
			UAnimInstance? obj = AnimComp?.MainAnimInstance;
			UKuroAnimInstanceRole val3 = (UKuroAnimInstanceRole)(object)((obj is UKuroAnimInstanceRole) ? obj : null);
			if (val3 != null)
			{
				val3.SlideMix = (float)num4;
			}
		}
	}

	private UKuroHitResult? DetectFloor(Vector loc)
	{
		if (ActorComp == null)
		{
			return null;
		}
		UTraceSphereElement actorTrace = TraceElementModel.Instance.GetActorTrace();
		((UTraceBaseElement)actorTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		actorTrace.Radius = ActorComp.ScaledRadius;
		TmpVector2.DeepCopy(loc);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector2, 60f - actorTrace.Radius - ActorComp.ScaledHalfHeight);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector2);
		TmpVector2.DeepCopy(loc);
		GravityUtils.Instance.AddZnInGravityForActor(ActorComp, TmpVector2, -60f + actorTrace.Radius - ActorComp.ScaledHalfHeight);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)actorTrace, (IVector)(object)TmpVector2);
		((UTraceBaseElement)actorTrace).ActorsToIgnore.Empty(true);
		foreach (AActor item in WorldModel.Instance.ActorsToIgnoreSet)
		{
			((UTraceBaseElement)actorTrace).ActorsToIgnore.Add(item);
		}
		if (!TraceElementCommon.Instance.ShapeTrace((UShapeComponent)(object)((ACharacter)ActorComp.Actor).CapsuleComponent, (UTraceBaseElement)(object)actorTrace, "SpecialSkillQingXiao", "SpecialSkillQingXiao"))
		{
			return null;
		}
		return ((UTraceBaseElement)actorTrace).HitResult;
	}

	public override void OnEnd()
	{
		TagComp?.RemoveTagAddOrRemoveListener(GameplayTagDefine.EGameplayTagId["角色.R2T1QingxiaoMd10011.状态标识.御剑飞行状态"], OnSpecialTagChanged);
		SpecialTagListener?.EndTask();
		SpecialTagListener = null;
	}

	private void OnSpecialTagChanged(int tagId, bool bTagExists)
	{
		InSwordRidingState = bTagExists;
	}
}
