using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class PawnPerceptionComponent : EntityComponent
{
	private const int DISTANCE_OFFSET = 100;

	private const int INTERACT_LOGIC_OFFSET = 100;

	private BaseActorComponent? OwnActor;

	private bool IsInInteractRangeInternal;

	private bool IsInInteractForbiddenRangeInternal;

	private readonly bool IsInAdsorbRangeInternal;

	private bool IsInSightRangeInternal;

	public bool NearbyEnable;

	private bool IsEnterNearby;

	private PlayerPerceptionEvent? NearbyTrackingEvent;

	private TMap<int, int>? MonitorConditionIds;

	private PawnSensoryInfoComponent? PawnSensoryInfo;

	protected int ConfigId;

	private PlayerPerceptionEvent? InteractEvent;

	private PlayerPerceptionEvent? ForbiddenRangeEvent;

	private readonly Dictionary<int, PlayerPerceptionEvent> InteractEventWithTagsInternal = new Dictionary<int, PlayerPerceptionEvent>();

	private readonly Dictionary<int, PlayerPerceptionEvent> OffsetOptionInteractEvent = new Dictionary<int, PlayerPerceptionEvent>();

	private readonly HashSet<int> OptionWithOffsetInRange = new HashSet<int>();

	private PlayerPerceptionEvent? SightEvent;

	private PlayerPerceptionEvent? GuideEvent;

	public bool IsInInteractRange => IsInInteractRangeInternal;

	public bool IsInInteractForbiddenRange => IsInInteractForbiddenRangeInternal;

	public bool InAnyOptionWithOffsetRange => OptionWithOffsetInRange.Count > 0;

	public bool IsInAdsorbRange => IsInAdsorbRangeInternal;

	public bool IsInSightRange => IsInSightRangeInternal;

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public void SetInteractRange(float inRange, float exitRange = 0f, Vector? offset = null)
	{
		PawnSensoryInfo.SetLogicRange((float)((double)Math.Max(inRange + 100f, exitRange) + ((offset != null) ? offset.Size() : 0.0)));
		if (InteractEvent != null)
		{
			InteractEvent.UpdateDistance(inRange, (exitRange == 0f) ? inRange : exitRange);
			return;
		}
		PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
		Entity entity = ((EntityComponent)this).Entity;
		InteractEvent = pawnSensoryInfo.CreatePerceptionEvent(inRange, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
		{
			IsInInteractRangeInternal = true;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnInEntityInteractRangeChange, p1: true);
		}, () =>
		{
			IsInInteractRangeInternal = false;
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnInEntityInteractRangeChange, p1: false);
		}, null, null, exitRange, offset);
	}

	public void SetInteractForbiddenRange(float inRange, float exitRange = 0f, Vector? offset = null)
	{
		if (ForbiddenRangeEvent != null)
		{
			ForbiddenRangeEvent.UpdateDistance(inRange, (exitRange == 0f) ? inRange : exitRange);
			return;
		}
		PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
		Entity entity = ((EntityComponent)this).Entity;
		ForbiddenRangeEvent = pawnSensoryInfo.CreatePerceptionEvent(inRange, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
		{
			IsInInteractForbiddenRangeInternal = true;
		}, () =>
		{
			IsInInteractForbiddenRangeInternal = false;
		}, null, null, exitRange, offset);
	}

	public void SetInteractRangeWithTags(int tagId, float inRange, float exitRange = 0f, Vector? offset = null, Action? enterEvent = null, Action? leaveEvent = null)
	{
		PawnSensoryInfo.SetLogicRange((float)((double)Math.Max(inRange + 100f, exitRange) + ((offset != null) ? offset.Size() : 0.0)));
		if (InteractEventWithTagsInternal.ContainsKey(tagId))
		{
			InteractEventWithTagsInternal[tagId].UpdateDistance(inRange, (exitRange == 0f) ? inRange : exitRange);
			return;
		}
		PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
		Entity entity = ((EntityComponent)this).Entity;
		PlayerPerceptionEvent value = pawnSensoryInfo.CreatePerceptionEvent(inRange, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
		{
			if (enterEvent != null)
			{
				enterEvent();
			}
		}, () =>
		{
			if (leaveEvent != null)
			{
				leaveEvent();
			}
		}, null, null, exitRange, offset);
		InteractEventWithTagsInternal[tagId] = value;
	}

	public void SetOffsetOptionInteractRange(int optionId, float inRange, float exitRange = 0f, Vector? offset = null, Action? enterEvent = null, Action? leaveEvent = null)
	{
		PawnSensoryInfo.SetLogicRange((float)((double)Math.Max(inRange + 100f, exitRange) + ((offset != null) ? offset.Size() : 0.0)));
		if (OffsetOptionInteractEvent.ContainsKey(optionId))
		{
			OffsetOptionInteractEvent[optionId].UpdateDistance(inRange, (exitRange == 0f) ? inRange : exitRange);
		}
		PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
		Entity entity = ((EntityComponent)this).Entity;
		PlayerPerceptionEvent value = pawnSensoryInfo.CreatePerceptionEvent(inRange, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
		{
			if (enterEvent != null)
			{
				enterEvent();
			}
			OptionWithOffsetInRange.Add(optionId);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnInEntityInteractRangeChange, p1: true);
		}, () =>
		{
			if (leaveEvent != null)
			{
				leaveEvent();
			}
			OptionWithOffsetInRange.Remove(optionId);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnInEntityInteractRangeChange, p1: false);
		}, null, null, exitRange, offset);
		OffsetOptionInteractEvent[optionId] = value;
	}

	public void SetSightRange(float inRange)
	{
		PawnSensoryInfo.SetLogicRange(inRange);
		if (SightEvent != null)
		{
			SightEvent.UpdateDistance(inRange);
			return;
		}
		PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
		Entity entity = ((EntityComponent)this).Entity;
		SightEvent = pawnSensoryInfo.CreatePerceptionEvent(inRange, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
		{
			IsInSightRangeInternal = true;
		}, () =>
		{
			IsInSightRangeInternal = false;
		});
	}

	public void SetGuideRange(float inRange)
	{
		PawnSensoryInfo.SetLogicRange(inRange);
		if (GuideEvent != null)
		{
			GuideEvent.UpdateDistance(inRange);
			return;
		}
		PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
		Entity entity = ((EntityComponent)this).Entity;
		GuideEvent = pawnSensoryInfo.CreatePerceptionEvent(inRange, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
		{
			EventSystem.Instance.Emit(EEventName.OnGuideRangeEnter, ((ObjectBase)((EntityComponent)this).Entity).Id);
		});
	}

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		MonitorConditionIds = new TMap<int, int>();
		ConfigId = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetPbDataId();
		return true;
	}

	protected override bool OnInit()
	{
		PawnSensoryInfo = ((EntityComponent)this).Entity.GetComponent<PawnSensoryInfoComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		OwnActor = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		AActor? owner = OwnActor.Owner;
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			Log.Instance.Error((ELogModule)75, (ELogAuthor)7, "[PawnPerceptionComponent.OnStart] 非法Actor", new ReadOnlySpan<(string, object)>(("PbDataId", (object)component.GetPbDataId())));
			return false;
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.LeaveLogicRange, OnLeaveLogicRange);
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)this).Entity, EEventName.OnUpdateNearbyEnable, (Delegate)new Action<bool>(OnUpdateNearbyEnable));
		return true;
	}

	protected override void OnActivate()
	{
		SceneItemNearbyTrackingComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemNearbyTrackingComponent>();
		if (component != null)
		{
			float value = component.ShowRange.Value;
			float value2 = component.HideRange.Value;
			NearbyEnable = component.EnableTracking;
			IsEnterNearby = false;
			PawnSensoryInfoComponent? pawnSensoryInfo = PawnSensoryInfo;
			Entity entity = ((EntityComponent)this).Entity;
			NearbyTrackingEvent = pawnSensoryInfo.CreatePerceptionEvent(value, (entity != null) ? entity.GameBudgetManagedToken : 0u, () =>
			{
				IsEnterNearby = true;
				EventSystem.Instance.Emit<Entity>(EEventName.OnEnterNearbyTrackRange, ((EntityComponent)this).Entity);
			}, () =>
			{
				IsEnterNearby = false;
				EventSystem.Instance.Emit<Entity>(EEventName.OnLeaveNearbyTrackRange, ((EntityComponent)this).Entity);
			}, null, () => NearbyEnable, value2);
			PawnSensoryInfo.SetLogicRange(value);
			PawnSensoryInfo.SetLogicRange(value2 + 100f);
		}
	}

	protected override bool OnEnd()
	{
		if (IsEnterNearby)
		{
			EventSystem.Instance.Emit<Entity>(EEventName.RemoveNearbyTrack, ((EntityComponent)this).Entity);
		}
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.LeaveLogicRange, OnLeaveLogicRange);
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)this).Entity, EEventName.OnUpdateNearbyEnable, (Delegate)new Action<bool>(OnUpdateNearbyEnable));
		InteractEvent = null;
		ForbiddenRangeEvent = null;
		SightEvent = null;
		GuideEvent = null;
		NearbyTrackingEvent = null;
		InteractEventWithTagsInternal.Clear();
		MonitorConditionIds.Empty(0);
		return true;
	}

	private void OnLeaveLogicRange()
	{
		if (IsEnterNearby)
		{
			IsEnterNearby = false;
			EventSystem.Instance.Emit<Entity>(EEventName.OnLeaveNearbyTrackRange, ((EntityComponent)this).Entity);
		}
	}

	private void OnUpdateNearbyEnable(bool enable)
	{
		bool nearbyEnable = NearbyEnable;
		NearbyEnable = enable;
		IsEnterNearby = false;
		if (!nearbyEnable & enable)
		{
			ResetConditionalPerceptionEvent();
		}
	}

	private void ResetConditionalPerceptionEvent()
	{
		SceneItemNearbyTrackingComponent component = ((EntityComponent)this).Entity.GetComponent<SceneItemNearbyTrackingComponent>();
		if (component != null && component.EnableConditionalPerception)
		{
			uint gameBudgetManagedToken = ((EntityComponent)this).Entity.GameBudgetManagedToken;
			if (gameBudgetManagedToken != 0 && NearbyTrackingEvent != null)
			{
				NearbyTrackingEvent.Unregister();
				NearbyTrackingEvent.Register(gameBudgetManagedToken);
			}
		}
	}

	public string GetDebugString()
	{
		string text = "";
		text += $"InteractRangeToken: {InteractEvent?.EventToken.ToString() ?? "undefined"}; IsInRangeInternal: {IsInInteractRangeInternal}\nInteractRangeInfo:\n";
		if (InteractEvent != null)
		{
			text += UKuroPerceptionInterface.GetPlayerPerceptionDebugString(InteractEvent.EventToken);
		}
		if (OffsetOptionInteractEvent.Count > 0)
		{
			text += "\nOptionInteractRangeInfo:\n";
			foreach (PlayerPerceptionEvent value in OffsetOptionInteractEvent.Values)
			{
				text = text + UKuroPerceptionInterface.GetPlayerPerceptionDebugString(value.EventToken) + "\n";
			}
		}
		return text;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PawnPerceptionComponent pawnPerceptionComponent = (PawnPerceptionComponent)(object)componentTemplate;
		if (pawnPerceptionComponent.OwnActor == null)
		{
			OwnActor = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OwnActor), "OwnActor"))
		{
			return false;
		}
		IsInInteractRangeInternal = pawnPerceptionComponent.IsInInteractRangeInternal;
		IsInInteractForbiddenRangeInternal = pawnPerceptionComponent.IsInInteractForbiddenRangeInternal;
		IsInSightRangeInternal = pawnPerceptionComponent.IsInSightRangeInternal;
		NearbyEnable = pawnPerceptionComponent.NearbyEnable;
		IsEnterNearby = pawnPerceptionComponent.IsEnterNearby;
		if (pawnPerceptionComponent.NearbyTrackingEvent == null)
		{
			NearbyTrackingEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)NearbyTrackingEvent), "NearbyTrackingEvent"))
		{
			return false;
		}
		if (pawnPerceptionComponent.MonitorConditionIds == null)
		{
			MonitorConditionIds = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int, int>(MonitorConditionIds), "MonitorConditionIds"))
		{
			return false;
		}
		if (pawnPerceptionComponent.PawnSensoryInfo == null)
		{
			PawnSensoryInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnSensoryInfo), "PawnSensoryInfo"))
		{
			return false;
		}
		ConfigId = pawnPerceptionComponent.ConfigId;
		if (pawnPerceptionComponent.InteractEvent == null)
		{
			InteractEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractEvent), "InteractEvent"))
		{
			return false;
		}
		if (pawnPerceptionComponent.ForbiddenRangeEvent == null)
		{
			ForbiddenRangeEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForbiddenRangeEvent), "ForbiddenRangeEvent"))
		{
			return false;
		}
		if (pawnPerceptionComponent.InteractEventWithTagsInternal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractEventWithTagsInternal), "InteractEventWithTagsInternal"))
		{
			return false;
		}
		if (pawnPerceptionComponent.OffsetOptionInteractEvent != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OffsetOptionInteractEvent), "OffsetOptionInteractEvent"))
		{
			return false;
		}
		if (pawnPerceptionComponent.OptionWithOffsetInRange != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(OptionWithOffsetInRange), "OptionWithOffsetInRange"))
		{
			return false;
		}
		if (pawnPerceptionComponent.SightEvent == null)
		{
			SightEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SightEvent), "SightEvent"))
		{
			return false;
		}
		if (pawnPerceptionComponent.GuideEvent == null)
		{
			GuideEvent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GuideEvent), "GuideEvent"))
		{
			return false;
		}
		return true;
	}
}
