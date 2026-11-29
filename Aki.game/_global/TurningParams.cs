using System;

internal class TurningParams
{
	public bool NeedTurn;

	public float AddRate;

	public float TotalTime;

	public float StartAngle;

	public float EndAngle;

	public float PreFrameAngle;

	public bool IsInit;

	public bool IsRootMotionValid;

	public TurningParams(float totalTime)
	{
		TotalTime = totalTime;
	}

	public void CalcTurningRate(CharacterActorComponent actorComp, float startTime, float deltaTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		CharacterAnimationComponent component = ((EntityComponent)actorComp).Entity.GetComponent<CharacterAnimationComponent>();
		EndAngle = component.MainAnimInstance.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_LOOK, TotalTime - startTime, false, false);
		StartAngle = component.MainAnimInstance.GetMainAnimsCurveValueWithDelta(CharacterNameDefines.Instance.ROOT_LOOK, 0f, false, false);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)((EntityComponent)actorComp).Entity).Id);
		buffer[1] = ("endAngle", EndAngle);
		buffer[2] = ("startTime", startTime);
		buffer[3] = ("startAngle", StartAngle);
		instance.Info((ELogModule)86, (ELogAuthor)6, "TurnAdd 1058338", (ReadOnlySpan<(string, object)>)buffer);
		float num = EndAngle - StartAngle;
		if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null))
		{
			float num2 = MathUtils.Instance.WrapAngle(GravityUtils.Instance.GetAngleOffsetFromCurrentToInput(actorComp));
			float num3 = (IsRootMotionValid ? (num2 - num) : num2);
			float addRate = num3 / num;
			AddRate = addRate;
			NeedTurn = true;
			PreFrameAngle = StartAngle;
			IsInit = true;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)((EntityComponent)actorComp).Entity).Id);
			buffer2[1] = ("needAddAngle", num3);
			buffer2[2] = ("Current", actorComp.ActorRotationProxy);
			buffer2[3] = ("Input", actorComp.InputRotatorProxy);
			buffer2[4] = ("Delta", num2);
			instance2.Info((ELogModule)86, (ELogAuthor)6, "TurnAdd 1058338", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}
}
