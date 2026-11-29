using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.Monster.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class AiConditionEvents
{
	private readonly List<ConditionEventPair> ConditionEventPairs = new List<ConditionEventPair>();

	private readonly Dictionary<UKuroActorEventBinder, double> DestroyEvents = new Dictionary<UKuroActorEventBinder, double>();

	private readonly AiController AiController;

	public AiConditionEvents(AiController aiController)
	{
		AiController = aiController;
	}

	private void OnSceneItemDestroy(Entity entity)
	{
		BaseActorComponent component = entity.GetComponent<BaseActorComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return;
		}
		double num = Vector.DistSquared(AiController.CharActorComp.ActorLocationProxy, component.ActorLocationProxy);
		foreach (KeyValuePair<UKuroActorEventBinder, double> destroyEvent in DestroyEvents)
		{
			UKuroActorEventBinder key = destroyEvent.Key;
			double value = destroyEvent.Value;
			if (num < value)
			{
				key.Callback.Broadcast(component.Owner, true);
			}
		}
	}

	public void AddConditionEvent(SAiConditions conditions, UKuroBooleanEventBinder eventBinder)
	{
		ConditionEventPair conditionEventPair = new ConditionEventPair();
		conditionEventPair.InitConditions(conditions, eventBinder, AiController.CharActorComp);
		ConditionEventPairs.Add(conditionEventPair);
	}

	public bool RemoveConditionEvent(UKuroBooleanEventBinder eventBinder)
	{
		int num = 0;
		foreach (ConditionEventPair conditionEventPair in ConditionEventPairs)
		{
			if (conditionEventPair.EventBinder == eventBinder)
			{
				conditionEventPair.Clear();
				break;
			}
			num++;
		}
		if (num < ConditionEventPairs.Count)
		{
			ConditionEventPairs.RemoveRange(num, ConditionEventPairs.Count - num);
			return true;
		}
		return false;
	}

	public void AddSceneItemDestroyEvent(double distance, UKuroActorEventBinder eventBinder)
	{
		if (DestroyEvents.Count == 0)
		{
			EventSystem.Instance.Add<Entity>(EEventName.OnSceneItemDurabilityEmpty, OnSceneItemDestroy);
		}
		DestroyEvents[eventBinder] = distance * distance;
	}

	public void RemoveSceneItemDestroyEvent(UKuroActorEventBinder eventBinder)
	{
		if (DestroyEvents.Remove(eventBinder) && DestroyEvents.Count == 0)
		{
			EventSystem.Instance.Remove(EEventName.OnSceneItemDurabilityEmpty, (Delegate)new Action<Entity>(OnSceneItemDestroy));
		}
	}

	public void Clear()
	{
		foreach (ConditionEventPair conditionEventPair in ConditionEventPairs)
		{
			conditionEventPair.Clear();
		}
		ConditionEventPairs.Clear();
		if (DestroyEvents.Count > 0)
		{
			EventSystem.Instance.Remove(EEventName.OnSceneItemDurabilityEmpty, (Delegate)new Action<Entity>(OnSceneItemDestroy));
		}
		DestroyEvents.Clear();
	}

	public void ResetAllConditionEvent()
	{
		foreach (ConditionEventPair conditionEventPair in ConditionEventPairs)
		{
			conditionEventPair.ResetConditions();
		}
	}
}
