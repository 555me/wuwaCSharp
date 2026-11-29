using Aki.Config;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Capability;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.Capability;

public class ScreenPositionTraceCapability(ICapabilityGameObject? ownerGameObject = null) : CSharpScript.Game.Capability.Capability(ownerGameObject)
{
	private FVector2D ScreenPosition = new FVector2D();

	private FVector WorldPosition = new FVector();

	private FVector WorldDirection = new FVector();

	private UTraceLineElement? LineTrace;

	private Vector LocationOffset = Vector.Create();

	public float TraceOffset = 50000f;

	private UKuroHitResult HoverHitResult = new UKuroHitResult();

	private Vector HoverScreenPos = Vector.Create();

	public override void Setup()
	{
	}

	public override void PreTick(float deltaMilliseconds)
	{
	}

	public override void TickActive(float deltaMilliseconds)
	{
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		DraggableHoverStateData draggableHoverStateData = OwnerGameObject?.GetCapabilityData<DraggableHoverStateData>(typeof(DraggableHoverStateData));
		if (draggableHoverStateData == null)
		{
			return;
		}
		SplineConstrainedDragModel instance = SplineConstrainedDragModel.Instance;
		if (instance == null)
		{
			draggableHoverStateData.HasResult = false;
			draggableHoverStateData.HoveredActorKey = null;
			return;
		}
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			draggableHoverStateData.HasResult = false;
			draggableHoverStateData.HoveredActorKey = null;
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if (!((APlayerController)characterController).GetMousePosition(ref num, ref num2))
		{
			draggableHoverStateData.HasResult = false;
			draggableHoverStateData.HoveredActorKey = null;
			return;
		}
		HoverScreenPos.X = num;
		HoverScreenPos.Y = num2;
		HoverScreenPos.Z = 0.0;
		UKuroHitResult outHitResult = HoverHitResult;
		bool hitResultAtScreenPosition = GetHitResultAtScreenPosition(HoverScreenPos, ref outHitResult, "ScreenPositionTraceCapability.TickActiveHover");
		draggableHoverStateData.HasResult = true;
		if (!hitResultAtScreenPosition)
		{
			draggableHoverStateData.HoveredActorKey = null;
			return;
		}
		UKuroHitResult val = outHitResult;
		if (val.Actors.Num() == 0)
		{
			draggableHoverStateData.HoveredActorKey = null;
			return;
		}
		string[] array = UKismetSystemLibrary.GetPathName((UObject)(object)TWeakObjectPtr<AActor>.op_Implicit(val.Actors.Get(0))).Split('.');
		if (array.Length < 3)
		{
			draggableHoverStateData.HoveredActorKey = null;
			return;
		}
		string text = array[1] + "." + array[2];
		if (instance.GetKuroSplineConstrainedDrag(text) == null)
		{
			draggableHoverStateData.HoveredActorKey = null;
		}
		else
		{
			draggableHoverStateData.HoveredActorKey = text;
		}
	}

	public override bool ShouldActivate()
	{
		return true;
	}

	public override bool ShouldDeactivate()
	{
		return false;
	}

	public override void OnActivated()
	{
		Activate();
	}

	public override void OnDeactivated()
	{
		Deactivate();
		DraggableHoverStateData draggableHoverStateData = OwnerGameObject?.GetCapabilityData<DraggableHoverStateData>(typeof(DraggableHoverStateData));
		if (draggableHoverStateData != null)
		{
			draggableHoverStateData.HasResult = false;
			draggableHoverStateData.HoveredActorKey = null;
		}
	}

	public override void Activate()
	{
		float? floatConfig = ConfigCommonParamById.GetFloatConfig("ScreenPositionTraceOffset");
		if (floatConfig.HasValue)
		{
			TraceOffset = floatConfig.Value;
		}
		GetLineTrace(bIsSingle: true, (ETraceTypeQuery)5);
	}

	public override void Deactivate()
	{
		UTraceLineElement? lineTrace = LineTrace;
		if (lineTrace != null)
		{
			((UTraceBaseElement)lineTrace).Dispose();
		}
		LineTrace = null;
	}

	public UTraceLineElement? GetLineTrace(bool bIsSingle = true, ETraceTypeQuery queryType = (ETraceTypeQuery)5)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		if (LineTrace == null)
		{
			InitLineTraceInternal(queryType, bIsSingle);
		}
		return LineTrace;
	}

	private void InitLineTraceInternal(ETraceTypeQuery queryType, bool bIsSingle = true)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).bIsSingle = bIsSingle;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).SetTraceTypeQuery(queryType);
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)LineTrace).ActorsToIgnore.Empty(true);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearRed);
	}

	public bool GetHitResultAtScreenPosition(Vector screenPosition, ref UKuroHitResult outHitResult, string reason)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return false;
		}
		ScreenPosition.Set((float)screenPosition.X, (float)screenPosition.Y);
		if (!UGameplayStatics.DeprojectScreenToWorld((APlayerController)(object)characterController, ref ScreenPosition, ref WorldPosition, ref WorldDirection))
		{
			return false;
		}
		Vector locationOffset = LocationOffset;
		FVector val = ((AController)characterController).GetViewTarget().K2_GetActorLocation();
		FVectorDouble val2 = FVectorDouble.op_Implicit(ref val);
		locationOffset.DeepCopy(ref val2);
		CameraController.Instance.MainModel.CameraLocation.Subtraction(LocationOffset, LocationOffset);
		Vector commonStartLocation = TraceElementModel.Instance.CommonStartLocation;
		val2 = FVectorDouble.op_Implicit(ref WorldPosition);
		commonStartLocation.DeepCopy(ref val2);
		commonStartLocation.Addition(LocationOffset, commonStartLocation);
		Vector commonEndLocation = TraceElementModel.Instance.CommonEndLocation;
		ref FVector worldPosition = ref WorldPosition;
		val = (ref WorldDirection) * TraceOffset;
		FVector val3 = (ref worldPosition) + (ref val);
		val2 = FVectorDouble.op_Implicit(ref val3);
		commonEndLocation.DeepCopy(ref val2);
		commonEndLocation.Addition(LocationOffset, commonEndLocation);
		UTraceLineElement lineTrace = GetLineTrace(bIsSingle: true, (ETraceTypeQuery)5);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)commonStartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)commonEndLocation);
		if (!TraceElementCommon.Instance.LineTrace(lineTrace, "GetHitResultAtScreenPosition: " + reason))
		{
			((UTraceBaseElement)lineTrace).ClearCacheData(false);
			return false;
		}
		outHitResult = ((UTraceBaseElement)lineTrace).HitResult;
		return true;
	}
}
