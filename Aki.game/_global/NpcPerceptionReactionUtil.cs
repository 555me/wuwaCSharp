using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game;
using CSharpScript.Game.Module.Plot.Flow;
using UnrealEngine;

public class NpcPerceptionReactionUtil
{
	private const int BUBBLE_RANDOM_MAX = 100;

	private const int TURN_SPEED = 20000;

	private const int BUBBLE_TIME = 3;

	public static void TurnToPlayer(Entity entity)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		BaseCharacterComponent component = entity.GetComponent<BaseCharacterComponent>();
		Vector actorLocationProxy = component.ActorLocationProxy;
		Vector actorLocationProxy2 = Global.BaseCharacter.CharacterActorComponent.ActorLocationProxy;
		Vector val = Vector.Create();
		actorLocationProxy2.Subtraction(actorLocationProxy, val);
		val.Z = 0.0;
		val.Normalize(9.99999993922529E-09);
		Rotator val2 = Rotator.Create();
		val.ToOrientationRotator((IRotator)(object)val2);
		BaseMoveComponent component2 = entity.GetComponent<BaseMoveComponent>();
		if (component2 != null)
		{
			component2.SmoothCharacterRotation((IRotator)(object)val2, 20000f, Time.Instance.DeltaTimeSeconds);
		}
		else
		{
			component.SetActorRotation(val2.ToUeRotator(), "NpcPerformUnderAttackState.TurnToPlayer");
		}
	}

	public static void ShowHeadDialog(Entity entity, float bubbleRate, IBubbleIndex flow)
	{
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (MathUtils.Instance.GetRandomFloatNumber(0f, 100f) > bubbleRate)
		{
			return;
		}
		PawnHeadInfoComponent component = entity.GetComponent<PawnHeadInfoComponent>();
		if (component == null)
		{
			return;
		}
		ShowTalk randomFlow = FlowConfig.Instance.GetRandomFlow(((IFlowIndex)flow).FlowListName, ((IFlowIndex)flow).FlowId, ((UnrealUObject)entity.GetComponent<BaseCharacterComponent>().Actor).GetName(), flow.StateId);
		if (randomFlow == null || randomFlow.TalkItems.Count == 0)
		{
			return;
		}
		ITalkItem val = randomFlow.TalkItems[0];
		if (!StringUtils.IsEmpty(val.TidTalk))
		{
			string localTextNew = ConfigMultiTextLang.GetLocalTextNew(val.TidTalk, (string)null);
			if (val.WaitTime.HasValue && val.WaitTime > 0f)
			{
				component.SetDialogueText(localTextNew, val.WaitTime.Value);
			}
			else
			{
				component.SetDialogueText(localTextNew, 3f);
			}
		}
	}
}
