using System;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game.NewWorld.Pawn.Component;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart;

public class EntityPartSceneInteractPoint : EntitySceneInteractPointBase, IEntityPartInteractPoint, IEntitySceneInteractPoint, ISceneInteractPoint, IScenePointInteractState
{
	private readonly EntityHandle EntityHandle;

	private readonly PawnInteractNewComponent InteractComponent;

	private readonly int OptionIndex;

	private readonly int OptionInstanceId;

	private readonly string UiStyle;

	private readonly string BindName;

	private readonly float ShowAngle;

	private readonly float TriggerAngle;

	private readonly bool IsPrefabBind;

	private readonly Vector WorldLocation = Vector.Create();

	private readonly Vector CameraToPoint = Vector.Create();

	private readonly FName SocketName;

	private bool HasLoggedMissingAnchor;

	private EEntityPartPointViewState ViewState;

	public EntityPartSceneInteractPoint(EntityHandle entityHandle, PawnInteractNewComponent interactComponent, int optionIndex, int optionInstanceId, string uiStyle, string bindName, float showAngle, float triggerAngle, bool isPrefabBind)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle = entityHandle;
		InteractComponent = interactComponent;
		OptionIndex = optionIndex;
		OptionInstanceId = optionInstanceId;
		UiStyle = uiStyle;
		BindName = bindName;
		ShowAngle = showAngle;
		TriggerAngle = triggerAngle;
		IsPrefabBind = isPrefabBind;
		SocketName = new FName(bindName);
	}

	public override ESceneInteractSearchStrategyType? GetPointStrategyType()
	{
		return ESceneInteractSearchStrategyType.EntityPartInteractPoint;
	}

	public override ESceneInteractType GetInteractType()
	{
		return ESceneInteractType.EntityPart;
	}

	public override EntityHandle GetEntityHandle()
	{
		return EntityHandle;
	}

	public int GetOptionIndex()
	{
		return OptionIndex;
	}

	public int GetOptionInstanceId()
	{
		return OptionInstanceId;
	}

	public string GetUiStyle()
	{
		return UiStyle;
	}

	public float GetShowAngle()
	{
		return ShowAngle;
	}

	public float GetTriggerAngle()
	{
		return TriggerAngle;
	}

	public EEntityPartPointViewState GetViewState()
	{
		return ViewState;
	}

	public bool IsAvailable()
	{
		if (InteractComponent.IsEntityPartPointAvailable(OptionInstanceId))
		{
			return GetLocation() != null;
		}
		return false;
	}

	public void SetInteractState(ScenePointInteractStateContext context)
	{
		if (context.IsInteracting || !context.IsContextValid || !context.IsCameraContextValid || !IsAvailable())
		{
			ViewState = EEntityPartPointViewState.Hidden;
			return;
		}
		Vector location = GetLocation();
		if (location == null || !IsWithinShowAngle(location, context.CameraLocation, context.CameraForward) || !SceneInteractScreenCheckUtils.IsLocationInScreen(location))
		{
			ViewState = EEntityPartPointViewState.Hidden;
			return;
		}
		if (context.IsBestInteractPoint)
		{
			ViewState = EEntityPartPointViewState.Active;
			return;
		}
		Func<ISceneInteractPoint, bool>? checkBlocked = context.CheckBlocked;
		ViewState = ((checkBlocked == null || !checkBlocked(this)) ? EEntityPartPointViewState.Normal : EEntityPartPointViewState.Hidden);
	}

	public int GetInteractStateTag()
	{
		return 0;
	}

	public override AActor? GetOwnerActor()
	{
		if (!IsPrefabBind)
		{
			return base.GetOwnerActor();
		}
		return GetSceneItemActorComponent()?.GetReferenceActor(BindName) ?? base.GetOwnerActor();
	}

	public override Vector? GetLocation()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val2;
		if (IsPrefabBind)
		{
			AActor val = GetSceneItemActorComponent()?.GetReferenceActor(BindName);
			if (val == null || !((UnrealObject)val).IsValid())
			{
				LogMissingAnchorOnce("Prefab");
				return null;
			}
			Vector worldLocation = WorldLocation;
			val2 = val.D_K2_GetActorLocation();
			worldLocation.FromUeVector(ref val2);
			return WorldLocation;
		}
		WorldEntity? entity = EntityHandle.Entity;
		USkeletalMeshComponent val3 = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.SkeletalMesh);
		if (val3 == null || !((UnrealObject)val3).IsValid() || !((USceneComponent)val3).DoesSocketExist(SocketName))
		{
			LogMissingAnchorOnce("Model");
			return null;
		}
		Vector worldLocation2 = WorldLocation;
		val2 = ((USceneComponent)val3).D_GetSocketLocation(SocketName);
		worldLocation2.FromUeVector(ref val2);
		return WorldLocation;
	}

	private SceneItemActorComponent? GetSceneItemActorComponent()
	{
		WorldEntity? entity = EntityHandle.Entity;
		if (entity == null)
		{
			return null;
		}
		return ((Entity)entity).GetComponent<SceneItemActorComponent>();
	}

	private bool IsWithinShowAngle(Vector location, Vector cameraLocation, Vector cameraForward)
	{
		if (ShowAngle >= 180f)
		{
			return true;
		}
		CameraToPoint.DeepCopy(location);
		CameraToPoint.SubtractionEqual(cameraLocation);
		CameraToPoint.Normalize(9.99999993922529E-09);
		return Vector.DotProduct(CameraToPoint, cameraForward) >= Math.Cos(ShowAngle * ((float)Math.PI / 180f));
	}

	private void LogMissingAnchorOnce(string bindType)
	{
		if (!HasLoggedMissingAnchor)
		{
			HasLoggedMissingAnchor = true;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("EntityId", EntityHandle.Id);
			buffer[1] = ("OptionIndex", OptionIndex);
			buffer[2] = ("OptionInstanceId", OptionInstanceId);
			buffer[3] = ("BindType", bindType);
			buffer[4] = ("BindName", BindName);
			instance.Error((ELogModule)133, (ELogAuthor)37, "EntityPart交互点挂点不存在", (ReadOnlySpan<(string, object)>)buffer);
		}
	}
}
