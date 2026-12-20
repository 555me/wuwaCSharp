using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteractHook;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.SceneItem.Common.Component;
using AkiClient.Game.Aki.Character.Input.Structures;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelEntityAbility;

namespace Aki.Game.NewWorld.Player.Component;

public class PlayerSceneInteractComponent : EntityComponent
{
	private LevelEntityAbilityContainer? AbilityContainer;

	private ISceneInteractPoint? FocusedInteractPoint;

	private bool FocusedInteractPointDetectedLegal;

	private bool FocusedInteractPointLegal;

	private ISceneInteractPoint? BestInteractPoint;

	private ISceneInteractPoint? ManualSuppressedPoint;

	private readonly HashSet<int> InteractingPointIds = new HashSet<int>();

	private readonly Dictionary<int, HashSet<SceneInteractLease>> InteractingPointLeases = new Dictionary<int, HashSet<SceneInteractLease>>();

	private SceneInteractInputRouter? InputRouter;

	private bool HookServicesRegistered;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public void SetDetectedInteractPoint(ISceneInteractPoint? point, bool detectedLegal)
	{
		if (point != FocusedInteractPoint)
		{
			ManualSuppressedPoint = null;
		}
		FocusedInteractPoint = point;
		FocusedInteractPointDetectedLegal = (point != null) & detectedLegal;
		if (point == null)
		{
			ManualSuppressedPoint = null;
		}
		RefreshDerivedSelectionState();
	}

	public ISceneInteractPoint? GetFocusedInteractPoint()
	{
		return FocusedInteractPoint;
	}

	public bool IsFocusedInteractPointLegal()
	{
		return FocusedInteractPointLegal;
	}

	public ISceneInteractPoint? GetBestInteractPoint()
	{
		return BestInteractPoint;
	}

	public int? AddInteractingPoint(ISceneInteractPoint point)
	{
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (!pointId.HasValue || InteractingPointLeases.ContainsKey(pointId.Value))
		{
			return null;
		}
		InteractingPointIds.Add(pointId.Value);
		RefreshDerivedSelectionState();
		return pointId;
	}

	public void RemoveInteractingPoint(int pointId)
	{
		InteractingPointIds.Remove(pointId);
		RefreshDerivedSelectionState();
	}

	public int? AddInteractingPoint(ISceneInteractPoint point, SceneInteractLease lease)
	{
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (!pointId.HasValue)
		{
			return null;
		}
		if (InteractingPointIds.Contains(pointId.Value))
		{
			return null;
		}
		if (!InteractingPointLeases.TryGetValue(pointId.Value, out HashSet<SceneInteractLease> value))
		{
			value = new HashSet<SceneInteractLease>();
			InteractingPointLeases[pointId.Value] = value;
		}
		value.Add(lease);
		RefreshDerivedSelectionState();
		return pointId;
	}

	public void RemoveInteractingPoint(int pointId, SceneInteractLease lease)
	{
		if (InteractingPointLeases.TryGetValue(pointId, out HashSet<SceneInteractLease> value))
		{
			value.Remove(lease);
			if (value.Count == 0)
			{
				InteractingPointLeases.Remove(pointId);
			}
			RefreshDerivedSelectionState();
		}
	}

	public bool IsInteractingPoint(ISceneInteractPoint point)
	{
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (pointId.HasValue)
		{
			if (!InteractingPointIds.Contains(pointId.Value))
			{
				return InteractingPointLeases.ContainsKey(pointId.Value);
			}
			return true;
		}
		return false;
	}

	protected override bool OnStart()
	{
		if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId() != PlayerInfoModel.Instance.GetId())
		{
			return true;
		}
		AbilityContainer = new LevelEntityAbilityContainer(((EntityComponent)this).Entity);
		AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSearchSceneInteractPoint);
		AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSceneInteractPointView);
		AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSceneInteractTag);
		AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSceneInteractPointState);
		AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerMechaRangedCollect);
		InputRouter = new SceneInteractInputRouter();
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<int>(EEventName.ChangeVisionSkillByTab, OnChangeVisionSkillByTab);
		SceneInteractPointManager.Instance.AddPointRemovedListener(OnInteractPointRemoved);
		HookServicesRegistered = true;
		return true;
	}

	protected override void OnTick(float delta)
	{
		AbilityContainer?.Tick(delta);
	}

	protected override bool OnEnd()
	{
		if (HookServicesRegistered)
		{
			SceneInteractPointManager.Instance.RemovePointRemovedListener(OnInteractPointRemoved);
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Remove<int>(EEventName.ChangeVisionSkillByTab, OnChangeVisionSkillByTab);
			HookServicesRegistered = false;
		}
		ClearSelectionState();
		InteractingPointIds.Clear();
		InteractingPointLeases.Clear();
		InputRouter = null;
		AbilityContainer?.Destroy();
		AbilityContainer = null;
		return true;
	}

	private void OnInteractPointRemoved(int pointId)
	{
		InteractingPointIds.Remove(pointId);
		InteractingPointLeases.Remove(pointId);
		if (IsPointId(FocusedInteractPoint, pointId) || IsPointId(BestInteractPoint, pointId) || IsPointId(ManualSuppressedPoint, pointId))
		{
			ClearSelectionState();
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("OldRoleEntityId", oldEntity?.Id);
		buffer[1] = ("NewRoleEntityId", newEntity.Id);
		ref(string, object) reference = ref buffer[2];
		WorldEntity? entity = newEntity.Entity;
		reference = ("IsMecha", (entity == null) ? ((bool?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.IsMecha());
		instance.Info((ELogModule)31, (ELogAuthor)80, "[机甲远程采集] 当前角色切换", (ReadOnlySpan<(string, object)>)buffer);
		ClearSelectionState();
	}

	public SInputCommand? CreateSceneInteractCommand(EInputAction action)
	{
		if (InputRouter == null)
		{
			return null;
		}
		if (!TryGetLegalBestInteractPoint(out ISceneInteractPoint point))
		{
			return null;
		}
		return InputRouter.HandlePress(point, CreateInputContext());
	}

	public SInputCommand? TryBeginInteract(int hookEntityId)
	{
		if (InputRouter == null)
		{
			return null;
		}
		SceneInteractInputContext context = CreateInputContext();
		ISceneInteractPoint sceneInteractPoint = FindHookPointByEntityId(hookEntityId, context.CurrentRoleHandle);
		if (sceneInteractPoint == null)
		{
			return null;
		}
		return InputRouter.HandlePress(sceneInteractPoint, context);
	}

	private static ISceneInteractPoint? FindHookPointByEntityId(int hookEntityId, EntityHandle? currentRole)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(hookEntityId);
		if (entityByPbDataId == null || currentRole == null)
		{
			return null;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		SceneInteractHookComponent sceneInteractHookComponent = ((entity != null) ? ((Entity)entity).GetComponent<SceneInteractHookComponent>() : null);
		if (sceneInteractHookComponent != null && sceneInteractHookComponent.IsRegistered)
		{
			return sceneInteractHookComponent.GetPointForRole(currentRole);
		}
		foreach (ISceneInteractPoint value in SceneInteractPointManager.Instance.GetPoints().Values)
		{
			if (value is IEntitySceneInteractPoint entitySceneInteractPoint && entitySceneInteractPoint.GetEntityHandle().Id == entityByPbDataId.Id && (!(value is ISceneInteractHookSelectable sceneInteractHookSelectable) || sceneInteractHookSelectable.CheckRoleMatch(currentRole)))
			{
				return value;
			}
		}
		return null;
	}

	private SceneInteractInputContext CreateInputContext()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		EntityHandle? handleByEntity = CharacterModel.Instance.GetHandleByEntity(((EntityComponent)this).Entity);
		object currentRoleLocation;
		if (getCurrentEntity == null)
		{
			currentRoleLocation = null;
		}
		else
		{
			WorldEntity? entity = getCurrentEntity.Entity;
			currentRoleLocation = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.ActorLocationProxy);
		}
		return new SceneInteractInputContext(handleByEntity, getCurrentEntity, (Vector?)currentRoleLocation);
	}

	public bool TryGetLegalBestInteractPoint(out ISceneInteractPoint point)
	{
		point = null;
		if (BestInteractPoint == null || !FocusedInteractPointLegal || BestInteractPoint != FocusedInteractPoint || !IsPointRegistered(BestInteractPoint))
		{
			return false;
		}
		if (BestInteractPoint is IEntitySceneInteractPoint entitySceneInteractPoint)
		{
			EntityHandle entityHandle = entitySceneInteractPoint.GetEntityHandle();
			if (entityHandle.Valid)
			{
				WorldEntity? entity = entityHandle.Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					goto IL_0067;
				}
			}
			return false;
		}
		goto IL_0067;
		IL_0067:
		point = BestInteractPoint;
		return true;
	}

	private void OnChangeVisionSkillByTab(int exploreSkillId)
	{
		ISceneInteractPoint focusedInteractPoint = FocusedInteractPoint;
		if (focusedInteractPoint is ISceneInteractHookSelectable)
		{
			ManualSuppressedPoint = focusedInteractPoint;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("ExploreSkillId", exploreSkillId);
			buffer[1] = ("InteractType", focusedInteractPoint.GetInteractType());
			instance.Info((ELogModule)31, (ELogAuthor)80, "[场景交互钩锁] 手动切换轮盘后抑制当前目标", (ReadOnlySpan<(string, object)>)buffer);
			RefreshDerivedSelectionState();
		}
	}

	private void RefreshDerivedSelectionState()
	{
		ISceneInteractPoint focusedInteractPoint = FocusedInteractPoint;
		if (focusedInteractPoint == null)
		{
			FocusedInteractPointLegal = false;
			BestInteractPoint = null;
		}
		else
		{
			FocusedInteractPointLegal = FocusedInteractPointDetectedLegal && ManualSuppressedPoint != focusedInteractPoint;
			BestInteractPoint = ((FocusedInteractPointLegal && !IsInteractingPoint(focusedInteractPoint)) ? focusedInteractPoint : null);
		}
	}

	private void ClearSelectionState()
	{
		FocusedInteractPoint = null;
		FocusedInteractPointDetectedLegal = false;
		FocusedInteractPointLegal = false;
		BestInteractPoint = null;
		ManualSuppressedPoint = null;
	}

	private static bool IsPointRegistered(ISceneInteractPoint point)
	{
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (pointId.HasValue)
		{
			return SceneInteractPointManager.Instance.GetPoint(pointId.Value) == point;
		}
		return false;
	}

	private static bool IsPointId(ISceneInteractPoint? point, int pointId)
	{
		if (point != null)
		{
			return SceneInteractPointManager.Instance.GetPointId(point) == pointId;
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerSceneInteractComponent playerSceneInteractComponent = (PlayerSceneInteractComponent)(object)componentTemplate;
		if (playerSceneInteractComponent.AbilityContainer == null)
		{
			AbilityContainer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityContainer), "AbilityContainer"))
		{
			return false;
		}
		if (playerSceneInteractComponent.FocusedInteractPoint == null)
		{
			FocusedInteractPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FocusedInteractPoint), "FocusedInteractPoint"))
		{
			return false;
		}
		FocusedInteractPointDetectedLegal = playerSceneInteractComponent.FocusedInteractPointDetectedLegal;
		FocusedInteractPointLegal = playerSceneInteractComponent.FocusedInteractPointLegal;
		if (playerSceneInteractComponent.BestInteractPoint == null)
		{
			BestInteractPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BestInteractPoint), "BestInteractPoint"))
		{
			return false;
		}
		if (playerSceneInteractComponent.ManualSuppressedPoint == null)
		{
			ManualSuppressedPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ManualSuppressedPoint), "ManualSuppressedPoint"))
		{
			return false;
		}
		if (playerSceneInteractComponent.InteractingPointIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(InteractingPointIds), "InteractingPointIds"))
		{
			return false;
		}
		if (playerSceneInteractComponent.InteractingPointLeases != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractingPointLeases), "InteractingPointLeases"))
		{
			return false;
		}
		if (playerSceneInteractComponent.InputRouter == null)
		{
			InputRouter = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InputRouter), "InputRouter"))
		{
			return false;
		}
		HookServicesRegistered = playerSceneInteractComponent.HookServicesRegistered;
		return true;
	}
}
