using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.NewWorld.Player.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.NewWorld.Player.Ability;

public class PlayerSceneInteractPointStateAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate) : LevelEntityAbilityBase(type, tickPhase, tickOrder, needTickActivate)
{
	private sealed class AppliedTagInfo
	{
		public required EntityHandle EntityHandle;

		public required int TagId;
	}

	private sealed class StateSearchParams : ISceneInteractSearchParams
	{
		public Vector CameraLocation { get; set; } = Vector.Create();

		public Vector CameraForward { get; set; } = Vector.Create();

		public Vector CurrentRoleLocation { get; set; } = Vector.Create();

		public EntityHandle? CurrentRoleEntityHandle { get; set; }

		public Func<ISceneInteractPoint, bool> IsInteractingPoint { get; set; } = (ISceneInteractPoint _) => false;
	}

	private readonly ScenePointInteractStateContext StateContext = new ScenePointInteractStateContext();

	private readonly StateSearchParams SearchParams = new StateSearchParams();

	private readonly Dictionary<int, AppliedTagInfo> AppliedTags = new Dictionary<int, AppliedTagInfo>();

	private readonly HashSet<int> SeenPointIds = new HashSet<int>();

	private readonly List<int> RemovedPointIds = new List<int>();

	public override bool NeedTickInternal => true;

	public override bool ShouldActivate(Entity entity)
	{
		return SceneInteractPointManager.Instance.StatePointSize > 0;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return SceneInteractPointManager.Instance.StatePointSize == 0;
	}

	public override void OnActivated(Entity entity)
	{
		RefreshStates(entity);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		RefreshStates(entity);
	}

	public override void OnDeactivated(Entity entity)
	{
		ClearSelfManagedStates();
		ClearAllTags();
	}

	public override void OnDestroy(Entity entity)
	{
		ClearSelfManagedStates();
		ClearAllTags();
	}

	private void RefreshStates(Entity playerEntity)
	{
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		SeenPointIds.Clear();
		PlayerSceneInteractComponent playerInteractComponent = playerEntity.GetComponent<PlayerSceneInteractComponent>();
		ISceneInteractPoint sceneInteractPoint = playerInteractComponent?.GetFocusedInteractPoint();
		bool isFocusedInteractPointLegal = playerInteractComponent?.IsFocusedInteractPointLegal() ?? false;
		ISceneInteractPoint sceneInteractPoint2 = playerInteractComponent?.GetBestInteractPoint();
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		object obj;
		if (entityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		}
		CharacterActorComponent characterActorComponent = (CharacterActorComponent)obj;
		int num;
		if (entityHandle != null)
		{
			WorldEntity? entity2 = entityHandle.Entity;
			if (((entity2 != null) ? new bool?(((ObjectBase)entity2).Valid) : ((bool?)null)) == true)
			{
				num = ((characterActorComponent != null) ? 1 : 0);
				goto IL_00bd;
			}
		}
		num = 0;
		goto IL_00bd;
		IL_00bd:
		bool flag = (byte)num != 0;
		AActor? obj2 = CameraModel.Instance?.MainModel.CurrentCameraActor;
		ACameraActor val = (ACameraActor)(object)((obj2 is ACameraActor) ? obj2 : null);
		bool flag2 = val != null && ((UnrealObject)val).IsValid();
		SearchParams.CurrentRoleEntityHandle = (flag ? entityHandle : null);
		SearchParams.IsInteractingPoint = (ISceneInteractPoint point) => playerInteractComponent?.IsInteractingPoint(point) ?? false;
		if (flag)
		{
			SearchParams.CurrentRoleLocation.DeepCopy(characterActorComponent.ActorLocationProxy);
		}
		else
		{
			SearchParams.CurrentRoleLocation.Reset();
		}
		if (flag2)
		{
			Vector cameraLocation = SearchParams.CameraLocation;
			FVectorDouble val2 = ((AActor)val).D_K2_GetActorLocation();
			cameraLocation.FromUeVector(ref val2);
			Vector cameraForward = SearchParams.CameraForward;
			FVector actorForwardVector = ((AActor)val).GetActorForwardVector();
			cameraForward.FromUeVector(ref actorForwardVector);
		}
		else
		{
			SearchParams.CameraLocation.Reset();
			SearchParams.CameraForward.Reset();
		}
		foreach (var (num3, sceneInteractPoint4) in SceneInteractPointManager.Instance.GetStatePoints())
		{
			if (sceneInteractPoint4 is IScenePointInteractState scenePointInteractState && sceneInteractPoint4 is IEntitySceneInteractPoint entitySceneInteractPoint)
			{
				SeenPointIds.Add(num3);
				bool isInteracting = playerInteractComponent?.IsInteractingPoint(sceneInteractPoint4) ?? false;
				StateContext.CurrentRoleEntityHandle = SearchParams.CurrentRoleEntityHandle;
				StateContext.PlayerLocation = SearchParams.CurrentRoleLocation;
				StateContext.CameraLocation = SearchParams.CameraLocation;
				StateContext.CameraForward = SearchParams.CameraForward;
				StateContext.IsContextValid = flag;
				StateContext.IsCameraContextValid = flag2;
				StateContext.IsInteracting = isInteracting;
				StateContext.HasBestInteractPoint = sceneInteractPoint2 != null;
				StateContext.IsFocusedInteractPoint = sceneInteractPoint4 == sceneInteractPoint;
				StateContext.IsFocusedInteractPointLegal = isFocusedInteractPointLegal;
				StateContext.IsBestInteractPoint = sceneInteractPoint4 == sceneInteractPoint2;
				StateContext.CheckBlocked = CheckBlocked;
				scenePointInteractState.SetInteractState(StateContext);
				int desiredTagId = ((!(scenePointInteractState is ISelfManagedScenePointInteractState)) ? scenePointInteractState.GetInteractStateTag() : 0);
				SyncPointTag(num3, entitySceneInteractPoint.GetEntityHandle(), desiredTagId);
			}
		}
		ClearRemovedPointTags();
	}

	private static void ClearSelfManagedStates()
	{
		foreach (ISceneInteractPoint value in SceneInteractPointManager.Instance.GetStatePoints().Values)
		{
			if (value is ISelfManagedScenePointInteractState selfManagedScenePointInteractState)
			{
				selfManagedScenePointInteractState.ClearInteractState();
			}
		}
	}

	private bool CheckBlocked(ISceneInteractPoint point)
	{
		if (SearchParams.CurrentRoleEntityHandle?.Entity == null)
		{
			return true;
		}
		ESceneInteractSearchStrategyType? pointStrategyType = point.GetPointStrategyType();
		if (!pointStrategyType.HasValue)
		{
			return true;
		}
		return SceneInteractSearchStrategyRegistry.Instance.GetStrategyByType(pointStrategyType.Value).CheckInteractStateBlocked(point, SearchParams);
	}

	private void SyncPointTag(int pointId, EntityHandle entityHandle, int desiredTagId)
	{
		AppliedTagInfo valueOrDefault = AppliedTags.GetValueOrDefault(pointId);
		if (desiredTagId == 0)
		{
			ClearTag(valueOrDefault);
			AppliedTags.Remove(pointId);
			return;
		}
		WorldEntity? entity = entityHandle.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null)
		{
			ClearTag(valueOrDefault);
			AppliedTags.Remove(pointId);
		}
		else if (valueOrDefault?.EntityHandle != entityHandle || valueOrDefault.TagId != desiredTagId)
		{
			ClearTag(valueOrDefault);
			baseTagComponent.AddTag(desiredTagId);
			AppliedTags[pointId] = new AppliedTagInfo
			{
				EntityHandle = entityHandle,
				TagId = desiredTagId
			};
		}
	}

	private void ClearRemovedPointTags()
	{
		RemovedPointIds.Clear();
		foreach (int key in AppliedTags.Keys)
		{
			if (!SeenPointIds.Contains(key))
			{
				RemovedPointIds.Add(key);
			}
		}
		foreach (int removedPointId in RemovedPointIds)
		{
			ClearTag(AppliedTags.GetValueOrDefault(removedPointId));
			AppliedTags.Remove(removedPointId);
		}
	}

	private void ClearAllTags()
	{
		foreach (AppliedTagInfo value in AppliedTags.Values)
		{
			ClearTag(value);
		}
		AppliedTags.Clear();
		SeenPointIds.Clear();
		RemovedPointIds.Clear();
	}

	private static void ClearTag(AppliedTagInfo? info)
	{
		if (info != null)
		{
			WorldEntity? entity = info.EntityHandle.Entity;
			if (entity != null)
			{
				((Entity)entity).GetComponent<BaseTagComponent>()?.RemoveTag(info.TagId);
			}
		}
	}
}
