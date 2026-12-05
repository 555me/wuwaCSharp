using System;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.UiNavigation;

public class GamepadControlMouse
{
	private const int MOVE_SPEED_INTERVAL = 20;

	private const float TWEEN_TIME = 0.3f;

	private const int BASE_FPS = 60;

	private Vector2D? InternalTempVector2D;

	private readonly ULGUIPointerEventData? EventData;

	private readonly ULGUICanvasScaler? Canvas;

	private readonly UUIItem? GamepadItem;

	private readonly float HalfWidth;

	private readonly float HalfHeight;

	private readonly float ViewPortWidth;

	private readonly float ViewPortHeight;

	private float GamepadMoveForwardValue;

	private float GamepadMoveRightValue;

	private bool IsStopMoved;

	private bool IsAddEvent;

	private readonly UiNavigationViewHandle ViewHandle;

	private readonly LevelSequencePlayer SequencePlayer;

	private readonly float CanvasScaleFactor = 1f;

	protected TsUiNavigationBehaviorListener? AdsorbedListener;

	protected TsUiNavigationBehaviorListener? HitListener;

	protected TsUiNavigationBehaviorListener? GuideUiListener;

	protected bool IsDragging;

	protected Vector2D ViewportPosition = new Vector2D();

	protected bool LockUseDrag;

	private readonly Vector2D TempListenerPosition = new Vector2D();

	private ULTweener? PosTweener;

	private readonly FLTweenVector2SetterDynamic Delegate;

	private readonly Vector2D TempTweenPosition = new Vector2D();

	private Vector2D TempVector2D
	{
		get
		{
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Expected Obj, but got Unknown
			if (InternalTempVector2D == null)
			{
				FVector pointerPosition = EventData.pointerPosition;
				InternalTempVector2D = new Vector2D((double)pointerPosition.X, (double)pointerPosition.Y);
			}
			return InternalTempVector2D;
		}
	}

	private bool IsGamepadMoving
	{
		get
		{
			if (GamepadMoveForwardValue == 0f)
			{
				return GamepadMoveRightValue != 0f;
			}
			return true;
		}
	}

	public GamepadControlMouse(UUIItem gamepadItem, UiNavigationViewHandle viewHandle)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected Obj, but got Unknown
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Expected Obj, but got Unknown
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		GamepadItem = gamepadItem;
		GamepadItem.SetAlpha((float)(Info.Instance.IsInGamepad() ? 1 : 0));
		SequencePlayer = new LevelSequencePlayer(gamepadItem);
		ViewHandle = viewHandle;
		EventData = LguiEventSystemManager.Instance.GetPointerEventData(0);
		Canvas = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		CanvasScaleFactor = Canvas.Canvas.GetCanvasScale();
		HalfWidth = UiLayer.Instance.UiRootItem.GetWidth() / 2f;
		HalfHeight = UiLayer.Instance.UiRootItem.GetHeight() / 2f;
		FIntPoint viewportSize = UiLayer.Instance.UiRootItem.GetRenderCanvas().GetViewportSize();
		ViewPortWidth = viewportSize.X;
		ViewPortHeight = viewportSize.Y;
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenUpdate));
	}

	private Vector2D GetTempVectorInLgui()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Expected Obj, but got Unknown
		if (Canvas == null)
		{
			return TempVector2D;
		}
		FVector2D val = ConvertViewportToLguiCanvas(TempVector2D.X, TempVector2D.Y);
		return new Vector2D((double)(val.X - HalfWidth), (double)(val.Y - HalfHeight));
	}

	private FVector2D ConvertViewportToLguiCanvas(double viewportX, double viewportY)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		float num = ((viewportSize.X > ViewPortWidth) ? ((viewportSize.X - ViewPortWidth) / 2f) : 0f);
		float num2 = ((viewportSize.Y > ViewPortHeight) ? ((viewportSize.Y - ViewPortHeight) / 2f) : 0f);
		ULGUICanvasScaler? canvas = Canvas;
		FVector2D val = new FVector2D((float)(viewportX - (double)num), (float)(viewportY - (double)num2));
		return canvas.ConvertPositionFromViewportToLGUICanvas(ref val);
	}

	private void SetGamepadOffset()
	{
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		Vector2D tempVectorInLgui = GetTempVectorInLgui();
		double num = 0.0;
		double num2 = 0.0;
		if (tempVectorInLgui.X > (double)HalfWidth)
		{
			num = tempVectorInLgui.X - (double)HalfWidth;
			tempVectorInLgui.X = HalfWidth;
			TempVector2D.X = MathUtils.Instance.Clamp(TempVector2D.X - (double)GamepadMoveRightValue, 0.0, (double)ViewPortWidth);
		}
		else if (tempVectorInLgui.X < (double)(0f - HalfWidth))
		{
			num = tempVectorInLgui.X + (double)HalfWidth;
			tempVectorInLgui.X = 0f - HalfWidth;
			TempVector2D.X = MathUtils.Instance.Clamp(TempVector2D.X - (double)GamepadMoveRightValue, 0.0, (double)ViewPortWidth);
		}
		if (tempVectorInLgui.Y > (double)HalfHeight)
		{
			num2 = tempVectorInLgui.Y - (double)HalfHeight;
			tempVectorInLgui.Y = HalfHeight;
			TempVector2D.Y = MathUtils.Instance.Clamp(TempVector2D.Y + (double)GamepadMoveForwardValue, 0.0, (double)ViewPortHeight);
		}
		else if (tempVectorInLgui.Y < (double)(0f - HalfHeight))
		{
			num2 = tempVectorInLgui.Y + (double)HalfHeight;
			tempVectorInLgui.Y = 0f - HalfHeight;
			TempVector2D.Y = MathUtils.Instance.Clamp(TempVector2D.Y + (double)GamepadMoveForwardValue, 0.0, (double)ViewPortHeight);
		}
		GamepadItem.SetAnchorOffset(tempVectorInLgui.ToUeVector2D(false));
		LguiEventSystemManager.Instance.LguiEventSystemActor?.OverrideMousePosition(TempVector2D.ToUeVector2D(false));
		if (num != 0.0 || num2 != 0.0)
		{
			EventSystem.Instance.Emit(EEventName.GamepadMoveOverScreen, num, num2);
		}
	}

	private void InitMousePosition()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FVector2D positionInViewPort = GamepadItem.GetPositionInViewPort(true);
		EventData.pointerPosition = new FVector(positionInViewPort.X, positionInViewPort.Y, 0f);
	}

	private void CalculateGamepadMoveDistance(float deltaTime)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		if (IsGamepadMoving)
		{
			float num = (float)TimeUtil.Instance.InverseMillisecond / deltaTime;
			float num2 = 60f / num;
			GamepadMoveForwardValue *= num2;
			GamepadMoveRightValue *= num2;
			if (EventData != null)
			{
				FVector pointerPosition = EventData.pointerPosition;
				pointerPosition.Y -= GamepadMoveForwardValue;
				pointerPosition.X += GamepadMoveRightValue;
				TempVector2D.Set((double)pointerPosition.X, (double)pointerPosition.Y);
			}
			else
			{
				TempVector2D.Set((double)GamepadMoveRightValue, (double)(0f - GamepadMoveForwardValue));
			}
		}
	}

	private void UpdateMousePosition()
	{
		if (IsGamepadMoving)
		{
			KillPosTweener();
			IsStopMoved = false;
			SetGamepadOffset();
			LguiEventSystemManager.Instance.LguiEventSystemActor?.SwitchToNavigationInputType();
		}
	}

	private void UpdateMousePositionByEventData()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (EventData != null)
		{
			TempVector2D.Set((double)EventData.pointerPosition.X, (double)EventData.pointerPosition.Y);
		}
		KillPosTweener();
		SetGamepadOffset();
		LguiEventSystemManager.Instance.LguiEventSystemActor?.SwitchToNavigationInputType();
	}

	private void CalculateHitListener()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		UUIItem nowHitComponent = LguiEventSystemManager.Instance.GetNowHitComponent();
		TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener = null;
		if (nowHitComponent != null)
		{
			AActor owner = ((UActorComponent)nowHitComponent).GetOwner();
			if (((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) is TsUiNavigationBehaviorListener tsUiNavigationBehaviorListener2)
			{
				tsUiNavigationBehaviorListener = tsUiNavigationBehaviorListener2;
			}
		}
		if (HitListener != tsUiNavigationBehaviorListener)
		{
			ViewHandle.MarkRefreshHotKeyDirty();
		}
		HitListener = tsUiNavigationBehaviorListener;
	}

	private void KillPosTweener()
	{
		if (PosTweener != null)
		{
			PosTweener.Kill(false);
			PosTweener = null;
		}
	}

	private void OnTweenUpdate(FVector2D targetPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		TempTweenPosition.Set((double)targetPos.X, (double)targetPos.Y);
		TempVector2D.Set(TempTweenPosition.X, TempTweenPosition.Y);
		SetGamepadOffset();
	}

	private bool IsInListenerAdsorbedDistance(Vector2D tempVector2D, TsUiNavigationBehaviorListener listener)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Expected Obj, but got Unknown
		UUIItem val = ((ULGUIBehaviour)listener).RootUIComp.Get();
		FVector2D adsorbedPivot = listener.AdsorbedPivot;
		FVector2D positionInViewportWithPivot = val.GetPositionInViewportWithPivot(true, ref adsorbedPivot);
		FVector2D val2 = ConvertViewportToLguiCanvas(positionInViewportWithPivot.X, positionInViewportWithPivot.Y);
		TempListenerPosition.Set((double)positionInViewportWithPivot.X, (double)positionInViewportWithPivot.Y);
		Vector2D val3 = new Vector2D((double)val2.X, (double)val2.Y);
		if (Math.Abs(val3.X - tempVector2D.X) > (double)listener.AdsorbedDistance)
		{
			return false;
		}
		if (Math.Abs(val3.Y - tempVector2D.Y) > (double)listener.AdsorbedDistance)
		{
			return false;
		}
		if (Vector2D.Distance(val3, tempVector2D) > (double)listener.AdsorbedDistance)
		{
			return false;
		}
		return true;
	}

	private TsUiNavigationBehaviorListener? GetFirstCanAdsorbedListener(FVector2D temp)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
		Vector2D tempVector2D = new Vector2D((double)temp.X, (double)temp.Y);
		foreach (TsUiNavigationPanelConfig value in ViewHandle.GetPanelConfigMap().Values)
		{
			foreach (TsUiNavigationBehaviorListener item in value.GetPanelHandle().GetListenerSet())
			{
				if (item.OpenAdsorbed && item.IsCanFocus() && item.IsInLoopScrollDisplayByGridActor() && item.IsInDynScrollDisplay() && IsInListenerAdsorbedDistance(tempVector2D, item))
				{
					return item;
				}
			}
		}
		return null;
	}

	private bool IsHitListenerUseDrag(TsUiNavigationBehaviorListener? listener)
	{
		if (listener == null || !listener.IsUseDrag)
		{
			return false;
		}
		foreach (TsUiNavigationPanelConfig value in ViewHandle.GetPanelConfigMap().Values)
		{
			if (value.GetPanelHandle().GetListenerSet().Contains(listener))
			{
				return true;
			}
		}
		return false;
	}

	private void CalculateAroundListener()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (!IsGamepadMoving && !IsStopMoved)
		{
			IsStopMoved = true;
			FVector2D temp = ConvertViewportToLguiCanvas(TempVector2D.X, TempVector2D.Y);
			TsUiNavigationBehaviorListener firstCanAdsorbedListener = GetFirstCanAdsorbedListener(temp);
			if (firstCanAdsorbedListener != AdsorbedListener)
			{
				AdsorbedListener = firstCanAdsorbedListener;
				ViewHandle.MarkRefreshHotKeyDirty();
			}
			if (AdsorbedListener != null)
			{
				KillPosTweener();
				PosTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, Delegate, TempVector2D.ToUeVector2D(false), TempListenerPosition.ToUeVector2D(false), 0.3f, 0f, (LTweenEase)5);
			}
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsInGamepad();
		LguiEventSystemManager.Instance.LguiEventSystemActor?.SetIsOverrideMousePosition(flag);
		GamepadItem.SetAlpha((float)(flag ? 1 : 0));
		UpdateMousePositionByEventData();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("是否开启", flag);
		buffer[1] = ("当前操作类型", Info.Instance.InputControllerType);
		instance.Info((ELogModule)149, (ELogAuthor)10, "UiNavigation:GamepadControlMouse 输入类型方式变化", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void MoveForwardByGamepad(float value)
	{
		GamepadMoveForwardValue = value * 20f * CanvasScaleFactor;
	}

	public void MoveRightByGamepad(float value)
	{
		GamepadMoveRightValue = value * 20f * CanvasScaleFactor;
	}

	public void TriggerByGamepad(bool isPress)
	{
		if (isPress)
		{
			SequencePlayer.StopSequenceByKey("Release");
			SequencePlayer.PlaySequencePurely("Press");
		}
		else
		{
			SequencePlayer.StopSequenceByKey("Press");
			SequencePlayer.PlaySequencePurely("Release");
		}
	}

	public void CanOverridePosition(bool value)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = value && Info.Instance.IsInGamepad();
		LguiEventSystemManager.Instance.LguiEventSystemActor?.SetIsOverrideMousePosition(flag);
		GamepadItem.SetAlpha((float)(flag ? 1 : 0));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("是否开启", flag);
		buffer[1] = ("当前操作类型", Info.Instance.InputControllerType);
		instance.Info((ELogModule)149, (ELogAuthor)10, "UiNavigation:GamepadControlMouse 手柄控制鼠标功能", (ReadOnlySpan<(string, object)>)buffer);
		if (IsAddEvent != value)
		{
			IsAddEvent = value;
			if (value)
			{
				InitMousePosition();
				EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
			}
			else
			{
				EventSystem.Instance.Remove(EEventName.InputControllerChange, (Delegate)new Action<EInputControllerType, EInputControllerType>(OnInputControllerChange));
			}
		}
	}

	public void UpdateMousePositionByItem(UUIItem uiItem)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		FVector2D val = new FVector2D(0.5f, 0.5f);
		FVector2D positionInViewportWithPivot = uiItem.GetPositionInViewportWithPivot(true, ref val);
		TempVector2D.Set((double)positionInViewportWithPivot.X, (double)positionInViewportWithPivot.Y);
		KillPosTweener();
		SetGamepadOffset();
		LguiEventSystemManager.Instance.LguiEventSystemActor?.SwitchToNavigationInputType();
	}

	public void UpdateMousePositionForGuide(UUIItem uiItem)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)uiItem).GetOwner();
		GuideUiListener = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(TsUiNavigationBehaviorListener.StaticClass())) : null) as TsUiNavigationBehaviorListener;
		UpdateMousePositionByItem(uiItem);
		ViewHandle.MarkRefreshHotKeyDirty();
	}

	public void ResetNavigationFocusForGuide()
	{
		GuideUiListener = null;
	}

	public bool IsNearlyListenerUseDrag()
	{
		if (LockUseDrag)
		{
			return false;
		}
		if (IsHitListenerUseDrag(HitListener))
		{
			return true;
		}
		return false;
	}

	public void SetLockUseDragState(bool value)
	{
		LockUseDrag = value;
	}

	public TsUiNavigationBehaviorListener? GetHitComponentListener()
	{
		return HitListener;
	}

	public TsUiNavigationBehaviorListener? GetGuideUiListener()
	{
		return GuideUiListener;
	}

	public TsUiNavigationBehaviorListener? GetAdsorbedListener()
	{
		return AdsorbedListener;
	}

	public void NotifyNavigationMousePositionDragState(bool state)
	{
		if (IsDragging != state)
		{
			ViewHandle.MarkRefreshHotKeyDirty();
		}
		IsDragging = state;
	}

	public bool IsNavigationMousePositionDragging()
	{
		return IsDragging;
	}

	public Vector2D GetMouseViewportPosition()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ViewportPosition.FromUeVector2D((IVector2D)(object)GamepadItem.GetPositionInViewPort(true));
		return ViewportPosition;
	}

	public void Clear()
	{
		CanOverridePosition(value: false);
		KillPosTweener();
		SequencePlayer.Clear();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenUpdate));
	}

	public void Tick(float deltaTime)
	{
		if (Info.Instance.IsInGamepad() && !UiNavigationGlobalData.IsBlockNavigation)
		{
			CalculateGamepadMoveDistance(deltaTime);
			UpdateMousePosition();
			CalculateAroundListener();
			CalculateHitListener();
		}
	}
}
