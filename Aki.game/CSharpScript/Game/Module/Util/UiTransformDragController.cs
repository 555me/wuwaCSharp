using System;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class UiTransformDragController
{
	private UUIDraggableComponent? Draggable;

	private UUIItem? TargetItem;

	private UUIItem? ScaleItem;

	private float ScaleItemBaseWidth;

	private float ScaleItemBaseHeight;

	private AUIBaseActor? BoundActor;

	private const float DefaultMinScale = 0.5f;

	private const float DefaultMaxScale = 3f;

	public float MinScale = 0.5f;

	public float MaxScale = 3f;

	private UUIButtonComponent? TransformButton;

	private bool SupportRotate;

	private Nullable DragGrabOffset;

	private Nullable TransformStartDir;

	private double TransformStartDistance;

	private double TransformStartScale;

	private float TransformStartAngle;

	private FVector TransformPlaneNormal;

	private float CurrentAngle;

	private float CurrentScale = 1f;

	private bool Enabled = true;

	public bool IsEnabled => Enabled;

	private UUIItem? ScaleTarget => ScaleItem ?? TargetItem;

	public void Init(UUIDraggableComponent draggable, AUIBaseActor? boundActor = null)
	{
		Draggable = draggable;
		TargetItem = ((ULGUIBehaviour)draggable).GetRootComponent();
		BoundActor = boundActor;
	}

	public void SetScaleRange(float minScale, float maxScale)
	{
		MinScale = ((minScale > 0f) ? minScale : 0.5f);
		MaxScale = ((maxScale > 0f) ? maxScale : 3f);
		if (MinScale >= MaxScale)
		{
			MinScale = 0.5f;
			MaxScale = 3f;
		}
	}

	public void SetScaleItem(UUIItem? scaleItem)
	{
		ScaleItem = scaleItem;
		RefreshScaleBaseSize();
	}

	public void RefreshScaleBaseSize()
	{
		UUIItem scaleTarget = ScaleTarget;
		if (scaleTarget != null)
		{
			ScaleItemBaseWidth = scaleTarget.Width;
			ScaleItemBaseHeight = scaleTarget.Height;
			CurrentScale = 1f;
		}
	}

	private void ApplyScale(double scale)
	{
		UUIItem scaleTarget = ScaleTarget;
		if (scaleTarget != null && !(ScaleItemBaseWidth <= 0f) && !(ScaleItemBaseHeight <= 0f))
		{
			CurrentScale = (float)scale;
			scaleTarget.SetWidth(ScaleItemBaseWidth * CurrentScale);
			scaleTarget.SetHeight(ScaleItemBaseHeight * CurrentScale);
		}
	}

	public void SetBoundActor(AUIBaseActor? boundActor)
	{
		BoundActor = boundActor;
	}

	public void EnableDrag()
	{
		if (Draggable != null)
		{
			Draggable.OnPointerBeginDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragBegin);
			Draggable.OnPointerDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDrag);
			Draggable.OnPointerEndDragCallBack.Bind((Action<ULGUIPointerEventData>)OnDragEnd);
		}
	}

	public void BindTransformButton(UUIButtonComponent btn, bool supportRotate)
	{
		TransformButton = btn;
		SupportRotate = supportRotate;
		btn.OnPointerBeginDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnTransformBegin);
		btn.OnPointerDragCallBack.Bind((Func<ULGUIPointerEventData, bool>)OnTransformDrag);
	}

	public void SetEnabled(bool enabled)
	{
		Enabled = enabled;
		UUIDraggableComponent? draggable = Draggable;
		if (draggable != null)
		{
			((ULGUIBehaviour)draggable).SetEnable(enabled);
		}
		UUIItem? targetItem = TargetItem;
		if (targetItem != null)
		{
			targetItem.SetRaycastTarget(enabled);
		}
		UUIButtonComponent? transformButton = TransformButton;
		if (transformButton != null)
		{
			((UUISelectableComponent)transformButton).SetSelfInteractive(enabled);
		}
		if (!enabled)
		{
			DragGrabOffset = null;
			TransformStartDir = null;
		}
	}

	public void ChangeScaleByDelta(float delta)
	{
		if (ScaleTarget != null && delta != 0f)
		{
			ApplyScale(MathCommon.Clamp(CurrentScale + delta, MinScale, MaxScale));
		}
	}

	public void MoveByDelta(float deltaX, float deltaY)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		if (Enabled && TargetItem != null && (deltaX != 0f || deltaY != 0f))
		{
			FVector relativeLocation = ((USceneComponent)TargetItem).RelativeLocation;
			FVectorDouble location = new FVectorDouble(ref relativeLocation);
			location.X += deltaX;
			location.Y += deltaY;
			FVectorDouble val = ClampBound(location);
			TargetItem.SetUIRelativeLocation(new FVector((float)val.X, (float)val.Y, (float)val.Z));
		}
	}

	public void Mirror()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		UUIItem scaleTarget = ScaleTarget;
		if (scaleTarget != null)
		{
			FVector relativeScale3D = ((USceneComponent)scaleTarget).RelativeScale3D;
			relativeScale3D.X = 0f - relativeScale3D.X;
			scaleTarget.SetUIItemScale(relativeScale3D);
		}
	}

	private void OnDragBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Enabled && eventData != null && TargetItem != null)
		{
			FVector val = WorldToParentLocal(eventData.GetWorldPointInPlane());
			FVector relativeLocation = ((USceneComponent)TargetItem).RelativeLocation;
			DragGrabOffset = (ref relativeLocation) - (ref val);
		}
	}

	private void OnDrag(ULGUIPointerEventData? eventData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (Enabled && eventData != null && TargetItem != null && DragGrabOffset.HasValue)
		{
			FVector val = WorldToParentLocal(eventData.GetWorldPointInPlane());
			FVector value = DragGrabOffset.Value;
			FVector val2 = (ref val) + (ref value);
			FVectorDouble val3 = ClampBound(new FVectorDouble(ref val2));
			TargetItem.SetUIRelativeLocation(new FVector((float)val3.X, (float)val3.Y, (float)val3.Z));
		}
	}

	private void OnDragEnd(ULGUIPointerEventData? eventData)
	{
		DragGrabOffset = null;
	}

	private FVector WorldToParentLocal(FVector worldPoint)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIItem parentAsUIItem = TargetItem.GetParentAsUIItem();
		if (parentAsUIItem == null)
		{
			return worldPoint;
		}
		FTransform val = ((USceneComponent)parentAsUIItem).K2_GetComponentToWorld();
		return val.InverseTransformPosition(ref worldPoint);
	}

	private FVectorDouble ClampBound(FVectorDouble location)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		UUIItem scaleTarget = ScaleTarget;
		if (TargetItem == null || scaleTarget == null || BoundActor == null)
		{
			return location;
		}
		FVector2D pivot = TargetItem.GetPivot();
		UUIItem uIItem = BoundActor.GetUIItem();
		float num = uIItem.Width / 2f;
		float num2 = uIItem.Height / 2f;
		float width = scaleTarget.Width;
		float height = scaleTarget.Height;
		float num3 = 0f - num + width * pivot.X;
		float num4 = num - width * (1f - pivot.X);
		float num5 = 0f - num2 + height * pivot.Y;
		float num6 = num2 - height * (1f - pivot.Y);
		location.X = MathCommon.Clamp(location.X, (double)num3, (double)num4);
		location.Y = MathCommon.Clamp(location.Y, (double)num5, (double)num6);
		return location;
	}

	private bool OnTransformBegin(ULGUIPointerEventData? eventData)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled || eventData == null || TargetItem == null)
		{
			return true;
		}
		FVectorDouble val = ((UActorComponent)TargetItem).GetOwner().D_K2_GetActorLocation();
		FVector worldPointInPlane = eventData.GetWorldPointInPlane();
		TransformPlaneNormal = eventData.worldNormal;
		TransformStartDir = new FVector(worldPointInPlane.X - (float)val.X, worldPointInPlane.Y - (float)val.Y, worldPointInPlane.Z - (float)val.Z);
		TransformStartDistance = MathUtils.Instance.VectorDistance((IVector)(object)val, (IVector)(object)worldPointInPlane);
		TransformStartScale = CurrentScale;
		TransformStartAngle = CurrentAngle;
		return true;
	}

	private bool OnTransformDrag(ULGUIPointerEventData? eventData)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		if (!Enabled || eventData == null || TargetItem == null || !TransformStartDir.HasValue || TransformStartDistance <= 9.99999993922529E-09)
		{
			return true;
		}
		FVectorDouble val = ((UActorComponent)TargetItem).GetOwner().D_K2_GetActorLocation();
		FVector worldPointInPlane = eventData.GetWorldPointInPlane();
		double num = MathUtils.Instance.VectorDistance((IVector)(object)val, (IVector)(object)worldPointInPlane);
		ApplyScale(MathCommon.Clamp(TransformStartScale * num / TransformStartDistance, (double)MinScale, (double)MaxScale));
		if (SupportRotate)
		{
			FVector val2 = new FVector(worldPointInPlane.X - (float)val.X, worldPointInPlane.Y - (float)val.Y, worldPointInPlane.Z - (float)val.Z);
			float num2 = (float)MathUtils.Instance.SignedAngleOnPlaneDeg((IVector)(object)TransformStartDir.Value, (IVector)(object)val2, (IVector)(object)TransformPlaneNormal);
			CurrentAngle = TransformStartAngle + num2;
			UUIItem? targetItem = TargetItem;
			FRotator val3 = Rotator.Create(0f, CurrentAngle, 0f).ToUeRotator();
			targetItem.SetUIRelativeRotation(ref val3);
		}
		return true;
	}

	public void Dispose()
	{
		if (Draggable != null)
		{
			((FScriptDelegate)Draggable.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)Draggable.OnPointerDragCallBack).Unbind();
			((FScriptDelegate)Draggable.OnPointerEndDragCallBack).Unbind();
		}
		if (TransformButton != null)
		{
			((FScriptDelegate)TransformButton.OnPointerBeginDragCallBack).Unbind();
			((FScriptDelegate)TransformButton.OnPointerDragCallBack).Unbind();
		}
		Draggable = null;
		TargetItem = null;
		ScaleItem = null;
		ScaleItemBaseWidth = 0f;
		ScaleItemBaseHeight = 0f;
		CurrentScale = 1f;
		BoundActor = null;
		TransformButton = null;
		DragGrabOffset = null;
		TransformStartDir = null;
	}
}
