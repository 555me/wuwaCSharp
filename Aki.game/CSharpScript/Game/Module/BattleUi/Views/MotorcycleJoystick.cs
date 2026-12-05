using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Input;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class MotorcycleJoystick : UiPanelBase
{
	public enum EJoystickType
	{
		Mid,
		Left,
		Right
	}

	private enum EChildType
	{
		ArrowItem,
		ArrowBgItem,
		ContextArea,
		ClickArea,
		MaskArea,
		AniTurnRight,
		AniRightBack,
		AniTurnLeft,
		AniLeftBack,
		AniNormalToPress,
		AniPressToNormal
	}

	private const double CHECK_IN_TOUCH_INTERVAL = 500.0;

	private const int MASK_AREA_MAX_X = 400;

	private const int MASK_AREA_MAX_Y = 400;

	private const int YAW_MAX = 30;

	private LevelSequencePlayer? LevelSequencePlayer;

	private readonly BattleUiTweenAnimPlayer TweenAnimPlayer = new BattleUiTweenAnimPlayer();

	private UUIDraggableComponent? DraggableComponent;

	private UUIItem? ContextArea;

	private UUIItem? MaskArea;

	private EJoystickType CurrentJoystickType;

	private readonly Vector PointerPosition = Vector.Create();

	private readonly Vector CenterPosition = Vector.Create(0.0, 0.0, 0.0);

	protected readonly Vector TargetVector = Vector.Create(0.0, 0.0, 0.0);

	protected bool IsDynamicJoystick;

	private float MaskAreaEnableRootX;

	private float MidRate = 0.5f;

	private float JoystickRadius = 200f;

	public int JoystickTouchId = -1;

	private bool IsInTouch;

	private TsBasePlayerController? PlayerController;

	private bool IsJoystickPressed;

	private double NextCheckInTouchTime;

	private bool EnableMaskArea;

	protected bool JoystickVisible;

	private int LastTweenAnim;

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		object? openParam = OpenParam;
		ParentUiItem = (UUIItem?)((openParam is UUIItem) ? openParam : null);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TweenAnimPlayer.InitTweenAnim(5, GetItem(5));
		TweenAnimPlayer.InitTweenAnim(6, GetItem(6));
		TweenAnimPlayer.InitTweenAnim(7, GetItem(7));
		TweenAnimPlayer.InitTweenAnim(8, GetItem(8));
		TweenAnimPlayer.InitTweenAnim(9, GetItem(9));
		TweenAnimPlayer.InitTweenAnim(10, GetItem(10));
		UActorComponent componentByClass = GetRootActor().GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIDraggableComponent.StaticClass()));
		DraggableComponent = (UUIDraggableComponent?)(object)((componentByClass is UUIDraggableComponent) ? componentByClass : null);
		AddEvents();
		ContextArea = GetItem(2);
		MaskArea = GetItem(4);
		PlayerController = Global.CharacterController;
		IsDynamicJoystick = BattleUiModel.Instance.MotorcycleData.GetIsDynamicJoystick();
		MaskAreaEnableRootX = ConfigCommonParamById.GetFloatConfig("MaskAreaEnableRootX").Value;
		MidRate = ConfigCommonParamById.GetFloatConfig("MotorcycleJoystickMidRate").Value;
		JoystickRadius = ConfigCommonParamById.GetFloatConfig("MotorcycleJoystickRadius").Value;
		UpdateJoystickVisible();
		RefreshJoystickAlpha();
	}

	protected override void OnAfterShow()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Start");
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

	protected override void OnBeforeHide()
	{
		LevelSequencePlayer?.PlayLevelSequenceByName("Close");
	}

	protected override void OnBeforeDestroy()
	{
		PlayerController = null;
		IsJoystickPressed = false;
		BattleUiModel.Instance.MotorcycleData.IsPressJoyStick = false;
		RemoveEvents();
	}

	private void AddEvents()
	{
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		draggableComponent.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnJoystickButtonPressed(eventData);
		}));
		draggableComponent.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnBgPointerBeginDragCallBack(eventData);
		}));
		draggableComponent.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? eventData) =>
		{
			OnBgPointerDragCallBack(eventData);
		}));
		draggableComponent.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? _) =>
		{
			OnJoystickButtonReleased();
		}));
		draggableComponent.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)((ULGUIPointerEventData? _) =>
		{
			OnJoystickButtonReleased();
		}));
		EventSystem.Instance.Add(EEventName.OnSetMotorcycleJoystickMode, (Delegate)new Action<bool>(OnDynamicChanged));
		BattleUiModel.Instance.ChildViewData.AddCallback(EBattleUiChild.MotorcycleMobileJoystick, OnJoystickVisibleChanged);
	}

	private void RemoveEvents()
	{
		UUIDraggableComponent? draggableComponent = DraggableComponent;
		((FScriptDelegate)draggableComponent.OnPointerDownCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerBeginDragCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerDragCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerEndDragCallBack).Unbind();
		((FScriptDelegate)draggableComponent.OnPointerUpCallBack).Unbind();
		EventSystem.Instance.Remove(EEventName.OnSetMotorcycleJoystickMode, (Delegate)new Action<bool>(OnDynamicChanged));
		BattleUiModel.Instance.ChildViewData.RemoveCallback(EBattleUiChild.MotorcycleMobileJoystick, OnJoystickVisibleChanged);
	}

	public void Tick(double delta)
	{
		if (JoystickTouchId < 0)
		{
			return;
		}
		CheckInTouch();
		if (!IsInTouch)
		{
			EndDragJoystick();
			return;
		}
		if (!BattleUiModel.Instance.MotorcycleData.IsDriving)
		{
			EndDragJoystick();
		}
		if (IsJoystickPressed)
		{
			if (InputDistributeController.Instance.IsAllowFightMoveInput())
			{
				MoveJoysticksHandle(PointerPosition);
			}
			else
			{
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
			Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "[摩托车]动态摇杆开始拖动立即响应输入", new ReadOnlySpan<(string, object)>(("Position", (object)PointerPosition)));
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
				Log.Instance.Info((ELogModule)35, (ELogAuthor)17, "JoystickDrag No CurTouchId", new ReadOnlySpan<(string, object)>(("", (object)JoystickTouchId)));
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
			instance.Info((ELogModule)35, (ELogAuthor)17, "JoystickDrag", (ReadOnlySpan<(string, object)>)buffer);
		}
		return true;
	}

	private void OnJoystickButtonPressed(ULGUIPointerEventData eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		JoystickTouchId = eventData.pointerID;
		FVector localPointInPlane = eventData.GetLocalPointInPlane();
		PointerPosition.X = localPointInPlane.X;
		PointerPosition.Y = localPointInPlane.Y;
		IsJoystickPressed = true;
		RefreshJoystickAlpha();
		BattleUiModel.Instance.MotorcycleData.IsPressJoyStick = true;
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
			ContextArea.SetAnchorOffset(new FVector2D((float)CenterPosition.X, (float)CenterPosition.Y));
		}
		TweenAnimPlayer.PlayTweenAnim(9);
		if (BattleUiModel.Instance.IsOpenJoystickLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("", JoystickTouchId);
			buffer[1] = ("", PointerPosition);
			instance.Info((ELogModule)35, (ELogAuthor)17, "JoystickPress", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (!PointerPosition.IsZero())
		{
			MoveJoysticksHandle(PointerPosition);
		}
	}

	private void OnJoystickButtonReleased()
	{
		EndDragJoystick();
		TweenAnimPlayer.PlayTweenAnim(10);
	}

	private void MoveJoysticksHandle(Vector touchPosition, bool inTouch = true)
	{
		touchPosition.Subtraction(CenterPosition, TargetVector);
		if (TargetVector.IsNearlyZero(0.001))
		{
			TargetVector.Reset();
		}
		SetInputAxis(TargetVector, inTouch);
	}

	private void UpdateMaskItemPosition()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (EnableMaskArea)
		{
			MaskArea.SetAnchorOffset(new FVector2D(Math.Min((float)PointerPosition.X, 400f), Math.Min((float)PointerPosition.Y, 400f)));
		}
	}

	private void EndDragJoystick()
	{
		MoveJoysticksHandle(CenterPosition, inTouch: false);
		JoystickTouchId = -1;
		IsInTouch = false;
		IsJoystickPressed = false;
		RefreshJoystickAlpha();
		BattleUiModel.Instance.MotorcycleData.IsPressJoyStick = false;
		UUIItem? maskArea = MaskArea;
		if (maskArea != null)
		{
			maskArea.SetUIActive(false);
		}
	}

	protected void SetInputAxis(Vector targetVector, bool inTouch)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		FRotator val;
		if (!JoystickVisible || !inTouch || targetVector.Equality(Vector.ZeroVectorProxy))
		{
			SetJoystickType(EJoystickType.Mid);
			UUIItem? item = GetItem(0);
			val = new FRotator();
			item.SetUIRelativeRotation(ref val);
			InputController.Instance.InputAxis(EInputAxis.MoveRight, 0f);
			return;
		}
		float num = (float)targetVector.X / JoystickRadius;
		if (num > 1f)
		{
			num = 1f;
		}
		else if (num < -1f)
		{
			num = -1f;
		}
		float yaw;
		if (num >= MidRate)
		{
			SetJoystickType(EJoystickType.Right);
			yaw = (num - MidRate) * -30f;
		}
		else if (num <= 0f - MidRate)
		{
			SetJoystickType(EJoystickType.Left);
			yaw = (0f - MidRate - num) * 30f;
		}
		else
		{
			SetJoystickType(EJoystickType.Mid);
			yaw = 0f;
		}
		UUIItem? item2 = GetItem(0);
		val = new FRotator
		{
			Yaw = yaw
		};
		item2.SetUIRelativeRotation(ref val);
		InputController.Instance.InputAxis(EInputAxis.MoveRight, num);
	}

	private void SetJoystickType(EJoystickType type)
	{
		if (CurrentJoystickType == type)
		{
			return;
		}
		EJoystickType currentJoystickType = CurrentJoystickType;
		CurrentJoystickType = type;
		if (CurrentJoystickType == EJoystickType.Left)
		{
			PlayTweenAnimAndStopPre(7);
			return;
		}
		if (CurrentJoystickType == EJoystickType.Right)
		{
			PlayTweenAnimAndStopPre(5);
			return;
		}
		switch (currentJoystickType)
		{
		case EJoystickType.Left:
			PlayTweenAnimAndStopPre(8);
			break;
		case EJoystickType.Right:
			PlayTweenAnimAndStopPre(6);
			break;
		}
	}

	private void PlayTweenAnimAndStopPre(int componentType)
	{
		if (LastTweenAnim > 0)
		{
			TweenAnimPlayer.StopTweenAnim(LastTweenAnim);
		}
		LastTweenAnim = componentType;
		TweenAnimPlayer.PlayTweenAnim(componentType);
	}

	public void OnDynamicChanged(bool isDynamic)
	{
		IsDynamicJoystick = isDynamic;
		if (!IsDynamicJoystick)
		{
			CenterPosition.Set(0.0, 0.0, 0.0);
		}
		RefreshJoystickAlpha();
	}

	private void RefreshJoystickAlpha()
	{
		if (IsJoystickPressed)
		{
			RootItem.SetAlpha(1f);
		}
		else if (IsDynamicJoystick)
		{
			RootItem.SetAlpha(0f);
		}
		else
		{
			RootItem.SetAlpha(0.5f);
		}
	}

	private void OnJoystickVisibleChanged()
	{
		UpdateJoystickVisible();
	}

	protected void UpdateJoystickVisible()
	{
		JoystickVisible = BattleUiModel.Instance.ChildViewData?.GetChildVisible(EBattleUiChild.MotorcycleMobileJoystick) ?? false;
		UUIItem? contextArea = ContextArea;
		if (contextArea != null)
		{
			contextArea.SetUIActive(JoystickVisible);
		}
	}

	public void SetEnable(bool bEnable)
	{
		SetActive(bEnable);
	}
}
