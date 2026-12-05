using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem.Interface;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class ElementalFieldReactionManager
{
	private readonly Dictionary<int, List<IElementalFieldReaction>> FieldReactions = new Dictionary<int, List<IElementalFieldReaction>>();

	private readonly Dictionary<int, Dictionary<EntityHandle, HashSet<UObject>>> FieldEnteredMap = new Dictionary<int, Dictionary<EntityHandle, HashSet<UObject>>>();

	private readonly HashSet<EntityHandle> ListenedEntities = new HashSet<EntityHandle>();

	private readonly HashSet<int> ImmuneDetectableSet = new HashSet<int>();

	private readonly Dictionary<int, Dictionary<int, int>> FieldAffectRefCount = new Dictionary<int, Dictionary<int, int>>();

	private readonly Dictionary<int, int> DetectableAffect = new Dictionary<int, int>();

	private readonly HashSet<int> PendingAffectPbDataIds = new HashSet<int>();

	public void Clear()
	{
		foreach (EntityHandle listenedEntity in ListenedEntities)
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(listenedEntity, EEventName.RemoveEntity, OnEntityRemoved);
		}
		ListenedEntities.Clear();
		FieldReactions.Clear();
		FieldEnteredMap.Clear();
		ImmuneDetectableSet.Clear();
		FieldAffectRefCount.Clear();
		DetectableAffect.Clear();
		if (PendingAffectPbDataIds.Count > 0)
		{
			EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnEntityAdded);
			PendingAffectPbDataIds.Clear();
		}
	}

	public void SetFieldReactions(int ownerEntityId, List<EElementalFieldReactionType> reactionTypes)
	{
		List<IElementalFieldReaction> list = new List<IElementalFieldReaction>();
		foreach (EElementalFieldReactionType reactionType in reactionTypes)
		{
			IElementalFieldReaction elementalFieldReaction = CreateReaction(reactionType);
			if (elementalFieldReaction != null)
			{
				list.Add(elementalFieldReaction);
			}
		}
		FieldReactions[ownerEntityId] = list;
	}

	public void ClearFieldReactions(int ownerEntityId)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(ownerEntityId);
		Dictionary<EntityHandle, HashSet<UObject>> valueOrDefault = FieldEnteredMap.GetValueOrDefault(ownerEntityId);
		if (entityById != null && entityById.Valid && valueOrDefault != null)
		{
			List<IElementalFieldReaction> valueOrDefault2 = FieldReactions.GetValueOrDefault(ownerEntityId);
			List<EntityHandle> list = new List<EntityHandle>();
			foreach (var (entityHandle2, hashSet2) in valueOrDefault)
			{
				if (entityHandle2.Valid && hashSet2.Count > 0)
				{
					DispatchLeave(entityById, entityHandle2, valueOrDefault2, new List<UObject>(hashSet2), isEntityFullyLeft: true);
					ApplyAffectLeave(ownerEntityId, entityHandle2.Id);
					list.Add(entityHandle2);
				}
			}
			if (list.Count > 0)
			{
				ElementalCasketController.Instance.RequestAccessField(entityById, list, isEnter: false);
			}
		}
		ClearFieldAffectForOwner(ownerEntityId);
		FieldReactions.Remove(ownerEntityId);
		CleanupPendingAffectIfUnReferenced();
		FieldEnteredMap.Remove(ownerEntityId);
		if (valueOrDefault == null)
		{
			return;
		}
		foreach (EntityHandle key in valueOrDefault.Keys)
		{
			TryRemoveEntityRemoveListener(key);
		}
	}

	public void TryExecuteEnter(EntityHandle owner, IEnumerable<ElementalFieldTarget> targets)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if (!owner.Valid)
		{
			return;
		}
		int id = owner.Id;
		Nullable val = null;
		WorldEntity entity = owner.Entity;
		val = ((!((Entity)entity).GetComponent<CreatureDataComponent>().IsPlayer()) ? ((Entity)entity).GetComponent<SceneItemElementalFieldComponent>()?.GetElementalType() : ((Entity)entity).GetComponent<PlayerElementalCasketComponent>().FieldElementType);
		if (!val.HasValue)
		{
			return;
		}
		List<IElementalFieldReaction> valueOrDefault = FieldReactions.GetValueOrDefault(id);
		Dictionary<EntityHandle, HashSet<UObject>> dictionary = FieldEnteredMap.GetValueOrDefault(id);
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (ElementalFieldTarget target in targets)
		{
			EntityHandle detectable = target.Detectable;
			if (!detectable.Valid)
			{
				continue;
			}
			int id2 = detectable.Id;
			if (ImmuneDetectableSet.Contains(id2))
			{
				continue;
			}
			WorldEntity entity2 = detectable.Entity;
			CreatureDataComponent component = ((Entity)entity2).GetComponent<CreatureDataComponent>();
			if (component.IsMonster())
			{
				if (val != ElementalCasketModel.Instance.MonsterDetectableMap.GetValueOrDefault(id2)?.GetElementalType())
				{
					continue;
				}
			}
			else if ((component.IsSceneItem() || component.IsNpc()) && val != ((Entity)entity2).GetComponent<BaseElementalDetectableComponent>()?.GetElementalType())
			{
				continue;
			}
			if (dictionary == null)
			{
				dictionary = new Dictionary<EntityHandle, HashSet<UObject>>();
				FieldEnteredMap[id] = dictionary;
			}
			if (!dictionary.TryGetValue(detectable, out var value))
			{
				value = (dictionary[detectable] = new HashSet<UObject>());
			}
			bool flag = value.Count == 0;
			List<UObject> list2 = new List<UObject>();
			foreach (UObject shape in target.Shapes)
			{
				if (value.Add(shape))
				{
					list2.Add(shape);
				}
			}
			if (list2.Count == 0)
			{
				continue;
			}
			DispatchEnter(owner, detectable, valueOrDefault, list2, flag);
			if (flag)
			{
				ApplyAffectEnter(owner, detectable);
				list.Add(detectable);
				if (!ListenedEntities.Contains(detectable))
				{
					ListenedEntities.Add(detectable);
					EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(detectable, EEventName.RemoveEntity, OnEntityRemoved);
				}
			}
		}
		if (list.Count > 0)
		{
			ElementalCasketController.Instance.RequestAccessField(owner, list, isEnter: true);
		}
	}

	public void TryExecuteLeave(EntityHandle owner, List<ElementalFieldTarget> targets)
	{
		if (!owner.Valid)
		{
			return;
		}
		int id = owner.Id;
		List<IElementalFieldReaction> valueOrDefault = FieldReactions.GetValueOrDefault(id);
		Dictionary<EntityHandle, HashSet<UObject>> valueOrDefault2 = FieldEnteredMap.GetValueOrDefault(id);
		if (valueOrDefault2 == null)
		{
			return;
		}
		List<EntityHandle> list = new List<EntityHandle>();
		foreach (ElementalFieldTarget target in targets)
		{
			EntityHandle detectable = target.Detectable;
			if (!detectable.Valid || !valueOrDefault2.TryGetValue(detectable, out var value))
			{
				continue;
			}
			List<UObject> list2 = new List<UObject>();
			foreach (UObject shape in target.Shapes)
			{
				if (value.Remove(shape))
				{
					list2.Add(shape);
				}
			}
			if (list2.Count != 0)
			{
				bool flag = value.Count == 0;
				DispatchLeave(owner, detectable, valueOrDefault, list2, flag);
				if (flag)
				{
					valueOrDefault2.Remove(detectable);
					ApplyAffectLeave(owner.Id, detectable.Id);
					TryRemoveEntityRemoveListener(detectable);
					list.Add(detectable);
				}
			}
		}
		if (valueOrDefault2.Count == 0)
		{
			FieldEnteredMap.Remove(id);
		}
		if (list.Count > 0)
		{
			ElementalCasketController.Instance.RequestAccessField(owner, list, isEnter: false);
		}
	}

	private void DispatchEnter(EntityHandle owner, EntityHandle detectable, List<IElementalFieldReaction>? reactions, List<UObject> newShapes, bool isEntityFirstEnter)
	{
		SceneItemElementalDetectableComponent component = ((Entity)detectable.Entity).GetComponent<SceneItemElementalDetectableComponent>();
		IDynamicDetectableActorSource dynamicDetectableActorSource = component?.GetDynamicActorSource();
		if (dynamicDetectableActorSource != null)
		{
			List<AActor> list = component.ResolveActorsByShapes(newShapes);
			if (list.Count > 0)
			{
				dynamicDetectableActorSource.OnActorsEnterField(list);
			}
		}
		if (!isEntityFirstEnter || reactions == null)
		{
			return;
		}
		foreach (IElementalFieldReaction reaction in reactions)
		{
			reaction.ExecuteEnter(owner, detectable);
		}
	}

	private void DispatchLeave(EntityHandle owner, EntityHandle detectable, List<IElementalFieldReaction>? reactions, List<UObject> removedShapes, bool isEntityFullyLeft)
	{
		if (!detectable.Valid)
		{
			return;
		}
		SceneItemElementalDetectableComponent component = ((Entity)detectable.Entity).GetComponent<SceneItemElementalDetectableComponent>();
		IDynamicDetectableActorSource dynamicDetectableActorSource = component?.GetDynamicActorSource();
		if (dynamicDetectableActorSource != null)
		{
			List<AActor> list = component.ResolveActorsByShapes(removedShapes);
			if (list.Count > 0)
			{
				dynamicDetectableActorSource.OnActorsLeaveField(list);
			}
		}
		if (!isEntityFullyLeft || reactions == null)
		{
			return;
		}
		foreach (IElementalFieldReaction reaction in reactions)
		{
			reaction.ExecuteLeave(owner, detectable);
		}
	}

	private void ExecuteInternal(EntityHandle owner, EntityHandle target, List<IElementalFieldReaction> reactions, bool isEnter)
	{
		if (isEnter)
		{
			foreach (IElementalFieldReaction reaction in reactions)
			{
				reaction.ExecuteEnter(owner, target);
			}
			return;
		}
		foreach (IElementalFieldReaction reaction2 in reactions)
		{
			reaction2.ExecuteLeave(owner, target);
		}
	}

	private void ExecuteAffectForOwner(int ownerId, int affectPbId, bool isEnter)
	{
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(ownerId);
		List<IElementalFieldReaction> valueOrDefault = FieldReactions.GetValueOrDefault(ownerId);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(affectPbId);
		if (entityById != null && entityById.Valid && valueOrDefault != null && entityByPbDataId != null && entityByPbDataId.Valid)
		{
			ExecuteInternal(entityById, entityByPbDataId, valueOrDefault, isEnter);
		}
	}

	private void ApplyAffectEnter(EntityHandle owner, EntityHandle detectable)
	{
		WorldEntity? entity = detectable.Entity;
		int? num = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<SceneItemElementalDetectableComponent>()?.GetAffectPbDataId());
		if ((num.HasValue && num.GetValueOrDefault() != 0) || 1 == 0)
		{
			DetectableAffect[detectable.Id] = num.Value;
			Dictionary<int, int> dictionary = FieldAffectRefCount.GetValueOrDefault(owner.Id);
			if (dictionary == null)
			{
				dictionary = new Dictionary<int, int>();
				FieldAffectRefCount[owner.Id] = dictionary;
			}
			int valueOrDefault = dictionary.GetValueOrDefault(num.Value, 0);
			dictionary[num.Value] = valueOrDefault + 1;
			if (valueOrDefault <= 0)
			{
				MarkPendingAffect(num.Value);
				ExecuteAffectForOwner(owner.Id, num.Value, isEnter: true);
			}
		}
	}

	private void ApplyAffectLeave(int ownerId, int detectableId)
	{
		if (!DetectableAffect.TryGetValue(detectableId, out var value))
		{
			return;
		}
		Dictionary<int, int> valueOrDefault = FieldAffectRefCount.GetValueOrDefault(ownerId);
		int num = ((valueOrDefault != null) ? valueOrDefault.GetValueOrDefault(value, 0) : 0);
		if (num <= 0)
		{
			return;
		}
		if (num > 1)
		{
			valueOrDefault[value] = num - 1;
			return;
		}
		valueOrDefault.Remove(value);
		if (valueOrDefault.Count == 0)
		{
			FieldAffectRefCount.Remove(ownerId);
		}
		ExecuteAffectForOwner(ownerId, value, isEnter: false);
		CleanupPendingAffectIfUnReferenced();
	}

	private void ClearFieldAffectForOwner(int ownerId)
	{
		Dictionary<int, int> valueOrDefault = FieldAffectRefCount.GetValueOrDefault(ownerId);
		if (valueOrDefault == null)
		{
			return;
		}
		foreach (var (affectPbId, num3) in valueOrDefault)
		{
			if (num3 > 0)
			{
				ExecuteAffectForOwner(ownerId, affectPbId, isEnter: false);
			}
		}
		FieldAffectRefCount.Remove(ownerId);
	}

	private bool IsAffectReferenced(int affectPbId)
	{
		foreach (Dictionary<int, int> value in FieldAffectRefCount.Values)
		{
			if (value.GetValueOrDefault(affectPbId, 0) > 0)
			{
				return true;
			}
		}
		return false;
	}

	private void MarkPendingAffect(int affectPbId)
	{
		if (!PendingAffectPbDataIds.Contains(affectPbId))
		{
			if (PendingAffectPbDataIds.Count == 0)
			{
				EventSystem.Instance.Add<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnEntityAdded);
			}
			PendingAffectPbDataIds.Add(affectPbId);
		}
	}

	private void CleanupPendingAffectIfUnReferenced()
	{
		if (PendingAffectPbDataIds.Count == 0)
		{
			return;
		}
		foreach (int item in new List<int>(PendingAffectPbDataIds))
		{
			if (!IsAffectReferenced(item))
			{
				PendingAffectPbDataIds.Remove(item);
			}
		}
		if (PendingAffectPbDataIds.Count == 0)
		{
			EventSystem.Instance.Remove<EAddEntityType, EntityHandle, AActor>(EEventName.AddEntity, OnEntityAdded);
		}
	}

	private void OnEntityAdded(EAddEntityType addType, EntityHandle handle, AActor? actor)
	{
		int pbDataId = handle.PbDataId;
		if (!PendingAffectPbDataIds.Contains(pbDataId))
		{
			return;
		}
		if (!IsAffectReferenced(pbDataId))
		{
			CleanupPendingAffectIfUnReferenced();
			return;
		}
		foreach (var (ownerId, dictionary2) in FieldAffectRefCount)
		{
			if (dictionary2.GetValueOrDefault(pbDataId, 0) > 0)
			{
				ExecuteAffectForOwner(ownerId, pbDataId, isEnter: true);
			}
		}
	}

	public void StartImmuneReaction(int detectableId)
	{
		if (!ImmuneDetectableSet.Contains(detectableId))
		{
			ImmuneDetectableSet.Add(detectableId);
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(detectableId);
			if (entityById != null && entityById.Valid)
			{
				LeaveAllFieldsForImmune(entityById);
			}
		}
	}

	public void StopImmuneReaction(int detectableId)
	{
		if (!ImmuneDetectableSet.Remove(detectableId))
		{
			return;
		}
		foreach (var (owner, item) in ElementalCasketController.Instance.GetOverlappingFieldList(detectableId))
		{
			TryExecuteEnter(owner, new List<ElementalFieldTarget> { item });
		}
	}

	private void LeaveAllFieldsForImmune(EntityHandle detectable)
	{
		foreach (var (entityId, dictionary2) in new List<KeyValuePair<int, Dictionary<EntityHandle, HashSet<UObject>>>>(FieldEnteredMap))
		{
			if (dictionary2.TryGetValue(detectable, out var value))
			{
				EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
				if (entityById != null && entityById.Valid)
				{
					TryExecuteLeave(entityById, new List<ElementalFieldTarget>
					{
						new ElementalFieldTarget
						{
							Detectable = detectable,
							Shapes = new List<UObject>(value)
						}
					});
				}
			}
		}
	}

	private void TryRemoveEntityRemoveListener(EntityHandle detectable)
	{
		if (!ListenedEntities.Contains(detectable))
		{
			return;
		}
		foreach (Dictionary<EntityHandle, HashSet<UObject>> value in FieldEnteredMap.Values)
		{
			if (value.ContainsKey(detectable))
			{
				return;
			}
		}
		ListenedEntities.Remove(detectable);
		DetectableAffect.Remove(detectable.Id);
		EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(detectable, EEventName.RemoveEntity, OnEntityRemoved);
	}

	private void OnEntityRemoved(ERemoveEntityType removeType, EntityHandle handle)
	{
		foreach (var (ownerId, dictionary2) in FieldEnteredMap)
		{
			if (dictionary2.Remove(handle))
			{
				ApplyAffectLeave(ownerId, handle.Id);
			}
		}
		DetectableAffect.Remove(handle.Id);
		ListenedEntities.Remove(handle);
		ImmuneDetectableSet.Remove(handle.Id);
		EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(handle, EEventName.RemoveEntity, OnEntityRemoved);
	}

	private IElementalFieldReaction? CreateReaction(EElementalFieldReactionType type)
	{
		return type switch
		{
			EElementalFieldReactionType.TimeStop => (IElementalFieldReaction?)new ElementalFieldTimeStopReaction(), 
			EElementalFieldReactionType.ChangePawnCapsuleCollisionChannelResponse => new ElementalFieldBlockReactionForFire(), 
			EElementalFieldReactionType.ElementalTag => new ElementalFieldTagReaction(), 
			EElementalFieldReactionType.WoodProliferation => new ElementalFieldWoodProliferationReaction(), 
			_ => null, 
		};
	}
}
