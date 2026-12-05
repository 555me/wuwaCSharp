using System.Collections.Generic;
using CSharpScript.Game.Utils.CombatStateMachine;
using UnrealEngine;

namespace CSharpScript.Game.AI.StateMachine.State;

public class AiStateMachineStateCollisionChannel(AiStateMachineBase stateMachineNode, CombatStateMachineDefine.Fsm.State state) : AiStateMachineState(stateMachineNode, state)
{
	public List<int>? IgnoreChannels;

	private readonly Dictionary<int, Dictionary<UShapeComponent, ECollisionResponse>> OriginalResponses = new Dictionary<int, Dictionary<UShapeComponent, ECollisionResponse>>();

	protected override bool OnInit(CombatStateMachineDefine.Fsm.State state)
	{
		IgnoreChannels = state.BindCollisionChannel.IgnoreChannels;
		return true;
	}

	public override void OnActivate(AiStateMachineBase? lastState = null, long? contextId = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((AActor)Node.ActorComponent.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UShapeComponent.StaticClass()));
		foreach (int ignoreChannel in IgnoreChannels)
		{
			OriginalResponses[ignoreChannel] = new Dictionary<UShapeComponent, ECollisionResponse>();
			Dictionary<UShapeComponent, ECollisionResponse> dictionary = OriginalResponses[ignoreChannel];
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				UShapeComponent val3 = (UShapeComponent)(object)((val2 is UShapeComponent) ? val2 : null);
				TEnumAsByte<ECollisionResponse> collisionResponseToChannel = ((UPrimitiveComponent)val3).GetCollisionResponseToChannel((ECollisionChannel)ignoreChannel);
				dictionary[val3] = TEnumAsByte<ECollisionResponse>.op_Implicit(collisionResponseToChannel);
				((UPrimitiveComponent)val3).SetCollisionResponseToChannel((ECollisionChannel)ignoreChannel, (ECollisionResponse)0);
			}
		}
	}

	public override void OnDeactivate(AiStateMachineBase? nextState = null, long? contextId = null)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		TArray<UActorComponent> val = ((AActor)Node.ActorComponent.Actor).K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(UShapeComponent.StaticClass()));
		foreach (int ignoreChannel in IgnoreChannels)
		{
			if (!OriginalResponses.TryGetValue(ignoreChannel, out Dictionary<UShapeComponent, ECollisionResponse> value))
			{
				continue;
			}
			for (int i = 0; i < val.Num(); i++)
			{
				UActorComponent val2 = val.Get(i);
				UShapeComponent val3 = (UShapeComponent)(object)((val2 is UShapeComponent) ? val2 : null);
				if (value.TryGetValue(val3, out var value2))
				{
					((UPrimitiveComponent)val3).SetCollisionResponseToChannel((ECollisionChannel)ignoreChannel, value2);
				}
			}
		}
		OriginalResponses.Clear();
	}
}
