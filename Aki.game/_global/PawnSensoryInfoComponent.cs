using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class PawnSensoryInfoComponent : EntityComponent
{
	public const int PERCEPTION_SEARCH_RANGE = 2000;

	private float LogicRangeInternal;

	private bool IsInRangeInternal;

	private bool IsAlreadyInitDefaultInternal;

	private readonly double PlayerDistSquaredInternal = double.MaxValue;

	private PlayerPerceptionEvent? DefaultRangeEvent;

	private readonly HashSet<PlayerPerceptionEvent> PerceptionsEvents = new HashSet<PlayerPerceptionEvent>();

	private PlayerPerceptionEvent? LogicRangeEvent;

	public double PlayerDistSquared => PlayerDistSquaredInternal;

	public double PlayerDist => Math.Sqrt(PlayerDistSquaredInternal);

	public float LogicRange => LogicRangeInternal;

	public bool IsInLogicRange => IsInRangeInternal;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	protected override void OnEnable()
	{
		((EntityComponent)this).OnEnable();
		if (PerceptionsEvents.Count > 0 && ((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
		{
			UKuroPerceptionInterface.MarkElementDisable(((EntityComponent)this).Entity.GameBudgetManagedToken, false);
		}
	}

	protected override void OnDisable(string reason)
	{
		((EntityComponent)this).OnDisable(reason);
		if (PerceptionsEvents.Count > 0 && ((EntityComponent)this).Entity.GameBudgetManagedToken != 0)
		{
			UKuroPerceptionInterface.MarkElementDisable(((EntityComponent)this).Entity.GameBudgetManagedToken, true);
		}
	}

	public PlayerPerceptionEvent CreatePerceptionEvent(float enterDistance, uint entityToken = 0u, Action? onEnter = null, Action? onLeave = null, Action? onDestroy = null, Func<bool>? enterCondition = null, float leaveDistance = -1f, Vector? locationOffset = null)
	{
		PlayerPerceptionEvent playerPerceptionEvent = EnvironmentalPerceptionController.Instance.CreatePlayerPerceptionEvent();
		PerceptionsEvents.Add(playerPerceptionEvent);
		playerPerceptionEvent.Init(enterDistance, entityToken, onEnter, onLeave, onDestroy, enterCondition, leaveDistance, locationOffset);
		if (entityToken != 0)
		{
			UKuroPerceptionInterface.MarkElementDisable(entityToken, !((EntityComponent)this).Entity.Active);
		}
		return playerPerceptionEvent;
	}

	public void DeletePerceptionEvent(PlayerPerceptionEvent @event)
	{
		PerceptionsEvents.Remove(@event);
		EnvironmentalPerceptionController.Instance.DestroyPlayerPerceptionEvent(@event);
	}

	private void ClearPerceptionEvent()
	{
		foreach (PlayerPerceptionEvent perceptionsEvent in PerceptionsEvents)
		{
			EnvironmentalPerceptionController.Instance.DestroyPlayerPerceptionEvent(perceptionsEvent);
		}
		PerceptionsEvents.Clear();
	}

	public void RegisterPerceptionEvent()
	{
		uint gameBudgetManagedToken = ((EntityComponent)this).Entity.GameBudgetManagedToken;
		if (gameBudgetManagedToken == 0)
		{
			return;
		}
		foreach (PlayerPerceptionEvent perceptionsEvent in PerceptionsEvents)
		{
			if (!perceptionsEvent.IsValid())
			{
				perceptionsEvent.Register(gameBudgetManagedToken);
			}
		}
		UKuroPerceptionInterface.MarkElementDisable(gameBudgetManagedToken, !((EntityComponent)this).Entity.Active);
	}

	protected override void OnActivate()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		Entity entity = ((EntityComponent)this).Entity;
		uint entityToken = ((entity != null) ? entity.GameBudgetManagedToken : 0u);
		if ((int)component.GetEntityType() == 0)
		{
			ExecuteInDefaultRange();
		}
		else
		{
			if (DefaultRangeEvent != null)
			{
				DeletePerceptionEvent(DefaultRangeEvent);
				DefaultRangeEvent = null;
			}
			DefaultRangeEvent = CreatePerceptionEvent(2000f, entityToken, ExecuteInDefaultRange);
		}
		if (LogicRangeEvent == null && LogicRangeInternal > 0f)
		{
			LogicRangeEvent = CreatePerceptionEvent(LogicRangeInternal, entityToken, OnRangeEnter, OnRangeLeave);
		}
	}

	public void SetLogicRange(float range)
	{
		if (!(range > LogicRangeInternal))
		{
			return;
		}
		LogicRangeInternal = range;
		if (LogicRangeEvent != null)
		{
			LogicRangeEvent.UpdateDistance(range);
			return;
		}
		uint gameBudgetManagedToken = ((EntityComponent)this).Entity.GameBudgetManagedToken;
		if (gameBudgetManagedToken != 0)
		{
			LogicRangeEvent = CreatePerceptionEvent(range, gameBudgetManagedToken, OnRangeEnter, OnRangeLeave);
		}
	}

	private void OnRangeEnter()
	{
		IsInRangeInternal = true;
		if (!IsAlreadyInitDefaultInternal)
		{
			ExecuteInDefaultRange();
		}
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.EnterLogicRange);
		EventSystem.Instance.Emit(EEventName.PlayerSenseTargetEnter, ((ObjectBase)((EntityComponent)this).Entity).Id);
	}

	private void OnRangeLeave()
	{
		IsInRangeInternal = false;
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.LeaveLogicRange);
		EventSystem.Instance.Emit(EEventName.PlayerSenseTargetLeave, ((ObjectBase)((EntityComponent)this).Entity).Id);
	}

	protected override bool OnEnd()
	{
		LogicRangeEvent = null;
		DefaultRangeEvent = null;
		ClearPerceptionEvent();
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.LeaveLogicRange);
		EventSystem.Instance.Emit(EEventName.PlayerSenseTargetLeave, ((ObjectBase)((EntityComponent)this).Entity).Id);
		return true;
	}

	private void ExecuteInDefaultRange()
	{
		if (!IsAlreadyInitDefaultInternal)
		{
			IsAlreadyInitDefaultInternal = true;
			if (DefaultRangeEvent != null)
			{
				DeletePerceptionEvent(DefaultRangeEvent);
				DefaultRangeEvent = null;
			}
		}
	}

	public string GetDebugString()
	{
		string text = "";
		text = text + "DefaultRangeToken: " + (DefaultRangeEvent?.EventToken.ToString() ?? "undefined") + "\n";
		text += $"LogicRangeToken: {LogicRangeEvent?.EventToken.ToString() ?? "undefined"}; LogicRange: {LogicRangeInternal}; IsInRangeInternal: {IsInLogicRange}\nLogicRangeInfo:\n";
		if (LogicRangeEvent != null)
		{
			text += UKuroPerceptionInterface.GetPlayerPerceptionDebugString(LogicRangeEvent.EventToken);
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PawnSensoryInfoComponent pawnSensoryInfoComponent = (PawnSensoryInfoComponent)(object)componentTemplate;
		LogicRangeInternal = pawnSensoryInfoComponent.LogicRangeInternal;
		IsInRangeInternal = pawnSensoryInfoComponent.IsInRangeInternal;
		IsAlreadyInitDefaultInternal = pawnSensoryInfoComponent.IsAlreadyInitDefaultInternal;
		if (pawnSensoryInfoComponent.DefaultRangeEvent == null)
		{
			DefaultRangeEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DefaultRangeEvent), "DefaultRangeEvent"))
		{
			return false;
		}
		if (pawnSensoryInfoComponent.PerceptionsEvents != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<PlayerPerceptionEvent>(PerceptionsEvents), "PerceptionsEvents"))
		{
			return false;
		}
		if (pawnSensoryInfoComponent.LogicRangeEvent == null)
		{
			LogicRangeEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LogicRangeEvent), "LogicRangeEvent"))
		{
			return false;
		}
		return true;
	}
}
