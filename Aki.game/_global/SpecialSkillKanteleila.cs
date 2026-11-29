using System;

public class SpecialSkillKanteleila(CharacterSpecialSkillComponent specialSkillComponent) : SpecialSkillBase(specialSkillComponent)
{
	private bool EnableAddMoveByInputDirect;

	private float MaxSpeed;

	private float Acceleration;

	private float Deceleration;

	private float CurrentSpeed;

	private float TotalTime;

	private float DelayTime;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector InputDirectCache = Vector.Create();

	private readonly Vector MoveDirCache = Vector.Create();

	public override void OnTick(float delta)
	{
		if (EnableAddMoveByInputDirect)
		{
			delta *= (float)TimeUtil.Instance.Millisecond;
			CharacterActorComponent component = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterActorComponent>();
			BaseMoveComponent component2 = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<BaseMoveComponent>();
			Vector moveDirectionCache = ((EntityComponent)SpecialSkillComponent).Entity.GetComponent<CharacterInputComponent>().GetMoveDirectionCache();
			Vector offset = GetOffset(component.InputDirectProxy, moveDirectionCache, delta);
			if (!offset.IsNearlyZero(9.999999747378752E-05))
			{
				component2?.MoveCharacter(offset, delta, "SpecialSkillKanteleila");
			}
		}
	}

	public void BeginAddMoveByInputDirect(float maxSpeed, float accelerationTime, float decelerationTime, float delayTime)
	{
		EnableAddMoveByInputDirect = true;
		CurrentSpeed = 0f;
		TotalTime = 0f;
		DelayTime = delayTime;
		InputDirectCache.Reset();
		MoveDirCache.Reset();
		MaxSpeed = ((maxSpeed > 0f) ? maxSpeed : 0f);
		Acceleration = ((accelerationTime > 0f) ? (MaxSpeed / accelerationTime) : 0f);
		Deceleration = ((decelerationTime > 0f) ? (MaxSpeed / decelerationTime) : 0f);
	}

	public override void EndAddMoveByInputDirect()
	{
		EnableAddMoveByInputDirect = false;
	}

	private Vector GetOffset(Vector inputDirect, Vector moveDirect, float delta)
	{
		if (!MoveDirCache.Equals(moveDirect, 9.999999747378752E-05))
		{
			TotalTime = 0f;
		}
		MoveDirCache.DeepCopy(moveDirect);
		TotalTime += delta;
		if (TotalTime < DelayTime || inputDirect.IsNearlyZero(9.999999747378752E-05))
		{
			CurrentSpeed -= Deceleration * delta;
			CurrentSpeed = MathF.Max(CurrentSpeed, 0f);
		}
		else
		{
			CurrentSpeed += Acceleration * delta;
			CurrentSpeed = MathF.Min(CurrentSpeed, MaxSpeed);
			InputDirectCache.DeepCopy(inputDirect);
		}
		TmpVector.DeepCopy(InputDirectCache);
		TmpVector.Normalize(9.99999993922529E-09);
		TmpVector.MultiplyEqual((double)(CurrentSpeed * delta));
		return TmpVector;
	}
}
