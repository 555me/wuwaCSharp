using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Render;
using CSharpScript.Game.Utils;
using UnrealEngine;

public class ManipulateCursorHandle : HudUnitHandleBase
{
	private const int COMPLETE_ANIM_TIME = 500;

	private const int INTERRUPT_ANIM_TIME = 200;

	[StaticVariableRuleIgnore]
	private static readonly Stat ListenTagStat = Stat.Create("[ManipulateCursorHandle]ListenTag", "", "");

	private EManipulateCursorState State;

	private ManipulateCursorUnit? ManipulateCursorUnit;

	private Entity? SelectEntity;

	private BaseActorComponent? SelectActorComponent;

	private AActor? SelectActor;

	private FVector ActorOrigin = new FVector();

	private bool IsCastTarget;

	private EntityHandle? CurrentEntity;

	private BaseActorComponent? CurrentEntityActorComponent;

	private CharacterManipulateComponent? CurrentEntityManipulateComponent;

	private FightCameraLogicComponent? FightCameraLogicComponent;

	private BaseTagComponent? CurrentTagComponent;

	private readonly List<int> DisableTagIds = new List<int>();

	private readonly List<ITagTask> DisableTagTasks = new List<ITagTask>();

	private bool LockEntityAimVisible = true;

	protected override void OnInitialize()
	{
		InitCursorAxis();
		CurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		EntityHandle? currentEntity = CurrentEntity;
		if (currentEntity != null && currentEntity.Valid)
		{
			CurrentTagComponent = ((Entity)CurrentEntity.Entity).GetComponent<BaseTagComponent>();
			CurrentEntityActorComponent = ((Entity)CurrentEntity.Entity).GetComponent<BaseActorComponent>();
			CurrentEntityManipulateComponent = ((Entity)CurrentEntity.Entity).GetComponent<CharacterManipulateComponent>();
		}
		FightCameraLogicComponent = ((Entity)CameraController.Instance.MainModel.FightCamera).GetComponent(typeof(FightCameraLogicComponent)) as FightCameraLogicComponent;
		string stringConfig = ConfigCommonParamById.GetStringConfig("ManipulateAimVisibleTags");
		if (string.IsNullOrEmpty(stringConfig))
		{
			return;
		}
		string[] array = stringConfig.Split(',');
		for (int i = 0; i < array.Length; i++)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(array[i]);
			if (tagIdByName > 0)
			{
				DisableTagIds.Add(tagIdByName);
			}
		}
	}

	protected override void OnDestroyed()
	{
		Deactivate();
		ClearDisableTagTasks();
		CurrentEntity = null;
		CurrentEntityActorComponent = null;
		CurrentEntityManipulateComponent = null;
		CurrentTagComponent = null;
		DisableTagIds.Clear();
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Add<bool, Entity, bool>(EEventName.OnManipulateSwitchToNewTarget, OnSwitchToNewTarget);
		EventSystem.Instance.Add<float, string>(EEventName.OnManipulateStartChanting, OnManipulateStart);
		EventSystem.Instance.Add(EEventName.OnManipulateCancelChanting, (Action)OnManipulateCancel);
		EventSystem.Instance.Add(EEventName.OnManipulateCompleteChanting, (Action)OnManipulateComplete);
		EventSystem.Instance.Add<Entity, CharacterPart>(EEventName.ManipulateStartLockCastTarget, OnManipulateStartLockCastTarget);
		EventSystem.Instance.Add(EEventName.ManipulateEndLockCastTarget, (Action)OnManipulateEndLockCastTarget);
		EventSystem.Instance.Add(EEventName.HiddenManipulateUI, (Action)OnManipulateEnded);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRoleCompleted);
		EventSystem.Instance.Remove<bool, Entity, bool>(EEventName.OnManipulateSwitchToNewTarget, OnSwitchToNewTarget);
		EventSystem.Instance.Remove<float, string>(EEventName.OnManipulateStartChanting, OnManipulateStart);
		EventSystem.Instance.Remove(EEventName.OnManipulateCancelChanting, (Action)OnManipulateCancel);
		EventSystem.Instance.Remove(EEventName.OnManipulateCompleteChanting, (Action)OnManipulateComplete);
		EventSystem.Instance.Remove<Entity, CharacterPart>(EEventName.ManipulateStartLockCastTarget, OnManipulateStartLockCastTarget);
		EventSystem.Instance.Remove(EEventName.ManipulateEndLockCastTarget, (Action)OnManipulateEndLockCastTarget);
		EventSystem.Instance.Remove(EEventName.HiddenManipulateUI, (Action)OnManipulateEnded);
	}

	private void OnChangeRoleCompleted(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		CurrentEntity = newEntityHandle;
		CurrentEntityActorComponent = ((Entity)CurrentEntity.Entity).GetComponent<BaseActorComponent>();
		CurrentEntityManipulateComponent = ((Entity)CurrentEntity.Entity).GetComponent<CharacterManipulateComponent>();
		CurrentTagComponent = ((Entity)newEntityHandle.Entity).GetComponent<BaseTagComponent>();
		ClearDisableTagTasks();
		foreach (int disableTagId in DisableTagIds)
		{
			ITagTask tagTask = CurrentTagComponent.ListenForTagAddOrRemove(disableTagId, OnDisableTagChanged, ListenTagStat);
			if (tagTask != null)
			{
				DisableTagTasks.Add(tagTask);
			}
		}
	}

	private void OnManipulateStart(float time, string resId)
	{
		LockEntityAimVisible = string.IsNullOrEmpty(resId);
		ChangeState(EManipulateCursorState.Chanting);
		ManipulateCursorUnit?.StartProcess(time);
	}

	private void OnManipulateCancel()
	{
		ChangeState(EManipulateCursorState.NoTarget);
	}

	private void OnManipulateComplete()
	{
		ChangeState(EManipulateCursorState.Holding);
	}

	private void OnManipulateStartLockCastTarget(Entity lockEntity, CharacterPart lockPart)
	{
		if (!((ObjectBase)lockEntity).Valid)
		{
			IsCastTarget = false;
			ChangeState(EManipulateCursorState.NoTarget);
			return;
		}
		IsCastTarget = true;
		if (!LockEntityAimVisible)
		{
			ChangeState(EManipulateCursorState.Holding);
		}
		else
		{
			Activate(lockEntity);
		}
	}

	private void OnManipulateEndLockCastTarget()
	{
		IsCastTarget = false;
		ChangeState(EManipulateCursorState.NoTarget);
	}

	private void OnManipulateEnded()
	{
		ChangeState(EManipulateCursorState.NoTarget);
	}

	public new void OnInputControllerChanged(EInputControllerType last, EInputControllerType now)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Invalid comparison between Unknown and I4
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		if (ManipulateCursorUnit != null && last != now && ((int)last == 5 || (int)now == 5))
		{
			DestroyHudUnit(ManipulateCursorUnit);
			ManipulateCursorUnit = null;
			NewManipulateCursorUnit();
		}
	}

	private void OnSwitchToNewTarget(bool isActive, Entity? entity, bool isCastTarget)
	{
		IsCastTarget = isCastTarget;
		if (!isActive)
		{
			ChangeState(EManipulateCursorState.NoTarget);
		}
		else if (entity == null || !((ObjectBase)entity).Valid)
		{
			if (isCastTarget)
			{
				ChangeState(EManipulateCursorState.Holding);
			}
			else
			{
				ChangeState(EManipulateCursorState.NoTarget);
			}
		}
		else if (IsCastTarget && !LockEntityAimVisible)
		{
			ChangeState(EManipulateCursorState.Holding);
		}
		else
		{
			Activate(entity);
		}
	}

	protected override void OnAfterTick(float delta)
	{
		Refresh();
	}

	private void OnDisableTagChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			ManipulateCursorUnit?.SetActive(visibility: false);
		}
		else
		{
			RefreshVisible();
		}
	}

	private bool RefreshVisible()
	{
		if (ManipulateCursorUnit == null)
		{
			return false;
		}
		if (ManipulateCursorUnit.InAsyncLoading())
		{
			return false;
		}
		bool flag = !HasDisableTag();
		if (ManipulateCursorUnit.GetActive() != flag)
		{
			ManipulateCursorUnit.SetActive(flag);
		}
		return flag;
	}

	private bool HasDisableTag()
	{
		if (CurrentTagComponent == null || DisableTagIds.Count == 0)
		{
			return false;
		}
		foreach (int disableTagId in DisableTagIds)
		{
			if (CurrentTagComponent.HasTag(disableTagId))
			{
				return true;
			}
		}
		return false;
	}

	private void PlayActivateEffect()
	{
		ManipulateCursorUnit?.PlayActivateEffect();
	}

	private void Activate(Entity entity)
	{
		SelectEntity = entity;
		SelectActorComponent = entity.GetComponent<BaseActorComponent>();
		if (SelectActorComponent is SceneItemActorComponent sceneItemActorComponent)
		{
			SelectActor = SceneInteractionManager.Get().GetMainCollisionActor(sceneItemActorComponent.GetSceneInteractionLevelHandleId());
			AActor? selectActor = SelectActor;
			if (selectActor == null || !((UnrealObject)selectActor).IsValid())
			{
				SelectActor = SelectActorComponent.Owner;
			}
		}
		else
		{
			SelectActor = SelectActorComponent.Owner;
		}
		ChangeState(EManipulateCursorState.Target);
		if (ManipulateCursorUnit != null)
		{
			if (!ManipulateCursorUnit.InAsyncLoading())
			{
				Refresh();
				RefreshVisible();
				PlayActivateEffect();
				RefreshIconPath();
			}
		}
		else
		{
			NewManipulateCursorUnit();
		}
	}

	private void RefreshIconPath()
	{
		if (Info.Instance.IsInTouch())
		{
			Entity? selectEntity = SelectEntity;
			string iconPath = ((selectEntity != null) ? selectEntity.GetComponent<SceneItemExploreInteractComponent>() : null)?.ExploreSkillUiResource;
			ManipulateCursorUnit?.SetIconPath(iconPath);
		}
	}

	private void Deactivate()
	{
		if (ManipulateCursorUnit != null)
		{
			DestroyHudUnit(ManipulateCursorUnit);
			ManipulateCursorUnit = null;
			SelectEntity = null;
			SelectActorComponent = null;
			SelectActor = null;
		}
	}

	private void ClearDisableTagTasks()
	{
		foreach (ITagTask disableTagTask in DisableTagTasks)
		{
			disableTagTask.EndTask();
		}
		DisableTagTasks.Clear();
	}

	private void Refresh()
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (ManipulateCursorUnit == null || ManipulateCursorUnit.InAsyncLoading() || !ManipulateCursorUnit.GetActive())
		{
			return;
		}
		Vector playerLocation = GetPlayerLocation();
		if (playerLocation == null)
		{
			return;
		}
		Vector selectActorLocation = GetSelectActorLocation();
		if (selectActorLocation != null)
		{
			(FVector2D, Nullable) inEllipsePosition = GetInEllipsePosition(playerLocation, selectActorLocation.ToUeVector(false));
			Vector2D val = new Vector2D();
			val.FromUeVector2D((IVector2D)(object)inEllipsePosition.Item1);
			Nullable item = inEllipsePosition.Item2;
			bool isInScreen = false;
			if (item.HasValue)
			{
				isInScreen = FightCameraLogicComponent.GetScreenPositionIsInRange(item.Value, FightCameraLogicComponent.CameraAdjustController.CheckInScreenMinX, FightCameraLogicComponent.CameraAdjustController.CheckInScreenMaxX, FightCameraLogicComponent.CameraAdjustController.CheckInScreenMinY, FightCameraLogicComponent.CameraAdjustController.CheckInScreenMaxY);
			}
			ManipulateCursorUnit.Refresh(isInScreen, val, IsCastTarget);
		}
	}

	private Vector? GetPlayerLocation()
	{
		return CurrentEntityActorComponent?.ActorLocationProxy;
	}

	private Vector? GetSelectActorLocation()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		Entity? selectEntity = SelectEntity;
		if (selectEntity == null || !((ObjectBase)selectEntity).Valid)
		{
			return null;
		}
		AActor? selectActor = SelectActor;
		if (selectActor == null || !((UnrealObject)selectActor).IsValid())
		{
			return null;
		}
		Vector val = Vector.Create((IVector)(object)SelectActor.D_K2_GetActorLocation());
		SceneItemManipulatableComponent component = SelectEntity.GetComponent<SceneItemManipulatableComponent>();
		if (component != null && component.GetPassThroughPortalType() != CharacterManipulateComponent.EPassThroughPortalType.None)
		{
			PortalUtils.Instance.GetMappingPosToOtherPortal(val, component.GetPassThroughPortalId(), component.GetPassThroughPortalType() == CharacterManipulateComponent.EPassThroughPortalType.AToB, val);
		}
		Vector targetPartLocation = ManipulaterModel.Instance.GetTargetPartLocation();
		if (targetPartLocation != Vector.ZeroVectorProxy)
		{
			val = targetPartLocation;
		}
		SceneItemDamageComponent component2 = SelectEntity.GetComponent<SceneItemDamageComponent>();
		if (component2 != null && IsCastTarget)
		{
			val = component2.GetHitPoint();
		}
		SceneItemOutletComponent component3 = SelectEntity.GetComponent<SceneItemOutletComponent>();
		if (component3 != null && IsCastTarget)
		{
			val = component3.GetSocketLocation(CurrentEntityManipulateComponent.GetHoldingEntity());
		}
		GamePlayHitGearComponent component4 = SelectEntity.GetComponent<GamePlayHitGearComponent>();
		if (component4 != null && IsCastTarget)
		{
			val = component4.GetHitPoint();
		}
		SceneItemExploreInteractComponent component5 = SelectEntity.GetComponent<SceneItemExploreInteractComponent>();
		if (component5 != null)
		{
			val = component5.Location;
		}
		return val;
	}

	private void NewManipulateCursorUnit()
	{
		NewHudUnitWithReturn(typeof(ManipulateCursorUnit), "UiItem_ObjControl", out ManipulateCursorUnit, showAfterCreate: true, (ManipulateCursorUnit _) =>
		{
			if (State == EManipulateCursorState.NoTarget)
			{
				Deactivate();
			}
			else
			{
				ManipulateCursorUnit?.SetCloseAnimCallback(Deactivate);
				Refresh();
				RefreshVisible();
				PlayActivateEffect();
				RefreshIconPath();
			}
		});
	}

	private void ChangeState(EManipulateCursorState state)
	{
		if (State == state)
		{
			return;
		}
		EManipulateCursorState state2 = State;
		State = state;
		if (ManipulateCursorUnit == null)
		{
			return;
		}
		switch (State)
		{
		case EManipulateCursorState.NoTarget:
			switch (state2)
			{
			case EManipulateCursorState.Target:
				ManipulateCursorUnit.EndProcess(resetProcess: true);
				ManipulateCursorUnit.PlayCloseAnim(0f);
				break;
			case EManipulateCursorState.Chanting:
				ManipulateCursorUnit.EndProcess(resetProcess: true);
				ManipulateCursorUnit.PlayInterruptedAnim();
				ManipulateCursorUnit.PlayCloseAnim(200f);
				break;
			}
			break;
		case EManipulateCursorState.Target:
			ManipulateCursorUnit.StopCloseAnim();
			ManipulateCursorUnit.EndProcess(resetProcess: true);
			ManipulateCursorUnit.Appear();
			break;
		case EManipulateCursorState.Chanting:
			ManipulateCursorUnit.PlayStartAnim();
			ManipulateCursorUnit.PlayProcessAnim();
			break;
		case EManipulateCursorState.Holding:
			if (state2 == EManipulateCursorState.Chanting)
			{
				ManipulateCursorUnit.EndProcess(resetProcess: false);
				ManipulateCursorUnit.PlayCompleteAnim();
				ManipulateCursorUnit.PlayCloseAnim(500f);
			}
			else
			{
				ManipulateCursorUnit.PlayCloseAnim(0f);
			}
			break;
		}
	}

	public ManipulateCursorHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
	}
}
