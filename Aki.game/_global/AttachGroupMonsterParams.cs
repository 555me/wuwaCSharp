using CSharpScript.Game.Utils;

internal class AttachGroupMonsterParams
{
	public Vector AttachStartLocation = Vector.Create();

	public Vector AttachEndLocation = Vector.Create();

	public Rotator AttachRotator = Rotator.Create();

	public Vector AnimEndLocation = Vector.Create();

	public Vector AnimDeltaLocation = Vector.Create();

	public Vector AnimScale = Vector.Create();

	public Vector PreFrameAnimLocation = Vector.Create();

	public float TotalAnimDuration;

	public float ElpasedDuration;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector1 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector2 = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpVector3 = Vector.Create();

	public void Initialize(CharacterActorComponent actorComp, Vector attachTargetLocation, float totalDuration)
	{
		ElpasedDuration = 0f;
		TotalAnimDuration = totalDuration;
		AnimationUtils.GetRootLocationCurveValue(((EntityComponent)actorComp).Entity, PreFrameAnimLocation);
		AnimationUtils.GetRootLocationCurveValueWithDelta(((EntityComponent)actorComp).Entity, totalDuration, AnimEndLocation);
		UpdateAttachLocation(actorComp, attachTargetLocation);
	}

	public void UpdateAttachLocation(CharacterActorComponent actorComp, Vector attachEndLocation)
	{
		if (!attachEndLocation.Equals(AttachEndLocation, 0.0001))
		{
			AttachStartLocation.DeepCopy(actorComp.FloorLocation);
			AttachEndLocation.DeepCopy(attachEndLocation);
			AnimEndLocation.Subtraction(PreFrameAnimLocation, AnimDeltaLocation);
			UpdateAnimationScale();
		}
	}

	private void UpdateAnimationScale()
	{
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		AttachEndLocation.Subtraction(AttachStartLocation, tmpVector);
		AttachRotator.Set(0f, (float)tmpVector.HeadingAngle(), 0f);
		MathUtils.Instance.InverseTransformPositionNoScale(Vector.ZeroVectorProxy, AttachRotator, AnimDeltaLocation, tmpVector2);
		AnimScale.Set((!MathUtils.Instance.IsNearlyZero(tmpVector2.X, (double?)0.0001)) ? (tmpVector.X / tmpVector2.X) : 1.0, (!MathUtils.Instance.IsNearlyZero(tmpVector2.Y, (double?)0.0001)) ? (tmpVector.Y / tmpVector2.Y) : 1.0, (!MathUtils.Instance.IsNearlyZero(tmpVector2.Z, (double?)0.0001)) ? (tmpVector.Z / tmpVector2.Z) : 1.0);
	}

	public Vector StepFrameLocationOffset(CharacterActorComponent actorComp, float frameDeltaTime)
	{
		ElpasedDuration += frameDeltaTime;
		Vector tmpVector = TmpVector1;
		Vector tmpVector2 = TmpVector2;
		Vector tmpVector3 = TmpVector3;
		if (ElpasedDuration > TotalAnimDuration)
		{
			tmpVector.DeepCopy(AnimEndLocation);
		}
		else
		{
			AnimationUtils.GetRootLocationCurveValue(((EntityComponent)actorComp).Entity, tmpVector);
		}
		tmpVector.Subtraction(PreFrameAnimLocation, tmpVector2);
		PreFrameAnimLocation.DeepCopy(tmpVector);
		MathUtils.Instance.InverseTransformPosition(Vector.ZeroVectorProxy, AttachRotator, AnimScale, tmpVector2, tmpVector3);
		return tmpVector3;
	}
}
