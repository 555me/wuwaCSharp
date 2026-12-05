using System.Collections.Generic;
using CSharpScript.Game.Camera;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.SceneInteract;
using CSharpScript.Game.NewWorld.Player.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Player.Ability;

public class PlayerSearchSceneInteractPointAbility : LevelEntityAbilityBase
{
	private UCapsuleComponent? PlayerCapsule;

	private int CurrentRoleEntityId;

	private CharacterActorComponent? CurrentRoleActorComponent;

	private EntityHandle? CurrentRoleEntityHandle;

	private readonly Vector CameraLocation = Vector.Create();

	private readonly Vector CameraForward = Vector.Create();

	private readonly Vector CurrentRoleLocation = Vector.Create();

	private readonly Dictionary<ESceneInteractSearchStrategyType, List<ISceneInteractPoint>> PointBuckets = new Dictionary<ESceneInteractSearchStrategyType, List<ISceneInteractPoint>>();

	private PlayerSceneInteractComponent? CurrentRoleInteractComp;

	private readonly ISceneInteractSearchParams SearchParams;

	public override bool NeedTickInternal => true;

	private bool IsInteractingPoint(ISceneInteractPoint point)
	{
		return CurrentRoleInteractComp?.IsInteractingPoint(point) ?? false;
	}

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
		entity.GetComponent<PlayerSceneInteractComponent>()?.SetBestInteractPoint(null);
	}

	public override void OnTick(Entity entity, float deltaMilliseconds)
	{
		PlayerSceneInteractComponent component = entity.GetComponent<PlayerSceneInteractComponent>();
		if (!TryRefreshCurrentRoleContext())
		{
			component?.SetBestInteractPoint(null);
		}
		else
		{
			component?.SetBestInteractPoint(FindBestInteractPoint(entity));
		}
	}

	public override void OnDeactivated(Entity entity)
	{
		entity.GetComponent<PlayerSceneInteractComponent>()?.SetBestInteractPoint(null);
		ClearCurrentRoleContext();
		PointBuckets.Clear();
	}

	private ISceneInteractPoint? FindBestInteractPoint(Entity entity)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent currentRoleActorComponent = CurrentRoleActorComponent;
		AActor? obj = CameraModel.Instance?.MainModel.CurrentCameraActor;
		ACameraActor val = (ACameraActor)(object)((obj is ACameraActor) ? obj : null);
		if (currentRoleActorComponent?.Owner == null || val == null || !((UnrealObject)val).IsValid() || PlayerCapsule == null)
		{
			return null;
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
		ISceneInteractPoint result = null;
		double num = double.NegativeInfinity;
		foreach (var (strategyType, list2) in PointBuckets)
		{
			if (list2.Count == 0)
			{
				continue;
			}
			SceneInteractSearchStrategy strategyByType = SceneInteractSearchStrategyRegistry.Instance.GetStrategyByType(strategyType);
			if (!((double)strategyByType.Priority < num))
			{
				ISceneInteractPoint sceneInteractPoint = strategyByType.SelectBest(list2, SearchParams);
				if (sceneInteractPoint != null && (double)strategyByType.Priority > num)
				{
					num = strategyByType.Priority;
					result = sceneInteractPoint;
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
