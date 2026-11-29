using System;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class FreeCameraInputComponent : EntityComponent
{
	private const int MOVE_STEP = 10;

	private const int ROTATE_STEP = 3;

	private const int FOV_STEP = 1;

	private const float TWEEN_TIME = 2f;

	private const float DRAG_TWEEN_TIME = 0.8f;

	private FreeCameraLogicComponent? LogicComponent;

	private bool IsInputDirty;

	private readonly FreeCameraLogicComponent.ICameraMoveData ForwardData = new FreeCameraLogicComponent.CameraMoveDataImpl
	{
		Distance = 0f,
		IsMoveBySelf = true
	};

	private readonly FreeCameraLogicComponent.ICameraMoveData RightData = new FreeCameraLogicComponent.CameraMoveDataImpl
	{
		Distance = 0f,
		IsMoveBySelf = true
	};

	private readonly FreeCameraLogicComponent.ICameraMoveData UpData = new FreeCameraLogicComponent.CameraMoveDataImpl
	{
		Distance = 0f,
		IsMoveBySelf = true
	};

	private float RotateLookUp;

	private float RotateTurn;

	private float DeltaFov;

	private UUIDraggableComponent? DragComponent;

	private Nullable CurrentDragPosition;

	private Vector2D DragDeltaPos = Vector2D.Create();

	public bool CanCameraInput;

	private double PointerDownTime;

	private readonly Vector2D ViewportSize = Vector2D.Create();

	public override Type[] Dependencies => new Type[1] { typeof(FreeCameraLogicComponent) };

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		LogicComponent = ((EntityComponent)this).Entity.GetComponent<FreeCameraLogicComponent>();
		InitViewportSize();
		return LogicComponent != null;
	}

	private void HandleInputDirty()
	{
		if (ForwardData.Distance == 0f && RightData.Distance == 0f && UpData.Distance == 0f && RotateLookUp == 0f && RotateTurn == 0f && DeltaFov == 0f)
		{
			IsInputDirty = false;
		}
	}

	private void ResetData()
	{
		ForwardData.Distance = 0f;
		RightData.Distance = 0f;
		UpData.Distance = 0f;
		RotateLookUp = 0f;
		RotateTurn = 0f;
		DeltaFov = 0f;
		IsInputDirty = false;
	}

	protected override void OnTick(float delta)
	{
		if (IsInputDirty)
		{
			HandleInputDirty();
			LogicComponent?.ReceiveCameraInput(ForwardData, RightData, UpData, RotateLookUp, RotateTurn, DeltaFov);
			ResetData();
		}
	}

	public void BindAxes(UUIDraggableComponent? dragComponent = null)
	{
		InputDistributeController.Instance.BindAxes(new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "Zoom", "UiIncrease", "UiReduce" }), InputCameraFov);
		InputDistributeController.Instance.BindAxis("MoveForward", InputCameraForward);
		InputDistributeController.Instance.BindAxis("MoveRight", InputCameraRight);
		InputDistributeController.Instance.BindAxis("UiMoveForward", InputCameraForward);
		InputDistributeController.Instance.BindAxis("UiMoveRight", InputCameraRight);
		InputDistributeController.Instance.BindAxis("LookUp", InputCameraLookUp);
		InputDistributeController.Instance.BindAxis("Turn", InputCameraTurn);
		DragComponent = dragComponent;
		if (DragComponent != null)
		{
			DragComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
			DragComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
			DragComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerEndDragCallBack);
			DragComponent.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallBack);
		}
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
	}

	public void UnBindAxes()
	{
		InputDistributeController.Instance.UnBindAxes(new _003C_003Ez__ReadOnlyArray<string>(new string[3] { "Zoom", "UiIncrease", "UiReduce" }), InputCameraFov);
		InputDistributeController.Instance.UnBindAxis("MoveForward", InputCameraForward);
		InputDistributeController.Instance.UnBindAxis("MoveRight", InputCameraRight);
		InputDistributeController.Instance.UnBindAxis("UiMoveForward", InputCameraForward);
		InputDistributeController.Instance.UnBindAxis("UiMoveRight", InputCameraRight);
		InputDistributeController.Instance.UnBindAxis("LookUp", InputCameraLookUp);
		InputDistributeController.Instance.UnBindAxis("Turn", InputCameraTurn);
		if (DragComponent != null)
		{
			((FScriptDelegate)DragComponent.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)DragComponent.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)DragComponent.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)DragComponent.OnPointerScrollCallBack).Unbind();
			DragComponent = null;
		}
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
	}

	private void InitViewportSize()
	{
		ViewportSize.X = UiLayer.Instance.UiRootItem.GetWidth();
		ViewportSize.Y = UiLayer.Instance.UiRootItem.GetHeight();
	}

	protected void InputCameraFov(string axisName, float value, InputIdentification inputIdentification)
	{
		InputCameraFieldFov(value * 1f);
	}

	protected void InputCameraForward(string axisName, float value, InputIdentification inputIdentification)
	{
		InputCameraMoveForward(value * 10f);
	}

	protected void InputCameraRight(string axisName, float value, InputIdentification inputIdentification)
	{
		InputCameraMoveRight(value * 10f);
	}

	protected void InputCameraUp(string axisName, float value, InputIdentification inputIdentification)
	{
		InputCameraMoveUp(value * 10f);
	}

	protected void InputCameraLookUp(string axisName, float value, InputIdentification inputIdentification)
	{
		InputCameraRotateLookUp((0f - value) * 3f);
	}

	protected void InputCameraTurn(string axisName, float value, InputIdentification inputIdentification)
	{
		InputCameraRotateTurn(value * 3f);
	}

	public void InputCameraMoveForward(float value)
	{
		if (value != 0f)
		{
			ForwardData.Distance = value;
			IsInputDirty = true;
		}
	}

	public void InputCameraMoveRight(float value)
	{
		if (value != 0f)
		{
			RightData.Distance = value;
			IsInputDirty = true;
		}
	}

	public void InputCameraMoveUp(float value)
	{
		if (value != 0f)
		{
			UpData.Distance = value;
			IsInputDirty = true;
		}
	}

	public void InputCameraRotateLookUp(float value)
	{
		if (value != 0f || RotateLookUp != 0f)
		{
			RotateLookUp = value;
			IsInputDirty = true;
		}
	}

	public void InputCameraRotateTurn(float value)
	{
		if (value != 0f || RotateTurn != 0f)
		{
			RotateTurn = value;
			IsInputDirty = true;
		}
	}

	public void InputCameraFieldFov(float value)
	{
		if (value != 0f)
		{
			DeltaFov = value;
			IsInputDirty = true;
		}
	}

	public void SetIsMoveBySelf(bool isMoveBySelf)
	{
		ForwardData.IsMoveBySelf = isMoveBySelf;
		RightData.IsMoveBySelf = isMoveBySelf;
		UpData.IsMoveBySelf = isMoveBySelf;
	}

	public void SetUpMoveByWorld()
	{
		UpData.IsMoveBySelf = false;
	}

	public void SetForwardMoveByWorld()
	{
		ForwardData.IsMoveBySelf = false;
	}

	public void SetRightMoveByWorld()
	{
		RightData.IsMoveBySelf = false;
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (CanCameraInput)
		{
			PointerDownTime = Time.Instance.NowSeconds;
			CurrentDragPosition = eventData.GetLocalPointInPlane();
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (!CanCameraInput || TouchFingerManager.Instance.GetTouchFingerCount() > 1 || InputSettings.Instance.IsInputKeyDown("RightMouseButton"))
		{
			CurrentDragPosition = null;
			DragDeltaPos.Reset();
			return;
		}
		Nullable currentDragPosition = CurrentDragPosition;
		CurrentDragPosition = eventData.GetLocalPointInPlane();
		if (currentDragPosition.HasValue)
		{
			float num = CurrentDragPosition.Value.X - currentDragPosition.Value.X;
			float num2 = CurrentDragPosition.Value.Y - currentDragPosition.Value.Y;
			DragDeltaPos = Vector2D.Create((double)num, (double)num2);
			if (num != 0f)
			{
				InputCameraMoveRight(0f - num);
			}
			if (num2 != 0f)
			{
				InputCameraMoveForward(0f - num2);
			}
		}
	}

	private void OnPointerEndDragCallBack(ULGUIPointerEventData? eventData)
	{
		if (CanCameraInput)
		{
			if (!DragDeltaPos.Normalize(0.0))
			{
				DragDeltaPos.Reset();
				return;
			}
			double num = Time.Instance.NowSeconds - PointerDownTime;
			float num2 = (float)MathUtils.Instance.Clamp(DragDeltaPos.X / num, 0.0 - ViewportSize.X, ViewportSize.X);
			float num3 = (float)MathUtils.Instance.Clamp(DragDeltaPos.Y / num, 0.0 - ViewportSize.Y, ViewportSize.Y);
			RightData.Distance = 2f * num2;
			ForwardData.Distance = 2f * num3;
			LogicComponent?.ReceiveCameraInput(ForwardData, RightData, UpData, RotateLookUp, RotateTurn, DeltaFov, 0.8f, CurveUtils.CreateCurve(ECurveType.Squared, 0.5f), blendOnlyWhenExceedLimit: true);
			ResetData();
			CurrentDragPosition = null;
		}
	}

	private void OnPointerScrollCallBack(ULGUIPointerEventData? eventData)
	{
		if (CanCameraInput && eventData.scrollAxisValue != 0f)
		{
			InputCameraFieldFov(eventData.scrollAxisValue);
		}
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		if (CanCameraInput && touchData.TouchType == InputDistributeDefine.ETouchType.TouchMove)
		{
			TouchMoved();
		}
	}

	private void TouchMoved()
	{
		if (CanCameraInput && TouchFingerManager.Instance.GetTouchFingerCount() > 1)
		{
			float fingerExpandCloseValue = TouchFingerManager.Instance.GetFingerExpandCloseValue(EFingerIndex.One, EFingerIndex.Two);
			InputCameraFieldFov(fingerExpandCloseValue);
		}
	}

	public void ResetInputData()
	{
		ForwardData.Distance = 0f;
		RightData.Distance = 0f;
		UpData.Distance = 0f;
		RotateLookUp = 0f;
		RotateTurn = 0f;
		DeltaFov = 0f;
		IsInputDirty = false;
		LogicComponent?.ResetToInit();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		FreeCameraInputComponent freeCameraInputComponent = (FreeCameraInputComponent)(object)componentTemplate;
		if (freeCameraInputComponent.LogicComponent == null)
		{
			LogicComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LogicComponent), "LogicComponent"))
		{
			return false;
		}
		IsInputDirty = freeCameraInputComponent.IsInputDirty;
		if (freeCameraInputComponent.ForwardData != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ForwardData), "ForwardData"))
		{
			return false;
		}
		if (freeCameraInputComponent.RightData != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RightData), "RightData"))
		{
			return false;
		}
		if (freeCameraInputComponent.UpData != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UpData), "UpData"))
		{
			return false;
		}
		RotateLookUp = freeCameraInputComponent.RotateLookUp;
		RotateTurn = freeCameraInputComponent.RotateTurn;
		DeltaFov = freeCameraInputComponent.DeltaFov;
		if (freeCameraInputComponent.DragComponent == null)
		{
			DragComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DragComponent), "DragComponent"))
		{
			return false;
		}
		CurrentDragPosition = freeCameraInputComponent.CurrentDragPosition;
		if (freeCameraInputComponent.DragDeltaPos == null)
		{
			DragDeltaPos = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DragDeltaPos), "DragDeltaPos"))
		{
			return false;
		}
		CanCameraInput = freeCameraInputComponent.CanCameraInput;
		PointerDownTime = freeCameraInputComponent.PointerDownTime;
		if (freeCameraInputComponent.ViewportSize != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ViewportSize), "ViewportSize"))
		{
			return false;
		}
		return true;
	}
}
