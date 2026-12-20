using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

public class EntityToLoadFilterChain : FilterChain<EntityHandle>
{
	private readonly PriorityQueue<EntityHandleCallbackPair> QueuedHeapInternal;

	private readonly Dictionary<EntityHandle, EntityHandleCallbackPair> QueuedEntitiesLookupInternal = new Dictionary<EntityHandle, EntityHandleCallbackPair>();

	private readonly List<EntityHandle> QueuedEntitiesPriorityDirty = new List<EntityHandle>();

	private readonly Vector CachedCharacterLocation = Vector.Create();

	private readonly Vector CachedCharacterForward = Vector.Create();

	private readonly Vector CharacterVelocityForward = Vector.Create();

	private readonly Vector TempEntityForward = Vector.Create();

	private readonly Stat UpdatePriorityStat = Stat.Create("WaitEntityToLoadTask.UpdatePriority", "", "");

	private readonly Stat RefreshEntityToLoadParamStat = Stat.Create("EntityToLoadFilterChain.RefreshEntityToLoadParamStat", "", "");

	private int QueueOrder;

	public EntityToLoadParam EntityToLoadParam { get; } = new EntityToLoadParam();

	public PriorityQueue<EntityHandleCallbackPair> QueuedHeap => QueuedHeapInternal;

	public IReadOnlyDictionary<EntityHandle, EntityHandleCallbackPair> QueuedEntitiesLookup => QueuedEntitiesLookupInternal;

	public EntityToLoadFilterChain()
	{
		QueuedHeapInternal = new PriorityQueue<EntityHandleCallbackPair>((Comparison<EntityHandleCallbackPair>)((EntityHandleCallbackPair a, EntityHandleCallbackPair b) => (Math.Abs(a.Priority - b.Priority) < 0.0001f) ? a.Order.CompareTo(b.Order) : a.Priority.CompareTo(b.Priority)));
	}

	public static EntityToLoadFilterChain Create()
	{
		EntityToLoadFilterChain entityToLoadFilterChain = new EntityToLoadFilterChain();
		entityToLoadFilterChain.Init();
		return entityToLoadFilterChain;
	}

	protected override bool OnInit()
	{
		EventSystem.Instance.Add<IEntityToLoadParam>(EEventName.EntityToLoadParamUpdated, OnEntityToLoadParamUpdated);
		return true;
	}

	protected override bool OnCleanup()
	{
		QueuedHeapInternal.Clear();
		QueuedEntitiesPriorityDirty.Clear();
		QueuedEntitiesLookupInternal.Clear();
		EventSystem.Instance.Remove<IEntityToLoadParam>(EEventName.EntityToLoadParamUpdated, OnEntityToLoadParamUpdated);
		return true;
	}

	private void OnEntityToLoadParamUpdated(object param)
	{
		if (param is IEntityToLoadParam)
		{
			RefreshEntityToLoadParam();
		}
	}

	private void UpdateEntityToLoadParam(EntityToLoadFilter? filter)
	{
		if (filter == null)
		{
			return;
		}
		if (filter.MaxLoadingCount < EntityToLoadParam.MaxLoadingCount)
		{
			EntityToLoadParam.MaxLoadingCount = filter.MaxLoadingCount;
			EntityToLoadParam.MaxLoadingDebugName = filter.MaxLoadingDebugName;
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("MaxLoadingCount", filter.MaxLoadingCount);
				buffer[1] = ("DebugName", filter.MaxLoadingDebugName);
				instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:更新最大加载数量", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		if (filter.LoadingInterval > EntityToLoadParam.LoadingInterval)
		{
			EntityToLoadParam.LoadingInterval = filter.LoadingInterval;
			EntityToLoadParam.LoadingIntervalDebugName = filter.LoadingIntervalDebugName;
			if (CreatureModel.Instance.EnableEntityLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("FrameInterval", filter.LoadingInterval);
				buffer2[1] = ("DebugName", filter.LoadingIntervalDebugName);
				instance2.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:更新帧间隔", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
	}

	private void RefreshEntityToLoadParam()
	{
		EntityToLoadParam.Reset();
		Filter<EntityHandle>[] allFilters = GetAllFilters();
		foreach (Filter<EntityHandle> filter in allFilters)
		{
			UpdateEntityToLoadParam(filter as EntityToLoadFilter);
		}
	}

	private void UpdateOrder(EntityHandleCallbackPair pair)
	{
		if (QueuedHeapInternal.Size == 0)
		{
			QueueOrder = 0;
		}
		pair.Order = QueueOrder++;
	}

	private void UpdateEntityPriority(EntityHandleCallbackPair pair)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? handle = pair.Handle;
		object obj;
		if (handle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = handle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CreatureDataComponent>() : null);
		}
		CreatureDataComponent creatureDataComponent = (CreatureDataComponent)obj;
		if (creatureDataComponent != null)
		{
			FVectorDouble location = creatureDataComponent.GetLocation();
			MathUtils.Instance.CommonTempVector.DeepCopy(ref location);
			double num = Vector.DistSquared(MathUtils.Instance.CommonTempVector, CachedCharacterLocation);
			CachedCharacterLocation.Subtraction(MathUtils.Instance.CommonTempVector, TempEntityForward);
			float num2 = (pair.AngleRatio = (float)((TempEntityForward.Normalize(9.99999993922529E-09) ? Vector.DotProduct(TempEntityForward, CharacterVelocityForward) : (-1.0)) * 0.5 + 0.5));
			pair.Priority = (float)(num * (double)num2);
		}
	}

	protected override void OnPassedTargetModified(EntityHandle target, bool isAdd)
	{
		if (QueuedEntitiesLookupInternal.ContainsKey(target))
		{
			EntityHandleCallbackPair entityHandleCallbackPair = QueuedEntitiesLookupInternal[target];
			if (isAdd)
			{
				QueuedHeapInternal.Push(entityHandleCallbackPair);
			}
			else
			{
				QueuedHeapInternal.Remove(entityHandleCallbackPair);
			}
		}
	}

	public override void AddFilter(Filter<EntityHandle> filter)
	{
		base.AddFilter(filter);
		OnEntityToLoadParamUpdated(filter);
	}

	public override bool RemoveFilter(Filter<EntityHandle> filter)
	{
		if (!base.RemoveFilter(filter))
		{
			return false;
		}
		RefreshEntityToLoadParam();
		return true;
	}

	public void AddPair(EntityHandleCallbackPair pair)
	{
		UpdateOrder(pair);
		QueuedEntitiesLookupInternal[pair.Handle] = pair;
		QueuedEntitiesPriorityDirty.Add(pair.Handle);
		AddTarget(pair.Handle);
		if (CreatureModel.Instance.EnableEntityLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer = default;
			buffer[0] = ("EntityId", pair.Handle.Id);
			buffer[1] = ("CreatureDataId", pair.CreatureDataId);
			buffer[2] = ("PbDataId", pair.PbDataId);
			buffer[3] = ("Priority", pair.Priority);
			buffer[4] = ("Order", pair.Order);
			buffer[5] = ("Version", pair.Version);
			buffer[6] = ("Remain", QueuedHeapInternal.Size);
			instance.Info((ELogModule)25, (ELogAuthor)61, "预加载实体:进入加载队列", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void RemovePair(EntityHandleCallbackPair pair)
	{
		if (QueuedEntitiesLookupInternal.Remove(pair.Handle))
		{
			QueuedHeapInternal.Remove(pair);
			RemoveTarget(pair.Handle);
		}
	}

	public EntityHandleCallbackPair? PopTopPair()
	{
		if (QueuedHeapInternal.Size > 0)
		{
			EntityHandleCallbackPair entityHandleCallbackPair = QueuedHeapInternal.Pop();
			if (QueuedEntitiesLookupInternal.Remove(entityHandleCallbackPair.Handle))
			{
				RemoveTarget(entityHandleCallbackPair.Handle);
			}
			return entityHandleCallbackPair;
		}
		return null;
	}

	public void UpdatePriority(Vector playerVelocity)
	{
		EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		object obj;
		if (getCurrentEntity == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		if (characterActorComponent == null)
		{
			return;
		}
		if (!Vector.PointsAreSame(CachedCharacterLocation, characterActorComponent.ActorLocationProxy) || !Vector.PointsAreSame(CachedCharacterForward, characterActorComponent.ActorForwardProxy))
		{
			CachedCharacterLocation.DeepCopy(characterActorComponent.ActorLocationProxy);
			CachedCharacterForward.DeepCopy(characterActorComponent.ActorForwardProxy);
			CachedCharacterForward.AdditionEqual(playerVelocity).GetSafeNormal(CharacterVelocityForward, 9.99999993922529E-09);
			QueuedEntitiesPriorityDirty.Clear();
			foreach (EntityHandleCallbackPair value2 in QueuedEntitiesLookupInternal.Values)
			{
				UpdateEntityPriority(value2);
			}
			QueuedHeapInternal.Heapify();
		}
		else
		{
			if (QueuedEntitiesPriorityDirty.Count <= 0)
			{
				return;
			}
			foreach (EntityHandle item in QueuedEntitiesPriorityDirty)
			{
				if (QueuedEntitiesLookupInternal.TryGetValue(item, out EntityHandleCallbackPair value))
				{
					UpdateEntityPriority(value);
				}
			}
			QueuedEntitiesPriorityDirty.Clear();
			QueuedHeapInternal.Heapify();
		}
	}
}
