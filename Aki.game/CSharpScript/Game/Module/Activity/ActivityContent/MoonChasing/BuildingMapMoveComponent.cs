using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MoonChasing;

public class BuildingMapMoveComponent
{
	private double PointerDownTime;

	protected bool IsDragging;

	protected bool IsTweening;

	private ULTweener? PosTweener;

	private FLTweenVector2SetterDynamic? Delegate;

	private ULTweener? ScaleTweener;

	private FLTweenVector3SetterDynamic? ScaleDelegate;

	private readonly Vector2D ScaleTempPos = Vector2D.Create();

	private readonly Vector ScaleTempStartVector = Vector.Create();

	private readonly Vector ScaleTempEndVector = Vector.Create();

	private readonly Vector2D LastDragPos = Vector2D.Create();

	private readonly Vector2D PointerDeltaPos = Vector2D.Create();

	public readonly double ScaleStep = 0.05000000074505806;

	public readonly IScaleArea MapScaleSafeArea = new ScaleArea
	{
		Min = 0.0,
		Max = 0.0
	};

	private double MapScaleInternal = 1.0;

	private const float TWEEN_TIME = 2f;

	private const float DRAG_TWEEN_TIME = 0.8f;

	private readonly Vector2D ViewportSize = Vector2D.Create();

	private readonly Vector2D MapMoveRebound = Vector2D.Create();

	protected readonly IMoveArea MoveSafeArea = new MoveArea
	{
		MinX = 0.0,
		MaxX = 0.0,
		MinY = 0.0,
		MaxY = 0.0
	};

	protected readonly IMoveArea MoveDangerousArea = new MoveArea
	{
		MinX = 0.0,
		MaxX = 0.0,
		MinY = 0.0,
		MaxY = 0.0
	};

	private readonly Vector2D InteractCenterPoint = Vector2D.Create();

	private readonly UUIItem MapItem;

	private readonly Vector2D TempVector2D = Vector2D.Create();

	private readonly Vector TempVector = Vector.Create();

	private double SizeInterval = 1.0;

	private Action<ESetScaleSource>? ChangeScaleCallback;

	public Action<ULGUIPointerEventData>? PointerBeginDragExtraCallBack;

	public Action<ULGUIPointerEventData>? PointerUpExtraCallBack;

	public Action? MapMovedCallback;

	private readonly Vector2D TempTouchVector2D = Vector2D.Create();

	private readonly Dictionary<int, InputDistributeDefine.ITouchData> TouchMap = new Dictionary<int, InputDistributeDefine.ITouchData>();

	public float MoveSpeed = 1f;

	private readonly Vector2D ForwardVector = new Vector2D();

	private readonly Vector2D RightVector = new Vector2D();

	private readonly Vector2D TempMoveVector2D = Vector2D.Create();

	private bool IsMoveForwardDirty;

	private bool IsMoveRightDirty;

	private bool CanMove;

	private bool CheckMask;

	public double MapScale
	{
		get
		{
			return MapScaleInternal;
		}
		set
		{
			MapScaleInternal = value;
		}
	}

	public bool IsInDrag => IsDragging;

	public bool IsInTouch => TouchMap.Count > 0;

	public bool IsInMultiTouch => TouchMap.Count > 1;

	public BuildingMapMoveComponent(UUIDraggableComponent draggable, bool bindDrag = true, bool bindScroll = true, bool bindEndDrag = false)
	{
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Expected Obj, but got Unknown
		MapItem = ((ULGUIBehaviour)draggable).GetRootComponent();
		if (bindDrag)
		{
			draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerBeginDragCallBack);
			if (bindEndDrag)
			{
				draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			}
			else
			{
				draggable.OnPointerUpCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
				draggable.OnPointerCancelCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerUp);
			}
			draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDragCallBack);
			draggable.OnPointerDownCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerDown);
		}
		if (bindScroll)
		{
			draggable.OnPointerScrollCallBack.Bind((Action<ULGUIPointerEventData>)OnPointerScrollCallback);
		}
		InitData();
	}

	private void InitData()
	{
		InitPosTweener();
		InitScaleTweener();
		InitViewportSize();
		InitScaleSafeArea();
		UpdateMoveDangerousArea();
		UpdateMoveSafeArea();
	}

	private void InitPosTweener()
	{
		Delegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenUpdate));
	}

	private void InitScaleTweener()
	{
		ScaleDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector3SetterDynamic>((Delegate)new Action<FVector>(OnScaleTweenUpdate));
	}

	private void InitViewportSize()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		ViewportSize.X = UiLayer.Instance.UiRootItem.GetWidth();
		ViewportSize.Y = UiLayer.Instance.UiRootItem.GetHeight();
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		float num = canvasScaler.ReferenceResolution.X / canvasScaler.ReferenceResolution.Y;
		double num2 = ViewportSize.X / ViewportSize.Y;
		double num3 = num2 / (double)num;
		SizeInterval = ((num3 > 1.0) ? num3 : ((double)num / num2));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("Viewport大小", ViewportSize);
		buffer[1] = ("ReferenceResolution大小", canvasScaler.ReferenceResolution);
		buffer[2] = ("Viewport与ReferenceResolution比值", num3);
		buffer[3] = ("实际应用的比值", SizeInterval);
		instance.Info((ELogModule)233, (ELogAuthor)10, "[MapMoveComponent]初始化Viewport", (ReadOnlySpan<(string, object)>)buffer);
	}

	protected virtual void UpdateMoveDangerousArea()
	{
		double num = (double)MapItem.GetWidth() * MapScaleInternal;
		double num2 = (double)MapItem.GetHeight() * MapScaleInternal;
		num = ((num < ViewportSize.X) ? ViewportSize.X : num);
		num2 = ((num2 < ViewportSize.Y) ? ViewportSize.Y : num2);
		double num3 = Math.Abs(num - ViewportSize.X) / 2.0;
		double num4 = Math.Abs(num2 - ViewportSize.Y) / 2.0;
		MoveDangerousArea.MinX = 0.0 - num3;
		MoveDangerousArea.MaxX = num3;
		MoveDangerousArea.MinY = 0.0 - num4;
		MoveDangerousArea.MaxY = num4;
	}

	protected virtual void UpdateMoveSafeArea()
	{
		double num = (double)MapItem.GetWidth() * MapScaleInternal - MapMoveRebound.X * 2.0;
		double num2 = (double)MapItem.GetHeight() * MapScaleInternal - MapMoveRebound.Y * 2.0;
		num = ((num < ViewportSize.X) ? ViewportSize.X : num);
		num2 = ((num2 < ViewportSize.Y) ? ViewportSize.Y : num2);
		double num3 = Math.Abs(num - ViewportSize.X) / 2.0;
		double num4 = Math.Abs(num2 - ViewportSize.Y) / 2.0;
		MoveSafeArea.MinX = 0.0 - num3;
		MoveSafeArea.MaxX = num3;
		MoveSafeArea.MinY = 0.0 - num4;
		MoveSafeArea.MaxY = num4;
	}

	private void InitScaleSafeArea()
	{
		SetScaleSafeArea(0.5, 2.0);
		MapMoveRebound.X = 400.0;
		MapMoveRebound.Y = 300.0;
	}

	private void ClampByMoveSafeArea(Vector2D vector2D)
	{
		vector2D.X = MathUtils.Instance.Clamp(vector2D.X, MoveSafeArea.MinX, MoveSafeArea.MaxX);
		vector2D.Y = MathUtils.Instance.Clamp(vector2D.Y, MoveSafeArea.MinY, MoveSafeArea.MaxY);
	}

	private void ClampByMoveDangerousArea(Vector2D vector2D)
	{
		vector2D.X = MathUtils.Instance.Clamp(vector2D.X, MoveDangerousArea.MinX, MoveDangerousArea.MaxX);
		vector2D.Y = MathUtils.Instance.Clamp(vector2D.Y, MoveDangerousArea.MinY, MoveDangerousArea.MaxY);
	}

	public void SetScale(double scale, ESetScaleSource source, Vector2D? targetPos = null)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		double num = MathUtils.Instance.Clamp(scale, MapScaleSafeArea.Min, MapScaleSafeArea.Max);
		if (num != MapScaleInternal || source == ESetScaleSource.Tween)
		{
			KillPosTweener();
			double mapScaleInternal = MapScaleInternal;
			MapScaleInternal = num;
			UpdateMoveDangerousArea();
			UpdateMoveSafeArea();
			TempVector.Set(num, num, num);
			UUIItem mapItem = MapItem;
			FVector val = TempVector.ToUeVectorOld();
			mapItem.SetUIRelativeScale3D(ref val);
			Vector2D realPosition = GetRealPosition(num, mapScaleInternal, source, targetPos);
			TempVector2D.Reset();
			TempVector2D.AdditionEqual(realPosition);
			MoveToTargetPos(TempVector2D);
			ChangeScaleCallback?.Invoke(source);
		}
	}

	private Vector2D GetRealPosition(double newScale, double oldScale, ESetScaleSource source, Vector2D? targetPos = null)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create((IVector2D)(object)MapItem.GetAnchorOffset());
		switch (source)
		{
		case ESetScaleSource.PointerScroll:
		case ESetScaleSource.MultiTouch:
		{
			Vector2D mousePosConverToLgui = GetMousePosConverToLgui(InteractCenterPoint.X, InteractCenterPoint.Y);
			mousePosConverToLgui.Set(mousePosConverToLgui.X - ViewportSize.X / 2.0, mousePosConverToLgui.Y - ViewportSize.Y / 2.0);
			return val.SubtractionEqual(mousePosConverToLgui).MultiplyEqual(newScale / oldScale).AdditionEqual(mousePosConverToLgui);
		}
		case ESetScaleSource.Tween:
			if (targetPos != null)
			{
				return targetPos.MultiplyEqual(-1.0).MultiplyEqual(MapScale);
			}
			return val.MultiplyEqual(newScale / oldScale);
		default:
			return val.MultiplyEqual(newScale / oldScale);
		}
	}

	private Vector2D GetMousePosConverToLgui(double mousePosX, double mousePosY)
	{
		Vector2D mousePosInLgui = GetMousePosInLgui(mousePosX, mousePosY);
		mousePosInLgui.X = MathCommon.Clamp(mousePosInLgui.X, 0.0, ViewportSize.X);
		mousePosInLgui.Y = MathCommon.Clamp(mousePosInLgui.Y, 0.0, ViewportSize.Y);
		return mousePosInLgui;
	}

	private Vector2D GetMousePosInLgui(double mousePosX, double mousePosY)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		ULGUICanvasScaler canvasScaler = UiLayer.Instance.UiRootItem.GetCanvasScaler();
		if (canvasScaler == null)
		{
			return Vector2D.Create();
		}
		Vector2D val = Vector2D.Create(mousePosX, mousePosY);
		FVector2D val2 = val.ToUeVector2D(false);
		FVector2D val3 = canvasScaler.ConvertPositionFromViewportToLGUICanvas(ref val2);
		val.FromUeVector2D((IVector2D)(object)val3);
		return val;
	}

	private void OnPointerBeginDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (!IsInMultiTouch)
		{
			KillPosTweener();
			IsDragging = true;
			FVector pointerPosition = eventData.pointerPosition;
			Vector2D mousePosConverToLgui = GetMousePosConverToLgui(pointerPosition.X, pointerPosition.Y);
			LastDragPos.DeepCopy(mousePosConverToLgui);
			PointerBeginDragExtraCallBack?.Invoke(eventData);
		}
	}

	private void OnPointerDragCallBack(ULGUIPointerEventData? eventData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		if (IsInMultiTouch)
		{
			IsDragging = false;
			PointerDeltaPos.Reset();
			return;
		}
		IsDragging = true;
		FVector pointerPosition = eventData.pointerPosition;
		Vector2D mousePosConverToLgui = GetMousePosConverToLgui(pointerPosition.X, pointerPosition.Y);
		Vector2D val = Vector2D.Create(mousePosConverToLgui.X, mousePosConverToLgui.Y).SubtractionEqual(LastDragPos);
		if (val.X != 0.0 || val.Y != 0.0)
		{
			double num = mousePosConverToLgui.X - LastDragPos.X;
			double num2 = mousePosConverToLgui.Y - LastDragPos.Y;
			PointerDeltaPos.DeepCopy(val);
			LastDragPos.DeepCopy(mousePosConverToLgui);
			TempVector2D.FromUeVector2D((IVector2D)(object)MapItem.GetAnchorOffset());
			TempVector2D.X += num;
			TempVector2D.Y += num2;
			MoveToTargetPos(TempVector2D, EClampType.ClampToDangerousArea);
		}
	}

	public void EmitPointerDown()
	{
		BeginPointerInteraction();
	}

	private void OnPointerDown(ULGUIPointerEventData? eventData)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (eventData != null && !IsInMultiTouch && CheckPointInScope(eventData.pointerPosition))
		{
			BeginPointerInteraction();
		}
	}

	private void OnPointerUp(ULGUIPointerEventData? eventData)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (IsInMultiTouch)
		{
			IsDragging = false;
			PointerDeltaPos.Reset();
			return;
		}
		IsDragging = false;
		if ((PointerDeltaPos.X != 0.0 || PointerDeltaPos.Y != 0.0) && CheckPointInScope(eventData.pointerPosition))
		{
			HandleDragInertia();
			PointerUpExtraCallBack?.Invoke(eventData);
		}
	}

	private void OnPointerScrollCallback(ULGUIPointerEventData? eventData)
	{
		float scrollAxisValue = eventData.scrollAxisValue;
		if (scrollAxisValue != 0f)
		{
			InteractCenterPoint.Reset();
			InteractCenterPoint.AdditionEqual(GetCursorPoint());
			double num = (double)scrollAxisValue * ScaleStep;
			SetScale(MapScaleInternal + num, ESetScaleSource.PointerScroll);
		}
	}

	private void OnTweenUpdate(FVector2D targetPos)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MapItem.SetAnchorOffset(targetPos);
		MapMovedCallback?.Invoke();
	}

	private void OnScaleTweenUpdate(FVector targetScale)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		ScaleTempPos.Set((double)targetScale.Y, (double)targetScale.Z);
		SetScale(targetScale.X, ESetScaleSource.Tween, ScaleTempPos);
	}

	private bool CheckPointInScope(FVector mousePos)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Vector2D mousePosInLgui = GetMousePosInLgui(mousePos.X, mousePos.Y);
		if (mousePosInLgui.X < 0.0 || mousePosInLgui.X > ViewportSize.X)
		{
			return false;
		}
		if (mousePosInLgui.Y < 0.0 || mousePosInLgui.Y > ViewportSize.Y)
		{
			return false;
		}
		return true;
	}

	private void BeginPointerInteraction()
	{
		IsDragging = false;
		PointerDownTime = Time.Instance.NowSeconds;
		PointerDeltaPos.Reset();
		KillPosTweener();
	}

	private void HandleDragInertia()
	{
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		double num = Time.Instance.NowSeconds - PointerDownTime;
		double num2 = PointerDeltaPos.Size() / num;
		if (!ViewportSize.IsNearlyZero(9.999999747378752E-05))
		{
			num2 = MathCommon.Clamp(num2, 0.0, ViewportSize.Size());
		}
		if (!PointerDeltaPos.Normalize(0.0))
		{
			PointerDeltaPos.Reset();
			return;
		}
		Vector2D val = Vector2D.Create();
		PointerDeltaPos.Multiply(num2, val);
		Vector2D val2 = Vector2D.Create();
		val.Multiply(2.0, val2);
		Vector2D targetPos = Vector2D.Create((IVector2D)(object)MapItem.GetAnchorOffset()).AdditionEqual(val2);
		MoveToTargetPosWithTween(targetPos, (LTweenEase)2, 0.800000011920929);
	}

	private void KillPosTweener()
	{
		if (PosTweener != null)
		{
			PosTweener.Kill(false);
			PosTweener = null;
			IsTweening = false;
		}
	}

	private void KillScaleTweener()
	{
		if (ScaleTweener != null)
		{
			ScaleTweener.Kill(false);
			ScaleTweener = null;
		}
	}

	private void MoveToTargetPosWithTween(Vector2D targetPos, LTweenEase tweenEase = (LTweenEase)0, double tweenTime = 2.0)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		ClampByMoveSafeArea(targetPos);
		IsTweening = true;
		KillPosTweener();
		PosTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, Delegate, MapItem.GetAnchorOffset(), targetPos.ToUeVector2D(false), (float)tweenTime, 0f, tweenEase);
		PosTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			IsTweening = false;
		}));
	}

	private void MoveToTargetPos(Vector2D targetPos, EClampType clampType = EClampType.ClampToSafeArea)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		switch (clampType)
		{
		case EClampType.ClampToSafeArea:
			ClampByMoveSafeArea(targetPos);
			break;
		case EClampType.ClampToDangerousArea:
			ClampByMoveDangerousArea(targetPos);
			break;
		}
		MapItem.SetAnchorOffset(targetPos.ToUeVector2D(false));
		MapMovedCallback?.Invoke();
	}

	public void MoveToTarget(double[] offsetXY, LTweenEase tweenEase = (LTweenEase)0, double tweenTime = 2.0, Action? callback = null)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		TempVector2D.Reset();
		TempVector2D.X = (0.0 - offsetXY[0]) * MapScale;
		TempVector2D.Y = (0.0 - offsetXY[1]) * MapScale;
		if (tweenTime != 0.0)
		{
			MoveToTargetPosWithTween(TempVector2D, tweenEase, tweenTime);
			callback?.Invoke();
		}
		else
		{
			MoveToTargetPos(TempVector2D);
			callback?.Invoke();
		}
	}

	public void ScaleToTarget(double scale, float[] offset, LTweenEase tweenEase = (LTweenEase)0, float tweenTime = 2f, ETweenScaleType tweenScaleType = ETweenScaleType.Normal, Action? callback = null)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		double targetScale = scale;
		switch (tweenScaleType)
		{
		case ETweenScaleType.PreventOverScaling:
			targetScale = ((MapScale > scale) ? MapScale : scale);
			break;
		case ETweenScaleType.PreventUnderScaling:
			targetScale = ((MapScale < scale) ? MapScale : scale);
			break;
		}
		if (tweenTime != 0f)
		{
			ScaleToTargetScaleWithTween(targetScale, offset, tweenEase, tweenTime);
			callback?.Invoke();
		}
		else
		{
			ScaleTempPos.Set((double)offset[0], (double)offset[1]);
			SetScale(scale, ESetScaleSource.Tween, ScaleTempPos);
			callback?.Invoke();
		}
	}

	private void ScaleToTargetScaleWithTween(double targetScale, float[] offset, LTweenEase tweenEase = (LTweenEase)0, float tweenTime = 2f)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		IsTweening = true;
		KillScaleTweener();
		FVector2D anchorOffset = MapItem.GetAnchorOffset();
		ScaleTempStartVector.Set(MapScaleInternal, (double)(0f - anchorOffset.X) / MapScaleInternal, (double)(0f - anchorOffset.Y) / MapScaleInternal);
		ScaleTempEndVector.Set(targetScale, (double)offset[0], (double)offset[1]);
		ScaleTweener = ULTweenBPLibrary.Vector3To((UObject)(object)GlobalData.World, ScaleDelegate, ScaleTempStartVector.ToUeVectorOld(), ScaleTempEndVector.ToUeVectorOld(), tweenTime, 0f, tweenEase);
		ScaleTweener.OnCompleteCallBack.Bind((Action)(() =>
		{
			IsTweening = false;
		}));
	}

	private Vector2D GetCursorPoint()
	{
		TsCharacterController characterController = Global.CharacterController;
		if (characterController != null)
		{
			TempVector2D.Reset();
			return TempVector2D.AdditionEqual(characterController.GetCursorPosition());
		}
		TempVector2D.Reset();
		return TempVector2D;
	}

	private void OnGamepadMoveOverScreen(double overOffsetX, double overOffsetY)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		TempVector2D.FromUeVector2D((IVector2D)(object)MapItem.GetAnchorOffset());
		TempVector2D.X -= overOffsetX;
		TempVector2D.Y -= overOffsetY;
		MoveToTargetPos(TempVector2D, EClampType.ClampToDangerousArea);
	}

	public void LongPressScroll(float value)
	{
		InteractCenterPoint.Reset();
		SetScale(MapScaleInternal + (double)value, ESetScaleSource.LongPress);
	}

	public void SliderScroll(float value)
	{
		SetScale(value, ESetScaleSource.Slider);
	}

	public void SetChangeScaleCallback(Action<ESetScaleSource> callback)
	{
		ChangeScaleCallback = callback;
	}

	public void SetScaleSafeArea(double min, double max)
	{
		if (min > max)
		{
			MapScaleSafeArea.Min = max * SizeInterval;
			MapScaleSafeArea.Max = min * SizeInterval;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("设置最小", max);
			buffer[1] = ("设置最大", min);
			buffer[2] = ("真实最小", MapScaleSafeArea.Min);
			buffer[3] = ("真实最大", MapScaleSafeArea.Max);
			instance.Info((ELogModule)233, (ELogAuthor)10, "[MapMoveComponent]按照分辨率比例设置真实大小", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			MapScaleSafeArea.Min = min * SizeInterval;
			MapScaleSafeArea.Max = max * SizeInterval;
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("设置最小", min);
			buffer2[1] = ("设置最大", max);
			buffer2[2] = ("真实最小", MapScaleSafeArea.Min);
			buffer2[3] = ("真实最大", MapScaleSafeArea.Max);
			instance2.Info((ELogModule)233, (ELogAuthor)10, "[MapMoveComponent]按照分辨率比例设置真实大小", (ReadOnlySpan<(string, object)>)buffer2);
		}
	}

	public void SetMapMoveRebound(float x, float y)
	{
		MapMoveRebound.X = x;
		MapMoveRebound.Y = y;
		UpdateMoveDangerousArea();
		UpdateMoveSafeArea();
	}

	public void Destroy()
	{
		IsDragging = false;
		KillPosTweener();
		KillScaleTweener();
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenUpdate));
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector>(OnScaleTweenUpdate));
	}

	public void AddGamepadEvent()
	{
		EventSystem.Instance.Add<double, double>(EEventName.GamepadMoveOverScreen, OnGamepadMoveOverScreen);
	}

	public void RemoveGamepadEvent()
	{
		EventSystem.Instance.Remove(EEventName.GamepadMoveOverScreen, (Delegate)new Action<double, double>(OnGamepadMoveOverScreen));
	}

	private void OnTouch(string touchIdName, InputDistributeDefine.ITouchData touchData, InputIdentification inputIdentification)
	{
		switch (touchData.TouchType)
		{
		case InputDistributeDefine.ETouchType.TouchMove:
			TouchChangeMapScale();
			break;
		case InputDistributeDefine.ETouchType.TouchBegin:
			TouchTrigger(bTouchPress: true, touchData);
			break;
		default:
			TouchTrigger(bTouchPress: false, touchData);
			break;
		}
	}

	private void TouchTrigger(bool bTouchPress, InputDistributeDefine.ITouchData touchData)
	{
		int touchId = touchData.TouchId;
		if (bTouchPress)
		{
			if (LguiEventSystemManager.Instance.IsPressComponentIsValid(touchId))
			{
				TouchMap[touchId] = touchData;
			}
		}
		else
		{
			TouchMap.Remove(touchId);
		}
		InteractCenterPoint.Reset();
		foreach (InputDistributeDefine.ITouchData value in TouchMap.Values)
		{
			TempTouchVector2D.Set(value.TouchPosition.X, value.TouchPosition.Y);
			InteractCenterPoint.AdditionEqual(TempTouchVector2D);
		}
		if (TouchMap.Count > 0)
		{
			InteractCenterPoint.DivisionEqual((double)TouchMap.Count);
		}
	}

	private void TouchChangeMapScale()
	{
		if (IsInMultiTouch)
		{
			var (eFingerExpandCloseType, num) = TouchFingerManager.Instance.GetFingerExpandCloseType(EFingerIndex.One, EFingerIndex.Two);
			if (eFingerExpandCloseType != EFingerExpandCloseType.None)
			{
				SetScale(MapScaleInternal + (double)num, ESetScaleSource.MultiTouch);
			}
		}
	}

	public void BindTouch()
	{
		InputDistributeController.Instance.BindTouches(new int[2] { 0, 1 }, OnTouch);
	}

	public void UnbindTouch()
	{
		InputDistributeController.Instance.UnBindTouches(new _003C_003Ez__ReadOnlyArray<int>(new int[2] { 0, 1 }), OnTouch);
	}

	public UUIItem GetMapItem()
	{
		return MapItem;
	}

	public void SwitchOnMove(bool bOn)
	{
		CanMove = bOn;
	}

	public void SwitchOnCheckMask(bool bOn)
	{
		CheckMask = bOn;
	}

	public void AddMoveListener(bool bOn = true, bool bCheckMask = false)
	{
		SwitchOnMove(bOn);
		SwitchOnCheckMask(bCheckMask);
		EventSystem.Instance.Add<float>(EEventName.MapDragMoveForward, OnMoveForward);
		EventSystem.Instance.Add<float>(EEventName.MapDragMoveRight, OnMoveRight);
	}

	public void RemoveMoveListener()
	{
		EventSystem.Instance.Remove(EEventName.MapDragMoveForward, (Delegate)new Action<float>(OnMoveForward));
		EventSystem.Instance.Remove(EEventName.MapDragMoveRight, (Delegate)new Action<float>(OnMoveRight));
	}

	private void OnMoveForward(float delta)
	{
		if (CanMove && (!CheckMask || !UiLayer.Instance.IsInMask()))
		{
			ForwardVector.Y = (double)delta * MapScale * (double)(0f - MoveSpeed);
			IsMoveForwardDirty = true;
		}
	}

	private void OnMoveRight(float delta)
	{
		if (CanMove && (!CheckMask || !UiLayer.Instance.IsInMask()))
		{
			RightVector.X = (double)delta * MapScale * (double)(0f - MoveSpeed);
			IsMoveRightDirty = true;
		}
	}

	public void TickMove()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (IsMoveForwardDirty || IsMoveRightDirty)
		{
			TempMoveVector2D.FromUeVector2D((IVector2D)(object)MapItem.GetAnchorOffset());
			if (IsMoveForwardDirty)
			{
				TempMoveVector2D.AdditionEqual(ForwardVector);
				IsMoveForwardDirty = false;
			}
			if (IsMoveRightDirty)
			{
				TempMoveVector2D.AdditionEqual(RightVector);
				IsMoveRightDirty = false;
			}
			MoveToTargetPos(TempMoveVector2D);
		}
	}

	public (double ratioX, double ratioY) GetOffsetDisRelativeToViewportCenterRatio(double offsetX, double offsetY)
	{
		double item = Math.Abs(offsetX) * MapScale / (ViewportSize.X / 2.0);
		double item2 = Math.Abs(offsetY) * MapScale / (ViewportSize.Y / 2.0);
		return (ratioX: item, ratioY: item2);
	}
}
