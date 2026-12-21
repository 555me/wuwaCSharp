using System;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Base;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Map.View.BaseMap;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapMoveComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent) : MapComponent(parent)
{
	private bool IsTweening;

	private bool IsDragDisabled;

	private Vector2D? TweenTargetInner;

	private ULTweener? PositionTweener;

	private FLTweenVector2SetterDynamic? TweenerDelegate;

	private bool IsScaleFocusTweening;

	private Vector2D? ScaleFocusFromPosition;

	private Vector2D? ScaleFocusTargetUi;

	private IArea? SafeArea;

	private IArea? DangerousArea;

	private readonly Vector2D ForwardVector = Vector2D.Create();

	private readonly Vector2D RightVector = Vector2D.Create();

	private Vector2D? MapUiPositionInner;

	private bool IsMoveForwardDirty;

	private bool IsMoveRightDirty;

	public override EMapComponent ComponentType => EMapComponent.WorldMapMove;

	public bool IsTweeningMove
	{
		get
		{
			if (!IsTweening)
			{
				return IsScaleFocusTweening;
			}
			return true;
		}
	}

	public Vector2D? TweenTarget => TweenTargetInner;

	public bool IsDragMoveDisabled
	{
		get
		{
			if (!IsDragDisabled)
			{
				return IsScaleFocusTweening;
			}
			return true;
		}
	}

	public float MapScale => WorldMapModel.Instance.MapScale;

	private WorldMapUiEntity? WorldMapUiComponent
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			if (!(Parent.AsT3 is WorldMapUiEntity result))
			{
				LogError((ELogAuthor)64, "[地图系统]->二级界面组件没有附加到容器下！", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			return result;
		}
	}

	private UKuroWorldMapUIParams? UiParams => WorldMapUiComponent?.UiParams;

	private FVector2D ViewportSize
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			return WorldMapUiComponent.ViewPortSize;
		}
	}

	private Vector2D MapSize => WorldMapUiComponent?.MapSize ?? Vector2D.Create();

	public Vector2D MapUiPosition
	{
		get
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			if (MapUiPositionInner == null)
			{
				FVector2D anchorOffset = WorldMapUiComponent.Map.GetRootItem().GetAnchorOffset();
				MapUiPositionInner = Vector2D.Create((double)anchorOffset.X, (double)anchorOffset.Y);
			}
			return MapUiPositionInner;
		}
	}

	public IArea SafeAreaSize
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			BaseMap map = WorldMapUiComponent.Map;
			IArea safeArea = SafeArea;
			Nullable akiMapConfig = WorldMapConfig.Instance.GetAkiMapConfig(map.MapId);
			AkiMap value = akiMapConfig.Value;
			int[] array;
			if (value.SafeAreaOffsetLength != 4)
			{
				array = new int[4];
			}
			else
			{
				value = akiMapConfig.Value;
				array = value.SafeAreaOffset();
			}
			int[] array2 = array;
			Vector2D val = map.MapTileMgr?.GetContentCenterOffset();
			double num = ((val != null) ? (val.X * (double)MapScale) : 0.0);
			double num2 = ((val != null) ? (val.Y * (double)MapScale) : 0.0);
			safeArea.MinX = (0.0 - ((MapSize.X + (double)map.MapOffset.Value.Y + (double)array2[1]) * (double)MapScale - (double)ViewportSize.X)) / 2.0 + num;
			safeArea.MaxX = ((MapSize.X - (double)map.MapOffset.Value.X - (double)array2[0]) * (double)MapScale - (double)ViewportSize.X) / 2.0 + num;
			safeArea.MinY = (0.0 - ((MapSize.Y - (double)map.MapOffset.Value.Z + (double)array2[3]) * (double)MapScale - (double)ViewportSize.Y)) / 2.0 + num2;
			safeArea.MaxY = ((MapSize.Y - (double)map.MapOffset.Value.W - (double)array2[2]) * (double)MapScale - (double)ViewportSize.Y) / 2.0 + num2;
			return safeArea;
		}
	}

	public IArea DangerousAreaSize
	{
		get
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_018a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			BaseMap map = WorldMapUiComponent.Map;
			IArea dangerousArea = DangerousArea;
			Nullable akiMapConfig = WorldMapConfig.Instance.GetAkiMapConfig(map.MapId);
			AkiMap value = akiMapConfig.Value;
			int[] array;
			if (value.SafeAreaOffsetLength != 4)
			{
				array = new int[4];
			}
			else
			{
				value = akiMapConfig.Value;
				array = value.SafeAreaOffset();
			}
			int[] array2 = array;
			Vector2D val = map.MapTileMgr?.GetContentCenterOffset();
			double num = ((val != null) ? (val.X * (double)MapScale) : 0.0);
			double num2 = ((val != null) ? (val.Y * (double)MapScale) : 0.0);
			dangerousArea.MinX = (0.0 - ((MapSize.X + (double)map.MapOffset.Value.Y + (double)map.FakeOffset + (double)array2[1]) * (double)MapScale - (double)ViewportSize.X)) / 2.0 + num;
			dangerousArea.MaxX = ((MapSize.X - (double)map.MapOffset.Value.X + (double)map.FakeOffset - (double)array2[0]) * (double)MapScale - (double)ViewportSize.X) / 2.0 + num;
			dangerousArea.MinY = (0.0 - ((MapSize.Y - (double)map.MapOffset.Value.Z + (double)map.FakeOffset + (double)array2[3]) * (double)MapScale - (double)ViewportSize.Y)) / 2.0 + num2;
			dangerousArea.MaxY = ((MapSize.Y - (double)map.MapOffset.Value.W + (double)map.FakeOffset - (double)array2[2]) * (double)MapScale - (double)ViewportSize.Y) / 2.0 + num2;
			return dangerousArea;
		}
	}

	protected override void OnAdd()
	{
		SafeArea = new Area
		{
			MinX = 0.0,
			MaxX = 0.0,
			MinY = 0.0,
			MaxY = 0.0
		};
		DangerousArea = new Area
		{
			MinX = 0.0,
			MaxX = 0.0,
			MinY = 0.0,
			MaxY = 0.0
		};
		TweenerDelegate = DelegateUtils.ToManualReleaseDelegate<FLTweenVector2SetterDynamic>((Delegate)new Action<FVector2D>(OnTweenUpdate));
	}

	protected override void OnEnable()
	{
		AddEventListener();
	}

	protected override void OnDisable()
	{
		RemoveEventListener();
	}

	protected override void OnRemove()
	{
		KillPositionTweener();
		FLTweenVector2SetterDynamic? tweenerDelegate = TweenerDelegate;
		if (tweenerDelegate != null && ((FScriptDelegate)tweenerDelegate).IsBound())
		{
			DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<FVector2D>(OnTweenUpdate));
		}
		KillScaleFocusTweener();
		TweenerDelegate = null;
		SafeArea = null;
		DangerousArea = null;
	}

	public void KillTweening()
	{
		if (IsTweening)
		{
			KillPositionTweener();
		}
		IsTweening = false;
		KillScaleFocusTweener(snapToEnd: true);
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.WorldMapDragInertia, (Delegate)new Action<Vector2D>(WorldMapDragInertia));
		EventSystem.Instance.Add(EEventName.WorldMapPointerDrag, (Delegate)new Action<Vector2D>(OnPointerDrag));
		EventSystem.Instance.Add(EEventName.WorldMapPointerDown, (Action)OnPointerDown);
		EventSystem.Instance.Add<float, EMapScaleSetType>(EEventName.WorldMapWheelAxisInput, OnWheelInput);
		EventSystem.Instance.Add(EEventName.WorldMapJoystickMoveForward, (Delegate)new Action<float>(OnMoveForward));
		EventSystem.Instance.Add(EEventName.WorldMapJoystickMoveRight, (Delegate)new Action<float>(OnMoveRight));
		EventSystem.Instance.Add(EEventName.MoveWorldMapToPosition, (Delegate)new Action<Vector>(MoveToPosition));
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.WorldMapDragInertia, (Delegate)new Action<Vector2D>(WorldMapDragInertia));
		EventSystem.Instance.Remove(EEventName.WorldMapPointerDrag, (Delegate)new Action<Vector2D>(OnPointerDrag));
		EventSystem.Instance.Remove(EEventName.WorldMapPointerDown, (Action)OnPointerDown);
		EventSystem.Instance.Remove<float, EMapScaleSetType>(EEventName.WorldMapWheelAxisInput, OnWheelInput);
		EventSystem.Instance.Remove(EEventName.WorldMapJoystickMoveForward, (Delegate)new Action<float>(OnMoveForward));
		EventSystem.Instance.Remove(EEventName.WorldMapJoystickMoveRight, (Delegate)new Action<float>(OnMoveRight));
		EventSystem.Instance.Remove(EEventName.MoveWorldMapToPosition, (Delegate)new Action<Vector>(MoveToPosition));
	}

	public void PushMap(MarkItem markItem, bool bUseTween = true, EClampType clampType = EClampType.ClampToDangerousArea)
	{
		if (UiParams == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "请于根节点挂KuroWorldMapUIParams组件", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			PushMapByUiPosition(markItem.UiPosition, bUseTween, clampType);
		}
	}

	public void PushMapByUiPosition(Vector uiPosition, bool bUseTween = true, EClampType clampType = EClampType.ClampToDangerousArea)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		if (UiParams == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)19, "请于根节点挂KuroWorldMapUIParams组件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		KillPositionTweener();
		double x = uiPosition.X;
		double y = uiPosition.Y;
		FVector2D anchorOffset = WorldMapUiComponent.Map.GetRootItem().GetAnchorOffset();
		double num = x * (double)MapScale + (double)anchorOffset.X;
		double num2 = y * (double)MapScale + (double)anchorOffset.Y;
		float x2 = UiParams.FocusMark_AnchoredPosition.X;
		float y2 = UiParams.FocusMark_AnchoredPosition.Y;
		if (Math.Abs(num - (double)x2) < 9.99999993922529E-09 && Math.Abs(num2 - (double)y2) < 9.99999993922529E-09)
		{
			EventSystem.Instance.Emit(EEventName.WorldMapPositionChanged);
			EventSystem.Instance.Emit(EEventName.WorldMapUpdateMultiMap);
		}
		else
		{
			Vector2D inTarget = Vector2D.Create((0.0 - x) * (double)MapScale + (double)x2, (0.0 - y) * (double)MapScale + (double)y2);
			SetMapPosition(inTarget, bUseTween, clampType, UiParams.TweenTypeEase, UiParams.TweenTime, sendEvent: true, disableDrag: true);
		}
	}

	public void PushMapByUiPositionWithScale(Vector uiPosition, float targetScale, float? tweenTime = null, Nullable tweenEase = null)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		WorldMapUiEntity worldMapUiComponent = WorldMapUiComponent;
		if (UiParams != null && worldMapUiComponent != null)
		{
			KillTweening();
			WorldMapScaleComponent scaleComponent = worldMapUiComponent.ScaleComponent;
			float mapScale = scaleComponent.MapScale;
			FVector2D anchorOffset = worldMapUiComponent.Map.GetRootItem().GetAnchorOffset();
			ScaleFocusFromPosition = Vector2D.Create(uiPosition.X * (double)mapScale + (double)anchorOffset.X, uiPosition.Y * (double)mapScale + (double)anchorOffset.Y);
			ScaleFocusTargetUi = Vector2D.Create(uiPosition.X, uiPosition.Y);
			IsScaleFocusTweening = true;
			if (!scaleComponent.TweenMapScale(targetScale, tweenTime ?? UiParams.TweenTime, tweenEase ?? UiParams.TweenTypeEase, OnScaleFocusFrame, OnScaleFocusTweenComplete))
			{
				ClearScaleFocusState();
				PushMapByUiPosition(uiPosition);
			}
		}
	}

	private void OnScaleFocusFrame(float progress, float scale)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (IsScaleFocusTweening && UiParams != null && ScaleFocusFromPosition != null && ScaleFocusTargetUi != null)
		{
			FVector2D focusMark_AnchoredPosition = UiParams.FocusMark_AnchoredPosition;
			double num = ScaleFocusFromPosition.X + ((double)focusMark_AnchoredPosition.X - ScaleFocusFromPosition.X) * (double)progress;
			double num2 = ScaleFocusFromPosition.Y + ((double)focusMark_AnchoredPosition.Y - ScaleFocusFromPosition.Y) * (double)progress;
			double num3 = num - ScaleFocusTargetUi.X * (double)scale;
			double num4 = num2 - ScaleFocusTargetUi.Y * (double)scale;
			SetMapPosition(Vector2D.Create(num3, num4), bUseTween: false, EClampType.ClampToDangerousArea);
		}
	}

	private void OnScaleFocusTweenComplete()
	{
		ClearScaleFocusState();
		WorldMapUiComponent?.Map?.AutoPilotLine?.RefreshFindPathLine();
		EventSystem.Instance.Emit(EEventName.WorldMapPositionChanged);
		EventSystem.Instance.Emit(EEventName.WorldMapUpdateMultiMap);
	}

	private void ClearScaleFocusState()
	{
		IsScaleFocusTweening = false;
		ScaleFocusFromPosition = null;
		ScaleFocusTargetUi = null;
	}

	private void KillScaleFocusTweener(bool snapToEnd = false)
	{
		if (IsScaleFocusTweening)
		{
			WorldMapScaleComponent worldMapScaleComponent = WorldMapUiComponent?.ScaleComponent;
			if (worldMapScaleComponent != null && worldMapScaleComponent.IsTweeningScale)
			{
				worldMapScaleComponent.KillScaleTween(snapToEnd);
			}
			ClearScaleFocusState();
		}
	}

	public void SetMapPosition(object? inTarget, bool bUseTween, EClampType clampType = EClampType.NotClamp, Nullable tweenEase = null, float? tweenTime = null, bool sendEvent = true, bool disableDrag = false)
	{
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		if (inTarget == null)
		{
			return;
		}
		if (UiParams == null)
		{
			Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "请于根节点挂KuroWorldMapUIParams组件", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Vector2D val = Vector2D.Create();
		Vector2D val2 = (Vector2D)((inTarget is Vector2D) ? inTarget : null);
		if (val2 != null)
		{
			val.DeepCopy(val2);
		}
		else if (inTarget is MarkItem markItem)
		{
			val.X = markItem.UiPosition.X;
			val.Y = markItem.UiPosition.Y;
			val.MultiplyEqual((double)MapScale).UnaryNegation(val);
		}
		Vector2D position = Vector2D.Create(val.X, val.Y);
		val = ClampPosition(position, clampType);
		if (bUseTween)
		{
			FVector2D anchorOffset = WorldMapUiComponent.Map.GetRootItem().GetAnchorOffset();
			FVector2D val3 = val.ToUeVector2D(false);
			if (NearlyPosition(anchorOffset, val3))
			{
				SetMapAnchorOffset(val);
				SendEventAction();
				return;
			}
			KillPositionTweener();
			IsDragDisabled = disableDrag;
			IsTweening = true;
			TweenTargetInner = val;
			PositionTweener = ULTweenBPLibrary.Vector2To((UObject)(object)GlobalData.World, TweenerDelegate, anchorOffset, val3, tweenTime.GetValueOrDefault(), 0f, tweenEase.GetValueOrDefault());
			PositionTweener.OnCompleteCallBack.Bind((Action)(() =>
			{
				TweenTargetInner = null;
				IsTweening = false;
				IsDragDisabled = false;
				SendEventAction();
			}));
		}
		else
		{
			SetMapAnchorOffset(val);
			if (sendEvent)
			{
				SendEventAction();
			}
		}
		void SendEventAction()
		{
			EventSystem.Instance.Emit(EEventName.WorldMapPositionChanged);
			if (!IsTweening)
			{
				EventSystem.Instance.Emit(EEventName.WorldMapUpdateMultiMap);
			}
		}
	}

	public void SetMapPositionCauseByScaling(Vector2D focusPosition, Vector2D? targetPosition, EClampType clampType = EClampType.NotClamp)
	{
		bool isTweeningMove = IsTweeningMove;
		KillTweening();
		SetMapPosition(focusPosition, bUseTween: false, clampType);
		if (targetPosition != null)
		{
			SetMapPosition(targetPosition, isTweeningMove, clampType);
		}
	}

	public void FocusPlayer(Vector2D playerPosition, bool bUseTween = false, EClampType clampType = EClampType.NotClamp)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create();
		playerPosition.Multiply((double)MapScale, val).UnaryNegation(val);
		SetMapPosition(val, bUseTween, clampType, UiParams.TweenTypeEase, UiParams.TweenTime, sendEvent: true, disableDrag: true);
	}

	public void TickMoveDirty()
	{
		if (IsMoveForwardDirty || IsMoveRightDirty)
		{
			Vector2D val = Vector2D.Create((IVector2D)(object)MapUiPosition);
			float moveSpeedMultiplier = GetMoveSpeedMultiplier();
			if (IsMoveForwardDirty)
			{
				val.AdditionEqual(ForwardVector.MultiplyEqual((double)moveSpeedMultiplier));
				IsMoveForwardDirty = false;
			}
			if (IsMoveRightDirty)
			{
				val.AdditionEqual(RightVector.MultiplyEqual((double)moveSpeedMultiplier));
				IsMoveRightDirty = false;
			}
			SetMapPosition(val, bUseTween: false, EClampType.ClampToDangerousArea);
		}
	}

	private void SetMapAnchorOffset(Vector2D targetPosition)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		WorldMapUiComponent.Map.GetRootItem().SetAnchorOffset(targetPosition.ToUeVector2D(false));
		MapUiPositionInner = targetPosition;
		SyncUnlockFogAnchorItemPosition(targetPosition);
	}

	private void SyncUnlockFogAnchorItemPosition(Vector2D mapPosition)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Vector2D val = Vector2D.Create(mapPosition.X, mapPosition.Y);
		BaseMap? map = WorldMapUiComponent.Map;
		float mapScale = WorldMapModel.Instance.MapScale;
		val.DivisionEqual((double)mapScale);
		val.UnaryNegation(val);
		map.FogUnlockAnchorItem.SetAnchorOffset(val.ToUeVector2D(false));
	}

	private bool NearlyPosition(FVector2D srcPosition, FVector2D dstPosition)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (MathUtils.Instance.IsNearlyEqual((double)srcPosition.X, (double)dstPosition.X, (double?)null))
		{
			return MathUtils.Instance.IsNearlyEqual((double)srcPosition.Y, (double)dstPosition.Y, (double?)null);
		}
		return false;
	}

	private static double ClampOrCenter(double value, double min, double max)
	{
		if (!(min > max))
		{
			return MathCommon.Clamp(value, min, max);
		}
		return (min + max) / 2.0;
	}

	private Vector2D ClampPosition(Vector2D position, EClampType type, bool dontNew = false)
	{
		double num = position.X;
		double num2 = position.Y;
		switch (type)
		{
		case EClampType.ClampToSafeArea:
		{
			IArea safeAreaSize = SafeAreaSize;
			num = ClampOrCenter(position.X, safeAreaSize.MinX, safeAreaSize.MaxX);
			num2 = ClampOrCenter(position.Y, safeAreaSize.MinY, safeAreaSize.MaxY);
			break;
		}
		case EClampType.ClampToDangerousArea:
		{
			IArea dangerousAreaSize = DangerousAreaSize;
			num = ClampOrCenter(position.X, dangerousAreaSize.MinX, dangerousAreaSize.MaxX);
			num2 = ClampOrCenter(position.Y, dangerousAreaSize.MinY, dangerousAreaSize.MaxY);
			break;
		}
		}
		Vector2D val = position;
		if (dontNew || type == EClampType.NotClamp)
		{
			val.X = num;
			val.Y = num2;
		}
		else
		{
			val = Vector2D.Create(num, num2);
		}
		return WorldMapUiComponent?.WorldMapExtraUiPanelComponent?.CurrentPanel?.ClampMapPosition(val, MapScale) ?? val;
	}

	private void KillPositionTweener(bool callComplete = false)
	{
		ULTweener? positionTweener = PositionTweener;
		if (positionTweener != null && ((UnrealObject)positionTweener).IsValid())
		{
			PositionTweener.Kill(callComplete);
			PositionTweener = null;
		}
		TweenTargetInner = null;
		IsTweening = false;
		IsDragDisabled = false;
	}

	private void OnTweenUpdate(FVector2D value)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		Vector2D inTarget = Vector2D.Create((IVector2D)(object)value);
		SetMapPosition(inTarget, bUseTween: false, EClampType.ClampToDangerousArea);
	}

	private void WorldMapDragInertia(Vector2D speed)
	{
		WorldMapUiEntity? worldMapUiComponent = WorldMapUiComponent;
		if (worldMapUiComponent == null || worldMapUiComponent.WorldMapExtraUiPanelComponent?.IsEnableDragInertia != false)
		{
			Vector2D val = Vector2D.Create();
			speed.Multiply((double)UiParams.TweenTime, val);
			Vector2D inTarget = Vector2D.Create((IVector2D)(object)MapUiPosition).AdditionEqual(val);
			SetMapPosition(inTarget, bUseTween: true, EClampType.ClampToSafeArea, (LTweenEase)2, ConfigCommonParamById.GetFloatConfig("MapDragInertiaTime").GetValueOrDefault());
		}
	}

	private void OnPointerDown()
	{
		if (!IsDragMoveDisabled)
		{
			KillPositionTweener(callComplete: true);
		}
	}

	private void OnWheelInput(float f, EMapScaleSetType eMapScaleSetType)
	{
	}

	private void OnPointerDrag(Vector2D delta)
	{
		if (!IsDragMoveDisabled)
		{
			MoveByDelta(delta);
		}
	}

	private void OnMoveForward(float delta)
	{
		ForwardVector.Y = delta;
		IsMoveForwardDirty = true;
	}

	private void OnMoveRight(float delta)
	{
		RightVector.X = delta;
		IsMoveRightDirty = true;
	}

	private void MoveToPosition(Vector worldPosition)
	{
		Vector2D val = MapUtil.WorldPosition2UiPosition2D(Vector2D.Create(worldPosition.X, worldPosition.Y));
		float mapScale = WorldMapModel.Instance.MapScale;
		val.UnaryNegation(val);
		val.MultiplyEqual((double)mapScale);
		SetMapPosition(val, bUseTween: false, EClampType.ClampToDangerousArea);
	}

	private void MoveByDelta(Vector2D delta)
	{
		Vector2D val = Vector2D.Create((IVector2D)(object)MapUiPosition);
		SetMapPosition(val.AdditionEqual(delta), bUseTween: false, EClampType.ClampToDangerousArea);
	}

	private float GetMoveSpeedMultiplier()
	{
		WorldMapModel instance = WorldMapModel.Instance;
		float num = ConfigCommonParamById.GetFloatConfig("MapDragSpeedMultiplier") ?? 1f;
		float num2 = instance.MapScaleMax - instance.MapScaleMin;
		if (num2 > 0f)
		{
			return (instance.MapScale - instance.MapScaleMin) * (1f - num) / num2 + num;
		}
		return 1f;
	}
}
