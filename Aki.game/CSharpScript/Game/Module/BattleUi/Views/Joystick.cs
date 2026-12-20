using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.Input.Enum;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class Joystick : BattleChildView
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

	protected const float JOYSTICK_RADIU = 200f;

	protected const float JOYSTICK_RADIU_SQUARED = 40000f;

	protected const double CHECK_IN_TOUCH_INTERVAL = 500.0;

	protected const float MASK_AREA_MAX_X = 400f;

	protected const float MASK_AREA_MAX_Y = 400f;

	private UUIDraggableComponent? DraggableComponent;

	protected UUISprite? WalkBgItem;

	protected UUISprite? RunBgItem;

	private UUISprite? HandleItem;

	private UUIItem? ContextArea;

	private UUIItem? MaskArea;

	protected readonly Vector2D TempVector2D = Vector2D.Create(0.0, 0.0);

	protected EJoystickType CurrentJoystickType;

	private readonly Vector NormalTargetVector = Vector.Create();

	private readonly Vector PointerPosition = Vector.Create();

	private readonly Vector CenterPosition = Vector.Create(0.0, 0.0, 0.0);

	protected readonly Vector TargetVector = Vector.Create(0.0, 0.0, 0.0);

	private readonly Rotator BgRotator = Rotator.Create();

	protected bool IsDynamicJoystick;

	private float MaskAreaEnableRootX;

	public int JoystickTouchId = -1;

	private bool IsInTouch;

	private TsBasePlayerController PlayerController;

	private bool IsJoystickPressed;

	private int DodgeMinLength = 500;

	private int DodgeJoystickSlideMinTime = 1000;

	private double PressTime;

	private Vector PressPosition = Vector.Create();

	private TimerHandle? DodgeTimerId;

	private double NextCheckInTouchTime;

	private bool EnableMaskArea;

	protected bool JoystickVisible;

	protected float WalkRunRate;

	public override void Initialize(object? param = null)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		base.Initialize(param);
		ParentUiItem = (UUIItem?)((param is UUIItem) ? param : null);
		UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		DraggableComponent = (UUIDraggableComponent?)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		AddEvents();
		WalkBgItem = GetSprite(0);
		RunBgItem = GetSprite(1);
		HandleItem = GetSprite(2);
		ContextArea = GetItem(3);
		MaskArea = GetItem(5);
		PlayerController = Global.CharacterController;
		DodgeMinLength = ConfigCommonParamById.GetIntConfig("DodgeMinLength").Value;
		DodgeJoystickSlideMinTime = ConfigCommonParamById.GetIntConfig("DodgeJoystickSlideMinTime").Value;
		RefreshIsDynamicJoystick();
		MaskAreaEnableRootX = ConfigCommonParamById.GetFloatConfig("MaskAreaEnableRootX").Value;
	}

	public void ShowBattleVisibleChildView()
	{
		SetVisible(EBattleUiVisibleReason.Default, bVisible: true);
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
		RefreshWalkRunRate();
	}

	public void HideBattleVisibleChildView()
	{
		SetVisible(EBattleUiVisibleReason.Default, bVisible: false);
		SetActive(visibility: false);
	}

	public override void Reset()
	{
		PlayerController = null;
		HandleItem = null;
		IsJoystickPressed = false;
		BattleUiModel.Instance.IsPressJoyStick = false;
		if (DodgeTimerId != null && TimerSystem.Instance.Has(DodgeTimerId))
		{
			TimerSystem.Instance.Remove(DodgeTimerId);
			DodgeTimerId = null;
		}
		RemoveEvents();
		base.Reset();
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
		draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnJoystickButtonPressed);
		draggableComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnBgPointerBeginDragCallBack);
		draggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnBgPointerDragCallBack);
		draggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? _) =>
		{
			OnJoystickButtonReleased();
		}));
		draggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? _) =>
		{
			OnJoystickButtonReleased();
		}));
		EventSystem.Instance.Add(EEventName.OnSetJoystickMode, (Delegate)new Action<bool>(OnDynamicChanged));
		EventSystem.Instance.Add(EEventName.OnSetMotorcycleJoystickMode, (Delegate)new Action<bool>(OnDynamicChanged));
		EventSystem.Instance.Add(EEventName.OnJoystickWalkRunRateChanged, (Action)OnWalkRunRateChanged);
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.Joystick, OnJoystickVisibleChanged);
	}

	private void RemoveEvents()
	{
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		((FScriptDelegate)draggableComponent.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerUpCallBack).Unbind();
		EventSystem.Instance.Remove(EEventName.OnSetJoystickMode, (Delegate)new Action<bool>(OnDynamicChanged));
		EventSystem.Instance.Remove(EEventName.OnSetMotorcycleJoystickMode, (Delegate)new Action<bool>(OnDynamicChanged));
		EventSystem.Instance.Remove(EEventName.OnJoystickWalkRunRateChanged, (Action)OnWalkRunRateChanged);
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.Joystick, OnJoystickVisibleChanged);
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
			if (InputDistributeController.Instance.IsAllowFightMoveInput())
			{
				if (BattleUiModel.Instance.IsOpenJoystickLog)
				{
					Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "手指滑动摇杆", new ReadOnlySpan<(string, object)>(("Position", (object)PointerPosition)));
				}
				MoveJoysticksHandle(PointerPosition);
			}
			else
			{
				if (BattleUiModel.Instance.IsOpenJoystickLog)
				{
					Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "手指滑动摇杆时不允许战斗输入,摇杆置回原点", default(ReadOnlySpan<(string, object)>));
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

	private void OnBgPointerBeginDragCallBack(ULGUIPointerEventData eventData)
	{
		if (UpdatePointerPosition(eventData) && IsDynamicJoystick && IsJoystickPressed && InputDistributeController.Instance.IsAllowFightMoveInput())
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "动态摇杆开始拖动立即响应输入", new ReadOnlySpan<(string, object)>(("Position", (object)PointerPosition)));
			}
			MoveJoysticksHandle(PointerPosition);
		}
	}

	private void OnBgPointerDragCallBack(ULGUIPointerEventData eventData)
	{
		UpdatePointerPosition(eventData);
	}

	private bool UpdatePointerPosition(ULGUIPointerEventData eventData)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInTouch)
		{
			return false;
		}
		if (eventData.pointerID != JoystickTouchId)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "JoystickDrag No CurTouchId", new ReadOnlySpan<(string, object)>(("", (object)JoystickTouchId)));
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
			instance.Info((ELogModule)35, (ELogAuthor)10, "JoystickDrag", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	private void OnJoystickButtonPressed(ULGUIPointerEventData eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		JoystickTouchId = eventData.pointerID;
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
		IsJoystickPressed = true;
		BattleUiModel.Instance.IsPressJoyStick = true;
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
		if (IsDynamicJoystick)
		{
			CenterPosition.X = PointerPosition.X;
			CenterPosition.Y = PointerPosition.Y;
			TempVector2D.Set(CenterPosition.X, CenterPosition.Y);
			FVector2D anchorOffset = TempVector2D.ToUeVector2D(false);
			((UUIItem)WalkBgItem).SetAnchorOffset(anchorOffset);
			((UUIItem)RunBgItem).SetAnchorOffset(anchorOffset);
			((UUIItem)HandleItem).SetAnchorOffset(anchorOffset);
		}
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("", JoystickTouchId);
			buffer[1] = ("", PointerPosition);
			instance.Info((ELogModule)35, (ELogAuthor)10, "JoystickPress", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (!PointerPosition.IsZero())
		{
			MoveJoysticksHandle(PointerPosition);
			SaveDodgeStartInfo(PointerPosition);
		}
	}

	private void OnJoystickButtonReleased()
	{
		EndDragJoystick();
	}

	private void MoveJoysticksHandle(Vector touchPosition, bool inTouch = true)
	{
		touchPosition.Subtraction(CenterPosition, TargetVector);
		if (TargetVector.IsNearlyZero(0.0010000000474974513))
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

	protected void SaveDodgeStartInfo(Vector touchPosition)
	{
		PressTime = TimeUtil.Instance.GetServerTimeStamp();
		PressPosition = touchPosition;
	}

	protected void TryDodge(Vector touchPosition)
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		if (serverTimeStamp - PressTime > (double)DodgeJoystickSlideMinTime)
		{
			PressTime = serverTimeStamp;
			return;
		}
		PressTime = serverTimeStamp;
		PressPosition.Subtraction(touchPosition, TargetVector);
		PressPosition = touchPosition;
		if (!(TargetVector.Size() < (double)DodgeMinLength))
		{
			SetInputAxis(TargetVector, inTouch: true);
			InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.闪避, EInputState.Press);
			InputController.Instance.InputAction(CSharpScript.Game.Input.EInputAction.闪避, EInputState.Release);
		}
	}

	private void EndDragJoystick()
	{
		MoveJoysticksHandle(CenterPosition, inTouch: false);
		JoystickTouchId = -1;
		IsInTouch = false;
		IsJoystickPressed = false;
		BattleUiModel.Instance.IsPressJoyStick = false;
		UUIItem? maskArea = MaskArea;
		if (maskArea != null)
		{
			maskArea.SetUIActive(false);
		}
	}

	protected Nullable GetRotatorMoveArrow(Vector targetVector)
	{
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a7: Unknown result type (might be due to invalid IL or missing references)
		double num = targetVector.SizeSquared();
		if (num <= 0.0)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("targetVector", targetVector);
				buffer[1] = ("distanceSquared2D", num);
				instance.Info((ELogModule)35, (ELogAuthor)10, "设置摇杆偏移时，方向向量为0，不会设置角色移动", (ReadOnlySpan<(string, object)>)buffer);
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
		if (IsDynamicJoystick)
		{
			((UUIItem)HandleItem).SetAnchorOffset(TempVector2D.ToUeVector2D(false));
		}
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
			instance2.Info((ELogModule)35, (ELogAuthor)10, "设置摇杆偏移", (ReadOnlySpan<(string, object)>)buffer2);
		}
		return BgRotator.ToUeRotator();
	}

	protected virtual void SetHandleOffset(Vector targetVector)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Nullable rotatorMoveArrow = GetRotatorMoveArrow(targetVector);
		if (rotatorMoveArrow.HasValue)
		{
			UUISprite? walkBgItem = WalkBgItem;
			FRotator value = rotatorMoveArrow.Value;
			((UUIItem)walkBgItem).SetUIRelativeRotation(ref value);
			UUISprite? runBgItem = RunBgItem;
			value = rotatorMoveArrow.Value;
			((UUIItem)runBgItem).SetUIRelativeRotation(ref value);
		}
	}

	protected void SetInputAxis(Vector targetVector, bool inTouch)
	{
		if (!JoystickVisible || !inTouch || targetVector.Equality(Vector.ZeroVectorProxy))
		{
			if (inTouch)
			{
				OnStandInTouch();
			}
			else
			{
				OnStand();
			}
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "[CharacterInput]摇杆移回原位，开始进行调用InputController输入逻辑", default(ReadOnlySpan<(string, object)>));
			}
			InputController.Instance.InputAxis(EInputAxis.MoveRight, 0f);
			InputController.Instance.InputAxis(EInputAxis.MoveForward, 0f);
		}
		else
		{
			SetNormalInputAxis(targetVector);
		}
	}

	protected virtual void SetNormalInputAxis(Vector targetVector)
	{
		TempVector2D.X = targetVector.X / 200.0;
		TempVector2D.Y = targetVector.Y / 200.0;
		if (TempVector2D.SizeSquared() > 1.0)
		{
			TempVector2D.Normalize(9.99999993922529E-09);
		}
		double x = TempVector2D.X;
		double y = TempVector2D.Y;
		if (Math.Max(Math.Abs(x), Math.Abs(y)) > (double)WalkRunRate)
		{
			OnRun();
		}
		else
		{
			OnWalk();
		}
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("resultX", x);
			buffer[1] = ("resultY", y);
			instance.Info((ELogModule)35, (ELogAuthor)10, "[CharacterInput]开始进行调用InputController输入逻辑", (ReadOnlySpan<(string, object)>)buffer);
		}
		InputController.Instance.InputAxis(EInputAxis.MoveRight, (float)x);
		InputController.Instance.InputAxis(EInputAxis.MoveForward, (float)y);
	}

	protected virtual void OnWalk()
	{
		if (CurrentJoystickType != EJoystickType.Walk)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "控制角色行走", default(ReadOnlySpan<(string, object)>));
			}
			((UUIItem)WalkBgItem).SetUIActive(true);
			((UUIItem)RunBgItem).SetUIActive(false);
			CurrentJoystickType = EJoystickType.Walk;
		}
	}

	protected virtual void OnRun()
	{
		if (CurrentJoystickType != EJoystickType.Run)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "控制角色奔跑", default(ReadOnlySpan<(string, object)>));
			}
			((UUIItem)WalkBgItem).SetUIActive(false);
			((UUIItem)RunBgItem).SetUIActive(true);
			CurrentJoystickType = EJoystickType.Run;
		}
	}

	protected virtual void OnStand()
	{
		if (CurrentJoystickType != EJoystickType.Stand)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "松开摇杆时控制角色站立", default(ReadOnlySpan<(string, object)>));
			}
			((UUIItem)HandleItem).SetUIActive(!IsDynamicJoystick);
			if (CurrentJoystickType != EJoystickType.StandInTouch)
			{
				((UUIItem)WalkBgItem).SetUIActive(false);
				((UUIItem)RunBgItem).SetUIActive(false);
			}
			CurrentJoystickType = EJoystickType.Stand;
		}
	}

	protected virtual void OnStandInTouch()
	{
		if (CurrentJoystickType != EJoystickType.StandInTouch)
		{
			if (BattleUiModel.Instance.IsOpenJoystickLog)
			{
				Log.Instance.Info((ELogModule)35, (ELogAuthor)10, "按下摇杆时控制角色站立", default(ReadOnlySpan<(string, object)>));
			}
			((UUIItem)HandleItem).SetUIActive(true);
			if (CurrentJoystickType != EJoystickType.Stand)
			{
				((UUIItem)WalkBgItem).SetUIActive(false);
				((UUIItem)RunBgItem).SetUIActive(false);
			}
			CurrentJoystickType = EJoystickType.StandInTouch;
		}
	}

	public virtual void OnDynamicChanged(bool isDynamic)
	{
		RefreshIsDynamicJoystick(bResetStaticJoystick: true);
	}

	private void RefreshIsDynamicJoystick(bool bResetStaticJoystick = false)
	{
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		BattleUiMotorcycleData motorcycleData = BattleUiModel.Instance.MotorcycleData;
		bool flag = false;
		flag = ((!motorcycleData.IsDriving || !motorcycleData.GetIsRoundJoystick()) ? BattleUiModel.Instance.GetIsDynamicJoystick() : motorcycleData.GetIsDynamicJoystick());
		if (IsDynamicJoystick != flag)
		{
			IsDynamicJoystick = flag;
			if (JoystickTouchId >= 0)
			{
				EndDragJoystick();
			}
			if (bResetStaticJoystick && !IsDynamicJoystick)
			{
				CenterPosition.Set(0.0, 0.0, 0.0);
				TempVector2D.Set(CenterPosition.X, CenterPosition.Y);
				FVector2D anchorOffset = TempVector2D.ToUeVector2D(false);
				((UUIItem)WalkBgItem).SetAnchorOffset(anchorOffset);
				((UUIItem)RunBgItem).SetAnchorOffset(anchorOffset);
				((UUIItem)HandleItem).SetAnchorOffset(anchorOffset);
			}
		}
	}

	protected virtual void OnWalkRunRateChanged()
	{
		RefreshWalkRunRate();
	}

	private void RefreshWalkRunRate()
	{
		WalkRunRate = BattleUiModel.Instance.JoystickData.GetWalkRunRate();
	}

	private void OnJoystickVisibleChanged()
	{
		UpdateJoystickVisible();
	}

	protected virtual void UpdateJoystickVisible()
	{
		JoystickVisible = BattleUiModel.Instance.ChildViewData?.GetChildVisible(EBattleUiChild.Joystick) ?? false;
		UUIItem? contextArea = ContextArea;
		if (contextArea != null)
		{
			contextArea.SetUIActive(JoystickVisible);
		}
	}

	public virtual void SetVisible(EBattleUiVisibleReason visibleReason, bool bVisible)
	{
		BattleUiModel.Instance.ChildViewData.SetChildVisible(visibleReason, EBattleUiChild.Joystick, bVisible);
	}

	public void SetEnable(bool bEnable)
	{
		SetActive(bEnable);
		if (bEnable)
		{
			RefreshIsDynamicJoystick(bResetStaticJoystick: true);
		}
	}

	public void SetForbidMove(bool isForbidMove)
	{
	}

	protected void RefreshContextAreaVisible(bool bVisible)
	{
		UUIItem? contextArea = ContextArea;
		if (contextArea != null)
		{
			contextArea.SetUIActive(bVisible);
		}
	}
}
