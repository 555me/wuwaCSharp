using System;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Move;

public class CharacterRollComponent : EntityComponent
{
	private CharacterMoveComponent? MoveComp;

	private FVector RefFloorNormal = new FVector();

	private float TargetSpeed = 1200f;

	private float Friction = 0.1f;

	private float AccelOnGround = 1000f;

	private float Gravity = 1960f;

	private float StepUpHeight = 100f;

	private float MaxSpeed = 4000f;

	public override Type[] Dependencies => new Type[1] { typeof(CharacterMoveComponent) };

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	private void OnMoveRoll(float deltaSeconds)
	{
		UKuroMovementBPLibrary.KuroRoll(deltaSeconds, MoveComp.CharacterMovement, TargetSpeed, Friction, AccelOnGround, ref RefFloorNormal, Gravity, StepUpHeight, MaxSpeed);
	}

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnStart()
	{
		MoveComp = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveRoll, OnMoveRoll);
		return true;
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveRoll, OnMoveRoll);
		return true;
	}

	public void EnterRoll(float targetSpeed, float friction, float accelOnGround, float gravity, float stepUpHeight, float maxSpeed)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		TargetSpeed = targetSpeed;
		Friction = friction;
		AccelOnGround = accelOnGround;
		Gravity = gravity;
		StepUpHeight = stepUpHeight;
		MaxSpeed = maxSpeed;
		MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 9,
			Context = "[CharacterRollComponent.EnterRoll]"
		});
	}

	public void LeaveRoll()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		MoveComp?.ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)3,
			Context = "[CharacterRollComponent.LeaveRoll]"
		});
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterRollComponent characterRollComponent = (CharacterRollComponent)(object)componentTemplate;
		if (characterRollComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		RefFloorNormal = characterRollComponent.RefFloorNormal;
		TargetSpeed = characterRollComponent.TargetSpeed;
		Friction = characterRollComponent.Friction;
		AccelOnGround = characterRollComponent.AccelOnGround;
		Gravity = characterRollComponent.Gravity;
		StepUpHeight = characterRollComponent.StepUpHeight;
		MaxSpeed = characterRollComponent.MaxSpeed;
		return true;
	}

	public CharacterRollComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
