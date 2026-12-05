using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineJoystick : UiPanelBase
{
	private enum EChildType
	{
		WalkBgItem,
		RunBgItem,
		HandleItem,
		ContextArea,
		ClickArea,
		MaskArea
	}

	private const float JOYSTICK_RADIU = 200f;

	private const float JOYSTICK_RADIU_SQUARED = 40000f;

	private const double CHECK_IN_TOUCH_INTERVAL = 500.0;

	private const float MASK_AREA_MAX_X = 400f;

	private const float MASK_AREA_MAX_Y = 400f;

	private UUIDraggableComponent? DraggableComponent;

	protected UUISprite? RunBgItem;

	private UUIItem? MaskArea;

	private readonly Vector2D TempVector2D = Vector2D.Create(0.0, 0.0);

	private readonly Vector NormalTargetVector = Vector.Create();

	private readonly Vector PointerPosition = Vector.Create();

	private readonly Vector CenterPosition = Vector.Create(0.0, 0.0, 0.0);

	protected readonly Vector TargetVector = Vector.Create(0.0, 0.0, 0.0);

	private readonly Rotator BgRotator = Rotator.Create();

	private readonly float MaskAreaEnableRootX;

	public int JoystickTouchId = -1;

	private bool IsInTouch;

	private TsBasePlayerController? PlayerController;

	private bool IsJoystickPressed;

	private double NextCheckInTouchTime;

	private bool EnableMaskArea;

	private Action<string, float>? OnAxisInput;

	public void RegisterOnAxisInput(Action<string, float> onAxisInput)
	{
		OnAxisInput = onAxisInput;
	}

	protected override void OnBeforeShow()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ParentUiItem = Parent?.GetRootItem();
		UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		DraggableComponent = (UUIDraggableComponent?)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		AddEvents();
		RunBgItem = GetSprite(1);
		MaskArea = GetItem(5);
		PlayerController = Global.CharacterController;
	}

	public void ShowBattleVisibleChildView()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		SetActive(visibility: true);
		if (RootItem != null && ParentUiItem != null && MaskAreaEnableRootX > 0f)
		{
			float width = ParentUiItem.GetWidth();
			float anchorOffsetX = RootItem.GetAnchorOffsetX();
			EnableMaskArea = width > 0f && anchorOffsetX / width < MaskAreaEnableRootX;
		}
		else
		{
			EnableMaskArea = false;
		}
		if (!EnableMaskArea)
		{
			UUIItem? maskArea = MaskArea;
			if (maskArea != null)
			{
				maskArea.SetUIActive(false);
			}
		}
	}

	public void HideBattleVisibleChildView()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		SetActive(visibility: false);
	}

	public void Reset()
	{
		PlayerController = null;
		IsJoystickPressed = false;
		RemoveEvents();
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

	private void AddEvents()
	{
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnJoystickButtonPressed(eventData);
		}));
		draggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnBgPointerDragCallBack(eventData);
		}));
		draggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnJoystickButtonReleased();
		}));
		draggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnJoystickButtonReleased();
		}));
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

	public void Tick(float delta)
	{
		if (JoystickTouchId < 0)
		{
			return;
		}
		CheckInTouch();
		if (!IsInTouch)
		{
			EndDragJoystick();
		}
		else
		{
			if (!IsJoystickPressed)
			{
				return;
			}
			if (DollGrabMachineController.Instance.IsAllowMoveInput())
			{
				if (BattleUiModel.Instance.IsOpenJoystickLog)
				{
					Log.Instance.Info((ELogModule)338, (ELogAuthor)94, "手指滑动摇杆", new ReadOnlySpan<(string, object)>(("Position", (object)PointerPosition)));
				}
				MoveJoysticksHandle(PointerPosition);
			}
			else
			{
				if (BattleUiModel.Instance.IsOpenJoystickLog)
				{
					Log.Instance.Info((ELogModule)338, (ELogAuthor)94, "手指滑动摇杆时不允许输入,摇杆置回原点", default(ReadOnlySpan<(string, object)>));
				}
				MoveJoysticksHandle(CenterPosition);
			}
		}
	}

	private void CheckInTouch()
	{
		if (!(Time.Instance.Now < NextCheckInTouchTime))
		{
			NextCheckInTouchTime = Time.Instance.Now + 500.0;
			IsInTouch = PlayerController.IsInTouch(JoystickTouchId);
		}
	}

	private void OnJoystickButtonPressed(ULGUIPointerEventData eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		JoystickTouchId = eventData.pointerID;
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
		IsJoystickPressed = true;
		IsInTouch = true;
		if (EnableMaskArea)
		{
			UpdateMaskItemPosition();
			UUIItem? maskArea = MaskArea;
			if (maskArea != null)
			{
				maskArea.SetUIActive(true);
			}
		}
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("", JoystickTouchId);
			buffer[1] = ("", PointerPosition);
			instance.Info((ELogModule)338, (ELogAuthor)94, "JoystickPress", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (!PointerPosition.IsZero())
		{
			MoveJoysticksHandle(PointerPosition);
		}
	}

	private void OnBgPointerDragCallBack(ULGUIPointerEventData eventData)
	{
		UpdatePointerPosition(eventData);
	}

	private void OnJoystickButtonReleased()
	{
		EndDragJoystick();
	}

	private bool UpdatePointerPosition(ULGUIPointerEventData eventData)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInTouch)
		{
			return false;
		}
		if (eventData.pointerID != JoystickTouchId)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)338, (ELogAuthor)94, "JoystickDrag No CurTouchId", new ReadOnlySpan<(string, object)>(("", (object)JoystickTouchId)));
			}
			return false;
		}
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
		UpdateMaskItemPosition();
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("", JoystickTouchId);
			buffer[1] = ("", PointerPosition);
			instance.Info((ELogModule)338, (ELogAuthor)94, "JoystickDrag", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	private void MoveJoysticksHandle(Vector touchPosition, bool inTouch = true)
	{
		touchPosition.Subtraction(CenterPosition, TargetVector);
		if (TargetVector.IsNearlyZero(0.001))
		{
			TargetVector.Reset();
		}
		SetHandleOffset(TargetVector);
		SetInputAxis(TargetVector, inTouch);
	}

	private void UpdateMaskItemPosition()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (EnableMaskArea)
		{
			TempVector2D.Set(Math.Min(PointerPosition.X, 400.0), Math.Min(PointerPosition.Y, 400.0));
			FVector2D anchorOffset = TempVector2D.ToUeVector2D(false);
			MaskArea.SetAnchorOffset(anchorOffset);
		}
	}

	private void EndDragJoystick()
	{
		MoveJoysticksHandle(CenterPosition, inTouch: false);
		JoystickTouchId = -1;
		IsInTouch = false;
		IsJoystickPressed = false;
		UUIItem? maskArea = MaskArea;
		if (maskArea != null)
		{
			maskArea.SetUIActive(false);
		}
	}

	protected Nullable GetRotatorMoveArrow(Vector targetVector)
	{
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		double num = targetVector.SizeSquared();
		if (num <= 0.0)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("targetVector", targetVector);
				buffer[1] = ("distanceSquared2D", num);
				instance.Info((ELogModule)338, (ELogAuthor)94, "设置摇杆偏移时，方向向量为0，不会设置移动", (ReadOnlySpan<(string, object)>)buffer);
			}
			return null;
		}
		NormalTargetVector.DeepCopy(targetVector);
		NormalTargetVector.Normalize(9.99999993922529E-09);
		double num2 = NormalTargetVector.X * 200.0;
		double num3 = NormalTargetVector.Y * 200.0;
		if (num < 40000.0)
		{
			num2 = targetVector.X;
			num3 = targetVector.Y;
		}
		num2 += CenterPosition.X;
		num3 += CenterPosition.Y;
		TempVector2D.Set(num2, num3);
		if (NormalTargetVector.Y > 0.0)
		{
			BgRotator.Yaw = (float)Math.Atan((0.0 - NormalTargetVector.X) / NormalTargetVector.Y) * 57.29578f;
		}
		else if (NormalTargetVector.Y < 0.0)
		{
			BgRotator.Yaw = (float)Math.Atan((0.0 - NormalTargetVector.X) / NormalTargetVector.Y) * 57.29578f + 180f;
		}
		else if (NormalTargetVector.X > 0.0)
		{
			BgRotator.Yaw = -90f;
		}
		else
		{
			BgRotator.Yaw = 90f;
		}
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("targetVector", targetVector);
			buffer2[1] = ("normalTargetVector", NormalTargetVector);
			buffer2[2] = ("resultOffsetX", num2);
			buffer2[3] = ("resultOffsetY", num3);
			instance2.Info((ELogModule)338, (ELogAuthor)94, "设置摇杆偏移", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return BgRotator.ToUeRotator();
	}

	protected void SetHandleOffset(Vector targetVector)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rotatorMoveArrow = GetRotatorMoveArrow(targetVector);
		if (rotatorMoveArrow.HasValue)
		{
			UUISprite? runBgItem = RunBgItem;
			FRotator value = rotatorMoveArrow.Value;
			((UUIItem)runBgItem).SetUIRelativeRotation(ref value);
		}
	}

	protected void SetInputAxis(Vector targetVector, bool inTouch)
	{
		if (!inTouch || targetVector.Equality(Vector.ZeroVectorProxy))
		{
			OnAxisInput?.Invoke("UiMoveForward", 0f);
			OnAxisInput?.Invoke("UiMoveRight", 0f);
			((UUIItem)RunBgItem).SetUIActive(false);
		}
		else
		{
			SetNormalInputAxis(targetVector);
		}
	}

	protected void SetNormalInputAxis(Vector targetVector)
	{
		TempVector2D.X = targetVector.X / 200.0;
		TempVector2D.Y = targetVector.Y / 200.0;
		if (TempVector2D.SizeSquared() > 1.0)
		{
			TempVector2D.Normalize(9.99999993922529E-09);
		}
		double x = TempVector2D.X;
		double y = TempVector2D.Y;
		((UUIItem)RunBgItem).SetUIActive(true);
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("resultX", x);
			buffer[1] = ("resultY", y);
			instance.Info((ELogModule)338, (ELogAuthor)94, "[CharacterInput]开始进行调用InputController输入逻辑", (ReadOnlySpan<(string, object)>)buffer);
		}
		OnAxisInput?.Invoke("UiMoveRight", (float)x);
		OnAxisInput?.Invoke("UiMoveForward", (float)y);
	}
}
