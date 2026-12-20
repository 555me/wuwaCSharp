using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class LockExecutionHandle : HudUnitHandleBase
{
	private static readonly FName _hitCaseSocket = new FName("HitCase");

	private readonly Vector2D ScreenPos = new Vector2D();

	private LockExecutionUnit? LockExecutionUnit;

	private EntityHandle? EntityHandle;

	private bool IsLoading;

	private bool IsActive;

	private double MinDistanceSquare;

	protected override void OnInitialize()
	{
		MinDistanceSquare = ConfigCommonParamById.GetIntConfig("LockExecutionShowDistance").Value;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add<bool, int, ECustomOptionType?>(EEventName.OnEnterOrExitExecutionRange, OnEnterOrExitExecutionRange);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove<bool, int, ECustomOptionType?>(EEventName.OnEnterOrExitExecutionRange, OnEnterOrExitExecutionRange);
	}

	private void OnEnterOrExitExecutionRange(bool isEnter, int entityId, ECustomOptionType? optionType)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (isEnter && optionType == ECustomOptionType.Execution)
		{
			Nullable executionConfByEntityId = GetExecutionConfByEntityId(entityId);
			if (executionConfByEntityId.HasValue)
			{
				ExecutionConf value = executionConfByEntityId.Value;
				if (value.UIType == 1)
				{
					OnShowExecutionUi(entityId);
					return;
				}
			}
			if (EntityHandle != null)
			{
				OnHideExecutionUi(EntityHandle.Id);
			}
		}
		else
		{
			OnHideExecutionUi(entityId);
		}
	}

	private Nullable GetExecutionConfByEntityId(int entityId)
	{
		EntityHandle handle = CharacterModel.Instance.GetHandle(entityId);
		if (handle == null || !handle.Valid)
		{
			return null;
		}
		return ((Entity)handle.Entity).GetComponent<ExecutionComponent>()?.GetExecutionConf();
	}

	private void OnShowExecutionUi(int entityId)
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || entityHandle.Id != entityId)
		{
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
			if (entityById == null)
			{
				OnRemove();
				return;
			}
			RemoveEntityEvents();
			EntityHandle = entityById;
			OnAdd();
		}
	}

	private void OnHideExecutionUi(int entityId)
	{
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle != null && entityHandle.Id == entityId)
		{
			OnRemove();
		}
	}

	private void OnAdd()
	{
		AddEntityEvents();
		TryActivate();
	}

	private void OnRemove()
	{
		RemoveEntityEvents();
		IsActive = false;
		TryDeactivate();
		EntityHandle = null;
	}

	private void AddEntityEvents()
	{
		if (EntityHandle != null)
		{
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void RemoveEntityEvents()
	{
		if (EntityHandle != null)
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (EntityHandle != null)
		{
			OnRemove();
		}
	}

	protected override void OnTick(float delta)
	{
		if (!IsLoading && LockExecutionUnit != null)
		{
			RefreshActiveAndPosition();
			if (IsActive)
			{
				LockExecutionUnit.TryShow();
			}
			else
			{
				LockExecutionUnit.TryHide(playCloseAnim: true);
			}
		}
	}

	private void RefreshActiveAndPosition()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle? entityHandle = EntityHandle;
		if (entityHandle == null || !entityHandle.Valid)
		{
			IsActive = false;
			return;
		}
		Nullable worldLocation = GetWorldLocation();
		if (!worldLocation.HasValue)
		{
			IsActive = false;
			return;
		}
		Vector cameraLocation = CameraController.Instance.MainModel.CameraLocation;
		if (Math.Pow(cameraLocation.X - worldLocation.Value.X, 2.0) + Math.Pow(cameraLocation.Y - worldLocation.Value.Y, 2.0) + Math.Pow(cameraLocation.Z - worldLocation.Value.Z, 2.0) < MinDistanceSquare)
		{
			IsActive = false;
			return;
		}
		if (!HudUnitUtils.PositionUtil.ProjectWorldToScreen(worldLocation.Value, ScreenPos))
		{
			IsActive = false;
			return;
		}
		IsActive = true;
		LockExecutionUnit.GetRootItem().SetAnchorOffset(ScreenPos.ToUeVector2D(false));
	}

	private void TryActivate()
	{
		if (LockExecutionUnit != null)
		{
			RefreshActiveAndPosition();
			if (IsActive)
			{
				LockExecutionUnit.TryShow();
			}
			else
			{
				LockExecutionUnit.TryHide(playCloseAnim: true);
			}
		}
		else
		{
			Activate();
		}
	}

	private void Activate()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		if (IsLoading)
		{
			return;
		}
		IsLoading = true;
		UniTaskExtensions.ContinueWith<LockExecutionUnit>(NewHudUnit<LockExecutionUnit>(typeof(LockExecutionUnit), "UiItem_PutDeath", showAfterCreate: false), (Action<LockExecutionUnit>)((LockExecutionUnit lockExecutionUnit) =>
		{
			if (lockExecutionUnit != null && !IsDestroyed)
			{
				IsLoading = false;
				LockExecutionUnit = lockExecutionUnit;
				RefreshActiveAndPosition();
				if (IsActive)
				{
					LockExecutionUnit.TryShow();
				}
				else
				{
					LockExecutionUnit.TryHide(playCloseAnim: false);
				}
			}
		}));
	}

	private void TryDeactivate()
	{
		if (LockExecutionUnit != null)
		{
			LockExecutionUnit.TryHide(playCloseAnim: true);
		}
	}

	private Nullable GetWorldLocation()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((Entity)EntityHandle.Entity).GetComponent<BaseActorComponent>().Owner;
		if (!(owner is TsBaseCharacter))
		{
			return null;
		}
		return ((USceneComponent)((ACharacter)(owner as TsBaseCharacter)).Mesh).D_GetSocketLocation(_hitCaseSocket);
	}

	public LockExecutionHandle()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
	}

	static LockExecutionHandle()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
