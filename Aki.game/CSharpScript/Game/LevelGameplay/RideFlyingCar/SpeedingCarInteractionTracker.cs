using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.NewWorld.Pawn.Component;

namespace CSharpScript.Game.LevelGamePlay.RideFlyingCar;

public sealed class SpeedingCarInteractionTracker
{
	private sealed class InteractionRecord
	{
		public required Entity Entity;

		public required int EntityId;

		public readonly HashSet<long> ExistingFlowIds = new HashSet<long>();

		public readonly HashSet<long> RelatedFlowIds = new HashSet<long>();
	}

	private readonly Dictionary<PawnInteractNewComponent, InteractionRecord> Records = new Dictionary<PawnInteractNewComponent, InteractionRecord>();

	private readonly Dictionary<long, int?> ActiveFlowEntities = new Dictionary<long, int?>();

	private readonly List<PawnInteractNewComponent> CompletedTargets = new List<PawnInteractNewComponent>();

	private bool IsStarted;

	public bool IsInteracting { get; private set; }

	public event Action? StateChanged;

	public void Start()
	{
		if (!IsStarted)
		{
			IsStarted = true;
			EventSystem.Instance.Add<IEntityPartInteractPoint>(EEventName.EntityPartInteractAttempt, OnInteractAttempt);
		}
	}

	public void Tick()
	{
		if (!IsStarted || Records.Count == 0)
		{
			return;
		}
		CollectActiveFlows();
		CompletedTargets.Clear();
		foreach (var (pawnInteractNewComponent2, interactionRecord2) in Records)
		{
			bool flag = ((EntityComponent)pawnInteractNewComponent2).Valid && ((ObjectBase)interactionRecord2.Entity).Valid && ((ObjectBase)interactionRecord2.Entity).Id == interactionRecord2.EntityId && ((EntityComponent)pawnInteractNewComponent2).Entity == interactionRecord2.Entity;
			bool flag2 = false;
			foreach (KeyValuePair<long, int?> activeFlowEntity in ActiveFlowEntities)
			{
				activeFlowEntity.Deconstruct(out var key, out var value);
				long item = key;
				int? num = value;
				if (flag)
				{
					value = num;
					int entityId = interactionRecord2.EntityId;
					if (value == entityId && !interactionRecord2.ExistingFlowIds.Contains(item))
					{
						interactionRecord2.RelatedFlowIds.Add(item);
					}
				}
				flag2 |= interactionRecord2.RelatedFlowIds.Contains(item);
			}
			if ((!flag || (!pawnInteractNewComponent2.GetIsExecutingInteract() && pawnInteractNewComponent2.CanInteraction)) && !flag2)
			{
				CompletedTargets.Add(pawnInteractNewComponent2);
			}
		}
		foreach (PawnInteractNewComponent completedTarget in CompletedTargets)
		{
			Records.Remove(completedTarget);
		}
		CompletedTargets.Clear();
		SetInteracting(Records.Count > 0);
	}

	public void Clear()
	{
		if (IsStarted)
		{
			EventSystem.Instance.Remove<IEntityPartInteractPoint>(EEventName.EntityPartInteractAttempt, OnInteractAttempt);
			IsStarted = false;
		}
		Records.Clear();
		ActiveFlowEntities.Clear();
		CompletedTargets.Clear();
		SetInteracting(value: false);
	}

	private void OnInteractAttempt(IEntityPartInteractPoint point)
	{
		WorldEntity entity = point.GetEntityHandle().Entity;
		PawnInteractNewComponent pawnInteractNewComponent = ((entity != null) ? ((Entity)entity).GetComponent<PawnInteractNewComponent>() : null);
		if (!IsStarted || entity == null || !((ObjectBase)entity).Valid || pawnInteractNewComponent == null || !((EntityComponent)pawnInteractNewComponent).Valid)
		{
			return;
		}
		if (!Records.ContainsKey(pawnInteractNewComponent))
		{
			InteractionRecord interactionRecord = new InteractionRecord
			{
				Entity = (Entity)(object)entity,
				EntityId = ((ObjectBase)entity).Id
			};
			CollectActiveFlows();
			foreach (KeyValuePair<long, int?> activeFlowEntity in ActiveFlowEntities)
			{
				activeFlowEntity.Deconstruct(out var key, out var value);
				long item = key;
				value = value;
				int id = ((ObjectBase)entity).Id;
				if (value == id)
				{
					interactionRecord.ExistingFlowIds.Add(item);
				}
			}
			Records.Add(pawnInteractNewComponent, interactionRecord);
		}
		SetInteracting(value: true);
	}

	private void CollectActiveFlows()
	{
		ActiveFlowEntities.Clear();
		PlotModel instance = PlotModel.Instance;
		if (instance.IsInPlot)
		{
			long? flowIncId = instance.PlotResult.FlowIncId;
			if (flowIncId.HasValue)
			{
				long valueOrDefault = flowIncId.GetValueOrDefault();
				AddActiveFlow(valueOrDefault, instance.CurContext);
			}
		}
		foreach (PlotInfo plotPending in instance.PlotPendingList)
		{
			AddActiveFlow(plotPending.FlowIncId, plotPending.Context);
		}
	}

	private void AddActiveFlow(long flowIncId, GeneralContext? context)
	{
		EntityContext? obj = ((context == null) ? null : GeneralContext.ExtractContext<EntityContext>(context, EGeneralContextType.Entity));
		ActiveFlowEntities[flowIncId] = obj?.EntityId;
	}

	private void SetInteracting(bool value)
	{
		if (IsInteracting != value)
		{
			IsInteracting = value;
			StateChanged?.Invoke();
		}
	}
}
