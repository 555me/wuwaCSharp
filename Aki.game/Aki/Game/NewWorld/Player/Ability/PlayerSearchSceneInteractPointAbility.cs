using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using Aki.Game.NewWorld.Player.Component;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelEntityAbility;
using UnrealEngine;

namespace Aki.Game.NewWorld.Player.Ability;

public class PlayerSearchSceneInteractPointAbility : LevelEntityAbilityBase
{
	private readonly Vector CameraForward = Vector.Create();

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector CurrentRoleLocation = Vector.Create();

	private readonly Dictionary<ESceneInteractSearchStrategyType, List<ISceneInteractPoint>> PointBuckets = new Dictionary<ESceneInteractSearchStrategyType, List<ISceneInteractPoint>>();

	private readonly ISceneInteractSearchParams SearchParams;

	private CharacterActorComponent? CurrentRoleActorComponent;

	private EntityHandle? CurrentRoleEntityHandle;

	private int CurrentRoleEntityId;

	private PlayerSceneInteractComponent? CurrentRoleInteractComp;

	private UCapsuleComponent? PlayerCapsule;

	public override bool NeedTickInternal => true;

	public PlayerSearchSceneInteractPointAbility(ELevelEntityAbilityType type, EAbilityTickPhase tickPhase, int tickOrder, bool needTickActivate)
		: base(type, tickPhase, tickOrder, needTickActivate)
	{
		SearchParams = new _003CPlayerSearchSceneInteractPointAbility_003EF1A288CD6718D19573611C8AFEB07CD8B0525D222D3381BA0ED014CAAA637126E__SceneInteractSearchParams
		{
			CameraLocation = CameraLocation,
			CameraForward = CameraForward,
			CurrentRoleLocation = CurrentRoleLocation,
			CurrentRoleEntityHandle = null,
			IsInteractingPoint = IsInteractingPoint
		};
	}

	private bool IsInteractingPoint(ISceneInteractPoint point)
	{
		return CurrentRoleInteractComp?.IsInteractingPoint(point) ?? false;
	}

	public override bool ShouldActivate(Entity entity)
	{
		return SceneInteractPointManager.Instance.PointSize > 0;
	}

	public override bool ShouldDeactivate(Entity entity)
	{
		return SceneInteractPointManager.Instance.PointSize == 0;
	}

	public override void OnActivated(Entity entity)
	{
		entity.GetComponent<PlayerSceneInteractComponent>()?.SetDetectedInteractPoint(null, detectedLegal: false);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		PlayerSceneInteractComponent component = entity.GetComponent<PlayerSceneInteractComponent>();
		if (!TryRefreshCurrentRoleContext())
		{
			component?.SetDetectedInteractPoint(null, detectedLegal: false);
			return;
		}
		SceneInteractSelectionResult sceneInteractSelectionResult = FindBestInteractPoint(entity);
		component?.SetDetectedInteractPoint(sceneInteractSelectionResult.Point, sceneInteractSelectionResult.IsLegal);
	}

	public override void OnDeactivated(Entity entity)
	{
		entity.GetComponent<PlayerSceneInteractComponent>()?.SetDetectedInteractPoint(null, detectedLegal: false);
		ClearCurrentRoleContext();
		PointBuckets.Clear();
	}

	private SceneInteractSelectionResult FindBestInteractPoint(Entity entity)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent currentRoleActorComponent = CurrentRoleActorComponent;
		AActor? obj = CameraModel.Instance?.MainModel.CurrentCameraActor;
		ACameraActor val = (ACameraActor)(object)((obj is ACameraActor) ? obj : null);
		if (currentRoleActorComponent?.Owner == null || val == null || !((UnrealObject)val).IsValid() || PlayerCapsule == null)
		{
			return default;
		}
		Vector cameraLocation = CameraLocation;
		FVectorDouble val2 = ((AActor)val).D_K2_GetActorLocation();
		cameraLocation.FromUeVector(ref val2);
		Vector cameraForward = CameraForward;
		FVector actorForwardVector = ((AActor)val).GetActorForwardVector();
		cameraForward.FromUeVector(ref actorForwardVector);
		CurrentRoleLocation.DeepCopy(currentRoleActorComponent.ActorLocationProxy);
		CurrentRoleInteractComp = entity.GetComponent<PlayerSceneInteractComponent>();
		RefreshPointBuckets();
		SearchParams.CurrentRoleEntityHandle = CurrentRoleEntityHandle;
		SceneInteractSelectionResult result = default;
		double num = double.NegativeInfinity;
		foreach (var (strategyType, list2) in PointBuckets)
		{
			if (list2.Count == 0)
			{
				continue;
			}
			SceneInteractSearchStrategy strategyByType = SceneInteractSearchStrategyRegistry.Instance.GetStrategyByType(strategyType);
			int priority = strategyByType.Priority;
			if (!((double)priority < num))
			{
				SceneInteractSelectionResult sceneInteractSelectionResult = ((strategyByType is ISceneInteractSelectionStrategy sceneInteractSelectionStrategy) ? sceneInteractSelectionStrategy.SelectWithState(list2, SearchParams) : new SceneInteractSelectionResult(strategyByType.SelectBest(list2, SearchParams), IsLegal: true));
				if (sceneInteractSelectionResult.Point != null && (double)priority > num)
				{
					num = priority;
					result = sceneInteractSelectionResult;
				}
			}
		}
		return result;
	}

	private void RefreshPointBuckets()
	{
		foreach (List<ISceneInteractPoint> value in PointBuckets.Values)
		{
			value.Clear();
		}
		foreach (ISceneInteractPointSource source in SceneInteractPointManager.Instance.GetSources())
		{
			foreach (ISceneInteractPoint interactPoint in source.GetInteractPoints())
			{
				ESceneInteractSearchStrategyType? pointStrategyType = interactPoint.GetPointStrategyType();
				if (pointStrategyType.HasValue)
				{
					List<ISceneInteractPoint> list = PointBuckets.GetValueOrDefault(pointStrategyType.Value);
					if (list == null)
					{
						list = new List<ISceneInteractPoint>();
						PointBuckets[pointStrategyType.Value] = list;
					}
					list.Add(interactPoint);
				}
			}
		}
	}

	private bool TryRefreshCurrentRoleContext()
	{
		EntityHandle entityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		WorldEntity worldEntity = entityHandle?.Entity;
		if (entityHandle == null || worldEntity == null)
		{
			ClearCurrentRoleContext();
			return false;
		}
		if (CurrentRoleEntityId == ((ObjectBase)worldEntity).Id)
		{
			if (CurrentRoleActorComponent != null)
			{
				return PlayerCapsule != null;
			}
			return false;
		}
		CharacterActorComponent component = ((Entity)worldEntity).GetComponent<CharacterActorComponent>();
		if (component?.Owner == null || ((ACharacter)component.Actor).CapsuleComponent == null)
		{
			ClearCurrentRoleContext();
			return false;
		}
		CurrentRoleActorComponent = component;
		PlayerCapsule = ((ACharacter)component.Actor).CapsuleComponent;
		CurrentRoleEntityHandle = entityHandle;
		CurrentRoleEntityId = ((ObjectBase)worldEntity).Id;
		return true;
	}

	private void ClearCurrentRoleContext()
	{
		CurrentRoleEntityId = 0;
		CurrentRoleActorComponent = null;
		PlayerCapsule = null;
		CurrentRoleEntityHandle = null;
		CurrentRoleInteractComp = null;
	}
}
