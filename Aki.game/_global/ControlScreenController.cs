using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Controller(0)]
public class ControlScreenController : UiControllerBase
{
	private int CurrentAddEventEntityId;

	private static ControlScreenController? _Instance;

	public static ControlScreenController Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add(EEventName.OnRoleGoDown, (Delegate)new Action<int>(OnRoleGoDown));
		InputDistributeController.Instance.BindTouches(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, OnTouch);
	}

	protected override void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnFormationLoadCompleted);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.OnRoleGoDown, (Delegate)new Action<int>(OnRoleGoDown));
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		InputDistributeController.Instance.UnBindTouches(new int[10] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 }, OnTouch);
	}

	private void TouchTrigger(bool bTouchPress, int touchId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData((EFingerIndex)touchId);
		if (touchFingerData == null)
		{
			return;
		}
		ControlScreenModel instance = ControlScreenModel.Instance;
		if (bTouchPress)
		{
			ULGUIPointerEventData pointerEventData = touchFingerData.GetPointerEventData();
			USceneComponent val = ((pointerEventData != null) ? pointerEventData.enterComponent : null);
			USceneComponent val2 = ((pointerEventData != null) ? pointerEventData.pressComponent : null);
			if (!touchFingerData.IsTouchEmpty() && !touchFingerData.IsTouchComponentContainTag(ControlScreenDefine.ignoreTag))
			{
				touchFingerData.GetFingerIndex();
				if (pointerEventData != null)
				{
					_ = BattleUiModel.Instance.IsOpenJoystickLog;
				}
				else
				{
					_ = BattleUiModel.Instance.IsOpenJoystickLog;
				}
				return;
			}
			instance.AddTouchEmptyFingerData(touchFingerData);
			if (instance.IsDoubleTouch(touchId) && instance.IsDoubleTouchResetCameraComponent(touchFingerData, ControlScreenDefine.resetCameraTag))
			{
				BattleUiControl.Instance.ResetFocus();
			}
			instance.SetCurrentTouchTimeStamp(Number.op_Implicit(TimeUtil.Instance.GetServerTimeStamp()));
			instance.SetCurrentTouchId(touchId);
			if (val != null)
			{
				instance.SetCurrentEnterComponent(val);
			}
			if (val2 != null)
			{
				instance.SetCurrentPressComponent(val2);
			}
		}
		else
		{
			instance.RemoveTouchEmptyFingerData(touchFingerData);
		}
	}

	private void TouchMoved(int touchId)
	{
		ControlScreenModel instance = ControlScreenModel.Instance;
		switch (instance.GetTouchEmptyFingerDataCount())
		{
		case 1:
			RefreshCameraRotation((EFingerIndex)touchId);
			break;
		case 2:
		{
			TouchFingerData[] touchEmptyFingerDataByCount = instance.GetTouchEmptyFingerDataByCount(2);
			TouchFingerData touchFingerData = touchEmptyFingerDataByCount[0];
			TouchFingerData obj = touchEmptyFingerDataByCount[1];
			EFingerIndex fingerIndex = touchFingerData.GetFingerIndex();
			EFingerIndex fingerIndex2 = obj.GetFingerIndex();
			RefreshCameraSpringLength(fingerIndex, fingerIndex2);
			break;
		}
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification _)
	{
		InputDistributeDefine.ETouchType touchType = touchData.TouchType;
		int touchId = int.Parse(touchIdName);
		switch (touchType)
		{
		case InputDistributeDefine.ETouchType.TouchBegin:
			TouchTrigger(bTouchPress: true, touchId);
			break;
		case InputDistributeDefine.ETouchType.TouchEnd:
			TouchTrigger(bTouchPress: false, touchId);
			break;
		case InputDistributeDefine.ETouchType.TouchMove:
			TouchMoved(touchId);
			break;
		}
	}

	public bool RefreshCameraRotation(EFingerIndex fingerIndex)
	{
		if (!CanCameraRotationInput())
		{
			_ = BattleUiModel.Instance.IsOpenJoystickLog;
			return false;
		}
		TouchFingerData touchFingerData = TouchFingerManager.Instance.GetTouchFingerData(fingerIndex);
		if (touchFingerData == null)
		{
			return false;
		}
		if (!touchFingerData.IsInTouch())
		{
			return false;
		}
		if (!ControlScreenModel.Instance.IsTouchEmpty(fingerIndex))
		{
			return false;
		}
		ExecuteCameraRotation(fingerIndex);
		return true;
	}

	public bool RefreshCameraSpringLength(EFingerIndex aFingerIndex, EFingerIndex bFingerIndex)
	{
		if (!CanCameraZoomInput())
		{
			return false;
		}
		ExecuteCameraZoom(aFingerIndex, bFingerIndex);
		return true;
	}

	public void ExecuteCameraRotation(EFingerIndex fingerIndex)
	{
		(float, float)? fingerDirection = TouchFingerManager.Instance.GetFingerDirection(fingerIndex);
		if (fingerDirection.HasValue)
		{
			float rotationScreenRate = ControlScreenModel.Instance.GetRotationScreenRate();
			float value = fingerDirection.Value.Item1 * rotationScreenRate;
			float value2 = fingerDirection.Value.Item2 * rotationScreenRate;
			InputController.Instance.InputAxis(EInputAxis.Turn, value);
			InputController.Instance.InputAxis(EInputAxis.LookUp, value2);
		}
	}

	public void ExecuteCameraZoom(EFingerIndex aFingerIndex, EFingerIndex bFingerIndex)
	{
		ControlScreenModel instance = ControlScreenModel.Instance;
		float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(aFingerIndex, bFingerIndex);
		float value = MathUtils.Instance.RangeClamp(fingerExpandCloseValue, instance.MinTouchMoveDifference, instance.MaxTouchMoveDifference, instance.MinTouchMoveValue, instance.MaxTouchMoveValue);
		InputController.Instance.InputAxis(EInputAxis.Zoom, value);
	}

	public void OnFormationLoadCompleted()
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			ControlScreenModel.Instance.RefreshRotationScreenRate();
			AddRoleEvents((Entity)(object)getCurrentEntity.Entity);
		}
	}

	public void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null)
		{
			ControlScreenModel.Instance.RefreshRotationScreenRate();
			AddRoleEvents((Entity)(object)getCurrentEntity.Entity);
		}
	}

	public void OnRoleGoDown(int creatureDataId)
	{
		EntityHandle entity = CreatureModel.Instance.GetEntity(creatureDataId);
		if (entity != null)
		{
			RemoveRoleEvents(entity);
		}
	}

	public void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComponent component = ((Entity)handle.Entity).GetComponent<CreatureDataComponent>();
		if (component != null && ((EntityComponent)component).Valid && (int)component.GetEntityType() == 0 && PlayerInfoModel.Instance.GetId() == component.GetPlayerId())
		{
			RemoveRoleEvents(handle);
		}
	}

	private void AddRoleEvents(Entity entity)
	{
		int id = ((ObjectBase)entity).Id;
		if (CurrentAddEventEntityId == id)
		{
			return;
		}
		CurrentAddEventEntityId = id;
		if (entity != null)
		{
			if (!EventSystem.Instance.HasWithTarget((object)entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(OnCharCameraStateChanged)))
			{
				EventSystem.Instance.AddWithTarget((object)entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(OnCharCameraStateChanged));
			}
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(id);
			if (entityById != null && !EventSystem.Instance.HasWithTarget((object)entityById, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
			{
				EventSystem.Instance.AddWithTargetUseHoldKey<ERemoveEntityType, EntityHandle>(this, entityById, EEventName.RemoveEntity, OnRemoveEntity);
			}
		}
	}

	private void RemoveRoleEvents(EntityHandle handle)
	{
		if (EventSystem.Instance.HasWithTarget((object)handle.Entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(OnCharCameraStateChanged)))
		{
			EventSystem.Instance.RemoveWithTarget((object)handle.Entity, EEventName.CharOnDirectionStateChanged, (Delegate)new Action<ECharDirectionState, ECharDirectionState>(OnCharCameraStateChanged));
		}
		if (EventSystem.Instance.HasWithTarget((object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity)))
		{
			EventSystem.Instance.RemoveWithTargetUseKey((object)this, (object)handle, EEventName.RemoveEntity, (Delegate)new Action<ERemoveEntityType, EntityHandle>(OnRemoveEntity));
		}
	}

	public void OnCharCameraStateChanged(ECharDirectionState oldMoveState, ECharDirectionState newMoveState)
	{
		if (newMoveState != oldMoveState)
		{
			ControlScreenModel.Instance.RefreshRotationScreenRate();
		}
	}

	private bool CanCameraRotationInput()
	{
		return InputDistributeController.Instance.IsAllowFightCameraRotationInput();
	}

	private bool CanCameraZoomInput()
	{
		return InputDistributeController.Instance.IsAllowFightCameraZoomInput();
	}

	public static ControlScreenController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ControlScreenController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ControlScreenController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
