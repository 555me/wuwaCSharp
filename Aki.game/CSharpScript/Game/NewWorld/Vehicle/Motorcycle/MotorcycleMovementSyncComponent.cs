using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Vehicle.Motorcycle;

public class MotorcycleMovementSyncComponent : VehicleMovementSyncComponent
{
	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedPostActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	private void MotorSubStateChanged(EMotorSubState newState, EMotorSubState oldState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Expected I4, but got Unknown
		if (ActorComp.IsMoveAutonomousProxy)
		{
			MotorPositionStatePush val = MotorPositionStatePush.Create();
			val.PositionState = (int)newState;
			val.EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId());
			Net.Instance.Send((EPushMessageId)28875, (IMessage)(object)val);
		}
	}

	protected override void OnPostActivate()
	{
		((EntityComponent)this).OnPostActivate();
		EventSystem.Instance.AddWithTarget<EMotorSubState, EMotorSubState>(((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, MotorSubStateChanged);
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<EMotorSubState, EMotorSubState>(((EntityComponent)this).Entity, EEventName.MotorSubStateModeChange, MotorSubStateChanged);
		return base.OnEnd();
	}
}
