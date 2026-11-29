using System;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game;
using UnrealEngine;

public class TargetSelectionGroundSelector
{
	private const string PROFILE_KEY_FORWARD = "TargetSelectionGroundSelector_Forward";

	private const string PROFILE_KEY_CIRCLE = "TargetSelectionGroundSelector_Circle";

	private const string PROFILE_KEY_DOWN = "TargetSelectionGroundSelector_Down";

	private const double MIN_HORIZONTAL_FORWARD_SIZE_SQUARED = 0.0001;

	private const double CIRCLE_RAY_ANGLE_STEP_DEG = 22.5;

	private const int BINARY_SEARCH_ITERATION = 8;

	private UTraceLineElement? ForwardTraceElement;

	private UTraceLineElement? CircleRayTraceElement;

	private UTraceLineElement? DownTraceElement;

	private UTraceLineElement? CameraRayTraceElement;

	private const double CAMERA_RAY_LENGTH_SCALE = 2.0;

	private FVectorDouble TmpCameraRayStart = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble TmpCameraRayEnd = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble TmpCandidate = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble TmpRayEnd = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble TmpDetectPoint = new FVectorDouble(0.0, 0.0, 0.0);

	private FVectorDouble TmpDownEnd = new FVectorDouble(0.0, 0.0, 0.0);

	private Vector TmpHitLocation = Vector.Create();

	private FVectorDouble HorizontalForward = new FVectorDouble(0.0, 0.0, 0.0);

	private Entity OwnerEntity;

	public TargetSelectionGroundSelector(Entity ownerEntity)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00df: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		OwnerEntity = ownerEntity;
	}

	public bool SelectGroundLocation(STargetSelectionConfig config, ref FVectorDouble outLocation)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = OwnerEntity.GetComponent<BaseActorComponent>();
		AActor val = component?.Owner;
		if (component == null || val == null || !((UnrealObject)val).IsValid())
		{
			return false;
		}
		FVectorDouble val2 = val.D_K2_GetActorLocation();
		if (!UpdateHorizontalForward(val))
		{
			return false;
		}
		float scaledRadius = component.ScaledRadius;
		double x = val2.X;
		double y = val2.Y;
		double z = val2.Z;
		double x2 = HorizontalForward.X;
		double y2 = HorizontalForward.Y;
		double forwardDistance = ResolveForwardDistanceByCamera(val, val2, config);
		double num = ResolveUpperDistance(val, val2, forwardDistance);
		double num2 = 0.0;
		if (!IsCircleBlockedAt(val, x + x2 * num, y + y2 * num, z, scaledRadius))
		{
			num2 = num;
		}
		else
		{
			double num3 = 0.0;
			double num4 = num;
			for (int i = 0; i < 8; i++)
			{
				double num5 = (num3 + num4) * 0.5;
				if (IsCircleBlockedAt(val, x + x2 * num5, y + y2 * num5, z, scaledRadius))
				{
					num4 = num5;
				}
				else
				{
					num3 = num5;
				}
			}
			num2 = num3;
		}
		TmpDetectPoint.X = x + x2 * num2;
		TmpDetectPoint.Y = y + y2 * num2;
		TmpDetectPoint.Z = z;
		return TraceGround(val, TmpDetectPoint, config.GroundTraceHeight, ref outLocation);
	}

	private double ResolveForwardDistanceByCamera(AActor ownerActor, FVectorDouble startLocation, STargetSelectionConfig config)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		float groundForwardDistance = config.GroundForwardDistance;
		APlayerCameraManager characterCameraManager = Global.CharacterCameraManager;
		if (characterCameraManager == null || !((UnrealObject)characterCameraManager).IsValid())
		{
			return groundForwardDistance;
		}
		FVectorDouble val = ((AActor)characterCameraManager).D_K2_GetActorLocation();
		FVector actorForwardVector = ((AActor)characterCameraManager).GetActorForwardVector();
		double num = (double)groundForwardDistance * 2.0;
		TmpCameraRayStart.X = val.X;
		TmpCameraRayStart.Y = val.Y;
		TmpCameraRayStart.Z = val.Z;
		TmpCameraRayEnd.X = val.X + (double)actorForwardVector.X * num;
		TmpCameraRayEnd.Y = val.Y + (double)actorForwardVector.Y * num;
		TmpCameraRayEnd.Z = val.Z + (double)actorForwardVector.Z * num;
		UTraceLineElement cameraRayTraceElement = GetCameraRayTraceElement();
		((UTraceBaseElement)cameraRayTraceElement).WorldContextObject = (UObject)(object)ownerActor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)cameraRayTraceElement, (IVector)(object)TmpCameraRayStart);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)cameraRayTraceElement, (IVector)(object)TmpCameraRayEnd);
		UKuroHitResult val2 = (TraceElementCommon.Instance.LineTrace(cameraRayTraceElement, "TargetSelectionGroundSelector_Forward") ? ((UTraceBaseElement)cameraRayTraceElement).HitResult : null);
		if (val2 == null || !val2.bBlockingHit)
		{
			return groundForwardDistance;
		}
		TraceElementCommon.Instance.GetHitLocation(val2, 0, (IVector)(object)TmpHitLocation);
		double num2 = TmpHitLocation.X - startLocation.X;
		double num3 = TmpHitLocation.Y - startLocation.Y;
		return Math.Min(Math.Sqrt(num2 * num2 + num3 * num3), groundForwardDistance);
	}

	public void Clear()
	{
		ForwardTraceElement = null;
		CircleRayTraceElement = null;
		DownTraceElement = null;
		CameraRayTraceElement = null;
	}

	private double ResolveUpperDistance(AActor ownerActor, FVectorDouble startLocation, double forwardDistance)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		TmpDetectPoint.X = startLocation.X + HorizontalForward.X * forwardDistance;
		TmpDetectPoint.Y = startLocation.Y + HorizontalForward.Y * forwardDistance;
		TmpDetectPoint.Z = startLocation.Z;
		UTraceLineElement forwardTraceElement = GetForwardTraceElement();
		((UTraceBaseElement)forwardTraceElement).WorldContextObject = (UObject)(object)ownerActor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)forwardTraceElement, (IVector)(object)startLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)forwardTraceElement, (IVector)(object)TmpDetectPoint);
		UKuroHitResult val = (TraceElementCommon.Instance.LineTrace(forwardTraceElement, "TargetSelectionGroundSelector_Forward") ? ((UTraceBaseElement)forwardTraceElement).HitResult : null);
		if (val == null || !val.bBlockingHit)
		{
			return forwardDistance;
		}
		return val.DistanceArray.Get(0);
	}

	private bool IsCircleBlockedAt(AActor ownerActor, double cx, double cy, double cz, double radius)
	{
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		UTraceLineElement circleRayTraceElement = GetCircleRayTraceElement();
		((UTraceBaseElement)circleRayTraceElement).WorldContextObject = (UObject)(object)ownerActor;
		TmpCandidate.X = cx;
		TmpCandidate.Y = cy;
		TmpCandidate.Z = cz;
		int num = Math.Max(1, (int)Math.Round(16.0));
		for (int i = 0; i < num; i++)
		{
			double num2 = (double)i * 22.5 * Math.PI / 180.0;
			TmpRayEnd.X = cx + Math.Cos(num2) * radius;
			TmpRayEnd.Y = cy + Math.Sin(num2) * radius;
			TmpRayEnd.Z = cz;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)circleRayTraceElement, (IVector)(object)TmpCandidate);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)circleRayTraceElement, (IVector)(object)TmpRayEnd);
			if (TraceElementCommon.Instance.LineTrace(circleRayTraceElement, "TargetSelectionGroundSelector_Circle"))
			{
				UKuroHitResult hitResult = ((UTraceBaseElement)circleRayTraceElement).HitResult;
				if (hitResult != null && hitResult.bBlockingHit)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool UpdateHorizontalForward(AActor ownerActor)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		FVector actorForwardVector = ((AActor)Global.CharacterCameraManager).GetActorForwardVector();
		float x = actorForwardVector.X;
		float y = actorForwardVector.Y;
		float num = x * x + y * y;
		if ((double)num <= 0.0001)
		{
			FVector actorForwardVector2 = ownerActor.GetActorForwardVector();
			x = actorForwardVector2.X;
			y = actorForwardVector2.Y;
			num = x * x + y * y;
			if ((double)num <= 0.0001)
			{
				return false;
			}
		}
		double num2 = 1.0 / Math.Sqrt(num);
		HorizontalForward.X = (double)x * num2;
		HorizontalForward.Y = (double)y * num2;
		HorizontalForward.Z = 0.0;
		return true;
	}

	private bool TraceGround(AActor ownerActor, FVectorDouble fromPoint, double traceHeight, ref FVectorDouble outLocation)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		TmpDownEnd.X = fromPoint.X;
		TmpDownEnd.Y = fromPoint.Y;
		TmpDownEnd.Z = fromPoint.Z - traceHeight;
		UTraceLineElement downTraceElement = GetDownTraceElement();
		((UTraceBaseElement)downTraceElement).WorldContextObject = (UObject)(object)ownerActor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)downTraceElement, (IVector)(object)fromPoint);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)downTraceElement, (IVector)(object)TmpDownEnd);
		UKuroHitResult val = (TraceElementCommon.Instance.LineTrace(downTraceElement, "TargetSelectionGroundSelector_Down") ? ((UTraceBaseElement)downTraceElement).HitResult : null);
		if (val == null || !val.bBlockingHit)
		{
			return false;
		}
		TraceElementCommon.Instance.GetHitLocation(val, 0, (IVector)(object)TmpHitLocation);
		outLocation.X = TmpHitLocation.X;
		outLocation.Y = TmpHitLocation.Y;
		outLocation.Z = TmpHitLocation.Z;
		return true;
	}

	private UTraceLineElement GetForwardTraceElement()
	{
		if (ForwardTraceElement == null)
		{
			ForwardTraceElement = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)ForwardTraceElement).bIsSingle = true;
			((UTraceBaseElement)ForwardTraceElement).bIgnoreSelf = true;
			ApplyDetectableObjectTypes((UTraceBaseElement)(object)ForwardTraceElement);
		}
		return ForwardTraceElement;
	}

	private UTraceLineElement GetCircleRayTraceElement()
	{
		if (CircleRayTraceElement == null)
		{
			CircleRayTraceElement = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)CircleRayTraceElement).bIsSingle = true;
			((UTraceBaseElement)CircleRayTraceElement).bIgnoreSelf = true;
			ApplyDetectableObjectTypes((UTraceBaseElement)(object)CircleRayTraceElement);
		}
		return CircleRayTraceElement;
	}

	private UTraceLineElement GetDownTraceElement()
	{
		if (DownTraceElement == null)
		{
			DownTraceElement = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)DownTraceElement).bIsSingle = true;
			((UTraceBaseElement)DownTraceElement).bIgnoreSelf = true;
			ApplyDetectableObjectTypes((UTraceBaseElement)(object)DownTraceElement);
		}
		return DownTraceElement;
	}

	private UTraceLineElement GetCameraRayTraceElement()
	{
		if (CameraRayTraceElement == null)
		{
			CameraRayTraceElement = UE.NewObject<UTraceLineElement>((UnrealUObject)null, (string)null, (EObjectFlags)0);
			((UTraceBaseElement)CameraRayTraceElement).bIsSingle = true;
			((UTraceBaseElement)CameraRayTraceElement).bIgnoreSelf = true;
			ApplyDetectableObjectTypes((UTraceBaseElement)(object)CameraRayTraceElement);
		}
		return CameraRayTraceElement;
	}

	private static void ApplyDetectableObjectTypes(UTraceBaseElement element)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		TArray<TEnumAsByte<EObjectTypeQuery>> val = new TArray<TEnumAsByte<EObjectTypeQuery>>();
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldDynamic));
		val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStaticIgnoreBullet));
		element.SetObjectTypesQuery(ref val);
	}
}
