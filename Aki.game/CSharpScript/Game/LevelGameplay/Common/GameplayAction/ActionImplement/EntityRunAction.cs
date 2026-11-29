using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.Common.GameplayAction.ActionImplement;

public class EntityRunAction : EntityMoveAction
{
	private readonly Vector MoveDirection = Vector.Create();

	private readonly Vector TempVector = Vector.Create();

	private readonly Rotator TempRotator = Rotator.Create();

	protected override void OnExecuteAction()
	{
		BaseActorComponent moveActorComp = GetMoveActorComp();
		if (moveActorComp == null)
		{
			FinishExecute();
			return;
		}
		TargetLocation.Subtraction(moveActorComp.ActorLocationProxy, MoveDirection);
		MoveDirection.Normalize(9.99999993922529E-09);
	}

	protected override void OnInterruptAction()
	{
	}

	public override void TickAction(float delta)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent moveActorComp = GetMoveActorComp();
		if (moveActorComp == null)
		{
			FinishExecute();
			return;
		}
		IRunConfig runConfig = Config as IRunConfig;
		Vector actorLocationProxy = moveActorComp.ActorLocationProxy;
		TargetLocation.Subtraction(actorLocationProxy, TempVector);
		double num = TempVector.SizeSquared();
		float num2 = runConfig.MoveSpeed * delta * 0.001f;
		if ((double)(num2 * num2) > num)
		{
			moveActorComp.SetActorLocationAndRotation(TargetLocation.ToUeVector(false), TargetRotator.ToUeRotator(), "EntityRunAction");
			if (moveActorComp is CharacterActorComponent characterActorComponent)
			{
				characterActorComponent.SetInputRotator((IRotator)(object)TempRotator);
			}
			FinishExecute();
			return;
		}
		TempVector.DeepCopy(MoveDirection);
		TempVector.MultiplyEqual((double)num2);
		TempVector.AdditionEqual(actorLocationProxy);
		Rotator actorRotationProxy = moveActorComp.ActorRotationProxy;
		if (!actorRotationProxy.Equals2((IRotator)(object)TargetRotator, 0.0001f))
		{
			TempRotator.DeepCopy(TargetRotator);
			MathUtils.Instance.RotatorInterpConstantTo(actorRotationProxy, TempRotator, delta * 0.001f, runConfig.RotateSpeed, TempRotator);
			moveActorComp.SetActorLocationAndRotation(TempVector.ToUeVector(false), TempRotator.ToUeRotator(), "EntityRunAction");
			if (moveActorComp is CharacterActorComponent characterActorComponent2)
			{
				characterActorComponent2.SetInputRotator((IRotator)(object)TempRotator);
			}
		}
		else
		{
			moveActorComp.SetActorLocation(TempVector.ToUeVector(false), "EntityRunAction", sweep: false);
		}
	}
}
