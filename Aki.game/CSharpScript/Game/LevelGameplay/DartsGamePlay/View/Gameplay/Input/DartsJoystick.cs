using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Input;

public sealed class DartsJoystick : UiPanelBase
{
	private enum EComponent
	{
		WalkBackground,
		RunBackground,
		Handle,
		ContextArea,
		ClickArea,
		MaskArea
	}

	private const float JOYSTICK_RADIUS = 200f;

	private const float JOYSTICK_RADIUS_SQUARED = 40000f;

	private const double CHECK_IN_TOUCH_INTERVAL = 500.0;

	private readonly Vector2D TempVector2D = Vector2D.Create(0.0, 0.0);

	private readonly Vector NormalTargetVector = Vector.Create();

	private readonly Vector PointerPosition = Vector.Create();

	private readonly Vector CenterPosition = Vector.Create(0.0, 0.0, 0.0);

	private readonly Vector TargetVector = Vector.Create(0.0, 0.0, 0.0);

	private readonly Rotator BackgroundRotator = Rotator.Create();

	private UUIDraggableComponent? DraggableComponent;

	private UUISprite? RunBackground;

	private TsBasePlayerController? PlayerController;

	private Action<float, float>? OnAxisInput;

	private int JoystickTouchId = -1;

	private bool IsInTouch;

	private bool IsJoystickPressed;

	private double NextCheckInTouchTime;

	public void RegisterOnAxisInput(Action<float, float> onAxisInput)
	{
		OnAxisInput = onAxisInput;
	}

	public void SetVisible(bool visible)
	{
		if (visible)
		{
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetUIActive(true);
			}
			SetActive(visibility: true);
			return;
		}
		ReleaseInput();
		UUIItem? rootItem2 = RootItem;
		if (rootItem2 != null)
		{
			rootItem2.SetUIActive(false);
		}
		SetActive(visibility: false);
	}

	public void Tick()
	{
		if (JoystickTouchId >= 0)
		{
			CheckInTouch();
			if (!IsInTouch)
			{
				ReleaseInput();
			}
			else if (IsJoystickPressed)
			{
				MoveJoystickHandle(PointerPosition);
			}
		}
	}

	public void ReleaseInput()
	{
		MoveJoystickHandle(CenterPosition, inTouch: false);
		JoystickTouchId = -1;
		IsInTouch = false;
		IsJoystickPressed = false;
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass())) : null);
		DraggableComponent = (UUIDraggableComponent?)(object)((obj is UUIDraggableComponent) ? obj : null);
		RunBackground = GetSprite(1);
		PlayerController = Global.CharacterController;
		AddEvents();
	}

	protected override void OnBeforeDestroy()
	{
		ReleaseInput();
		RemoveEvents();
		OnAxisInput = null;
		PlayerController = null;
		DraggableComponent = null;
		RunBackground = null;
	}

	private void AddEvents()
	{
		UUIDraggableComponent draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnJoystickPressed);
			draggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnJoystickDragged);
			draggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnJoystickReleased);
			draggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnJoystickReleased);
		}
	}

	private void RemoveEvents()
	{
		UUIDraggableComponent draggableComponent = DraggableComponent;
		if (draggableComponent != null)
		{
			((FScriptDelegate)draggableComponent.OnPointerDownCallBack).Unbind();
			((FScriptDelegate)draggableComponent.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)draggableComponent.OnPointerEndDragCallBack).Unbind();
			((FScriptDelegate)draggableComponent.OnPointerUpCallBack).Unbind();
		}
	}

	private void CheckInTouch()
	{
		if (!(Time.Instance.Now < NextCheckInTouchTime))
		{
			NextCheckInTouchTime = Time.Instance.Now + 500.0;
			IsInTouch = PlayerController?.IsInTouch(JoystickTouchId) ?? false;
		}
	}

	private void OnJoystickPressed(ULGUIPointerEventData eventData)
	{
		JoystickTouchId = eventData.pointerID;
		UpdatePointerPosition(eventData);
		IsJoystickPressed = true;
		IsInTouch = true;
		MoveJoystickHandle(PointerPosition);
	}

	private void OnJoystickDragged(ULGUIPointerEventData eventData)
	{
		if (IsInTouch && eventData.pointerID == JoystickTouchId)
		{
			UpdatePointerPosition(eventData);
		}
	}

	private void OnJoystickReleased(ULGUIPointerEventData? eventData)
	{
		ReleaseInput();
	}

	private void UpdatePointerPosition(ULGUIPointerEventData eventData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
	}

	private void MoveJoystickHandle(Vector touchPosition, bool inTouch = true)
	{
		touchPosition.Subtraction(CenterPosition, TargetVector);
		if (TargetVector.IsNearlyZero(0.001))
		{
			TargetVector.Reset();
		}
		SetHandleOffset(TargetVector);
		SetInputAxis(TargetVector, inTouch);
	}

	private void SetHandleOffset(Vector targetVector)
	{
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		if (!(targetVector.SizeSquared() <= 0.0))
		{
			NormalTargetVector.DeepCopy(targetVector);
			NormalTargetVector.Normalize(9.99999993922529E-09);
			if (NormalTargetVector.Y > 0.0)
			{
				BackgroundRotator.Yaw = (float)Math.Atan((0.0 - NormalTargetVector.X) / NormalTargetVector.Y) * 57.29578f;
			}
			else if (NormalTargetVector.Y < 0.0)
			{
				BackgroundRotator.Yaw = (float)Math.Atan((0.0 - NormalTargetVector.X) / NormalTargetVector.Y) * 57.29578f + 180f;
			}
			else
			{
				BackgroundRotator.Yaw = ((NormalTargetVector.X > 0.0) ? (-90) : 90);
			}
			UUISprite? runBackground = RunBackground;
			if (runBackground != null)
			{
				FRotator val = BackgroundRotator.ToUeRotator();
				((UUIItem)runBackground).SetUIRelativeRotation(ref val);
			}
		}
	}

	private void SetInputAxis(Vector targetVector, bool inTouch)
	{
		if (!inTouch || targetVector.SizeSquared() <= 0.0)
		{
			UUISprite? runBackground = RunBackground;
			if (runBackground != null)
			{
				((UUIItem)runBackground).SetUIActive(false);
			}
			OnAxisInput?.Invoke(0f, 0f);
			return;
		}
		TempVector2D.X = targetVector.X / 200.0;
		TempVector2D.Y = targetVector.Y / 200.0;
		if (targetVector.SizeSquared() > 40000.0)
		{
			TempVector2D.Normalize(9.99999993922529E-09);
		}
		UUISprite? runBackground2 = RunBackground;
		if (runBackground2 != null)
		{
			((UUIItem)runBackground2).SetUIActive(true);
		}
		OnAxisInput?.Invoke((float)TempVector2D.X, (float)TempVector2D.Y);
	}
}
