using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Portal;
using CSharpScript.Core.Common;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using UnrealEngine;

namespace CSharpScript.Game.Utils;

public class PortalUtils : Singleton
{
	private const float PORTAL_DEBUG_DURATION = 5f;

	private const float PORTAL_CAPTURE_DEBUG_DURATION = 0f;

	private const float PORTAL_DEBUG_THICKNESS = 2f;

	private const float PORTAL_DEBUG_AXIS_SCALE = 80f;

	private const float PORTAL_DEBUG_ARROW_SCALE = 120f;

	private const float GROUND_FIX_LIFT_DISTANCE = 25f;

	private const float GROUND_FIX_MIN_TRACE_DISTANCE = 25f;

	private const float CAPTURE_MIN_TAN_HALF_FOV = 0.0001f;

	private const double CAPTURE_MIN_HALF_TAN = 0.0001;

	private readonly FTransformDouble PortalRotateTf;

	private readonly Vector TempTargetTfUpVec;

	private readonly Vector TempSourceForwardVec;

	private readonly Vector TempSourceRightVec;

	private readonly Vector TempMappedForwardVec;

	private readonly Vector TempMappedRightVec;

	private readonly Vector TempProjectedForwardVec;

	private readonly Vector TempProjectedRightVec;

	private readonly Vector TempNewForwardVec;

	private readonly Vector TempProjectionScratch;

	private readonly Vector TempMapFromOffsetDirVec;

	private readonly Vector TempMappedOffsetDirVec;

	private readonly Vector TempOffsetDirOnUpPlaneVec;

	private readonly Vector TempOffsetVec;

	private readonly Vector TempGroundFixGravityDir;

	private readonly Vector TempGroundFixPortalOutLocation;

	private readonly Vector TempGroundFixMapToLocation;

	private readonly Vector TempGroundFixOffsetVec;

	private readonly Vector TempGroundFixGravityProjection;

	private readonly Vector TempGroundFixTraceStart;

	private readonly Vector TempGroundFixTraceEnd;

	private readonly Vector TempGroundFixHitPoint;

	private readonly Vector TmpCaptureV1;

	private readonly Transform TmpCaptureT1;

	private readonly Transform TmpCaptureT2;

	private readonly Transform TmpCaptureT3;

	private readonly Transform TmpOffAxisCamTrans;

	private readonly Transform TmpOffAxisTargetTrans;

	private readonly Vector TmpOffAxisBounds;

	private readonly FLinearColor DebugColorCyan;

	private readonly FLinearColor DebugColorGreen;

	private readonly FLinearColor DebugColorOrange;

	private readonly FLinearColor DebugColorLightBlue;

	private readonly FLinearColor DebugColorRed;

	private readonly FLinearColor DebugColorYellow;

	private readonly FLinearColor DebugColorMintGreen;

	private PortalCapturePerformanceConfig? DefaultCapturePerformanceConfigInstance;

	private static PortalUtils? _instance;

	private PortalCapturePerformanceConfig DefaultCapturePerformanceConfig
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Expected Obj, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Expected Obj, but got Unknown
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Expected Obj, but got Unknown
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Expected Obj, but got Unknown
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01de: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Expected Obj, but got Unknown
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0211: Unknown result type (might be due to invalid IL or missing references)
			//IL_021c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0223: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0235: Unknown result type (might be due to invalid IL or missing references)
			//IL_023c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0256: Expected Obj, but got Unknown
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_0273: Unknown result type (might be due to invalid IL or missing references)
			//IL_027a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0293: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ad: Expected Obj, but got Unknown
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Expected Obj, but got Unknown
			return DefaultCapturePerformanceConfigInstance ?? (DefaultCapturePerformanceConfigInstance = new PortalCapturePerformanceConfig(new PortalPlatformCaptureConfig(new Dictionary<EPortalCaptureLevel, FSceneCaptureComponent2DParams>
			{
				{
					EPortalCaptureLevel.VeryLow,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 1000000f,
						CaptureMaxRTSize = 64,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = false,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = true
					}
				},
				{
					EPortalCaptureLevel.Low,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 0.033333f,
						CaptureMaxRTSize = 256,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = true,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = true
					}
				},
				{
					EPortalCaptureLevel.Mid,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 0.033333f,
						CaptureMaxRTSize = 512,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = true,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = true
					}
				},
				{
					EPortalCaptureLevel.High,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 0.016667f,
						CaptureMaxRTSize = 1024,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = true,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = true
					}
				}
			}, new Dictionary<EPortalCaptureLevel, double>
			{
				{
					EPortalCaptureLevel.VeryLow,
					3000.0
				},
				{
					EPortalCaptureLevel.Low,
					1500.0
				},
				{
					EPortalCaptureLevel.Mid,
					500.0
				}
			}), new PortalPlatformCaptureConfig(new Dictionary<EPortalCaptureLevel, FSceneCaptureComponent2DParams>
			{
				{
					EPortalCaptureLevel.VeryLow,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 1000000f,
						CaptureMaxRTSize = 64,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = false,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = false
					}
				},
				{
					EPortalCaptureLevel.Low,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 0.066667f,
						CaptureMaxRTSize = 128,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = true,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = false
					}
				},
				{
					EPortalCaptureLevel.Mid,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 0.066667f,
						CaptureMaxRTSize = 256,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = true,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = true
					}
				},
				{
					EPortalCaptureLevel.High,
					new FSceneCaptureComponent2DParams
					{
						CaptureInterval = 0.066667f,
						CaptureMaxRTSize = 256,
						CaptureMaxRTSizeXScale = 1,
						CaptureMaxRTSizeYScale = 1,
						MaxViewDistanceOverride = 2000f,
						bEnableCapture = true,
						bCaptureSkeletal = false,
						bCaptureDynamicShadows = false,
						bCaptureParticles = true
					}
				}
			}, new Dictionary<EPortalCaptureLevel, double>
			{
				{
					EPortalCaptureLevel.VeryLow,
					3000.0
				},
				{
					EPortalCaptureLevel.Low,
					1500.0
				},
				{
					EPortalCaptureLevel.Mid,
					500.0
				}
			})));
		}
	}

	public static PortalUtils Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new PortalUtils();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	private void DrawCaptureDebug(Transform playerCameraTrans, FTransformDouble sourcePortalWorld, FTransformDouble targetPortalWorld, FTransformDouble captureTransform, double nearPlane, double nearCenterY, double nearCenterZ, double nearHalfWidth, double nearHalfHeight)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = new FVectorDouble(nearPlane, nearCenterY, nearCenterZ);
		FVectorDouble center = captureTransform.TransformPosition(ref val);
		val = new FVectorDouble(0.0, nearHalfWidth, 0.0);
		FVectorDouble right = captureTransform.TransformVector(ref val);
		val = new FVectorDouble(0.0, 0.0, nearHalfHeight);
		FVectorDouble up = captureTransform.TransformVector(ref val);
		FVectorDouble location = captureTransform.GetLocation();
		DrawDebugFrustumToPlane(location, center, right, up);
		DrawDebugLine(playerCameraTrans.GetLocation().ToUeVector(false), sourcePortalWorld.GetLocation(), DebugColorOrange, 0f);
		DrawDebugLine(location, targetPortalWorld.GetLocation(), DebugColorGreen, 0f);
		DrawDebugTransform(sourcePortalWorld, 80f, 0f);
		DrawDebugTransform(targetPortalWorld, 80f, 0f);
	}

	private void DrawDebugFrustumToPlane(FVectorDouble origin, FVectorDouble center, FVectorDouble right, FVectorDouble up)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = new FVectorDouble(center.X - right.X - up.X, center.Y - right.Y - up.Y, center.Z - right.Z - up.Z);
		FVectorDouble val2 = new FVectorDouble(center.X + right.X - up.X, center.Y + right.Y - up.Y, center.Z + right.Z - up.Z);
		FVectorDouble val3 = new FVectorDouble(center.X + right.X + up.X, center.Y + right.Y + up.Y, center.Z + right.Z + up.Z);
		FVectorDouble val4 = new FVectorDouble(center.X - right.X + up.X, center.Y - right.Y + up.Y, center.Z - right.Z + up.Z);
		DrawDebugLine(origin, val, DebugColorCyan, 0f);
		DrawDebugLine(origin, val2, DebugColorCyan, 0f);
		DrawDebugLine(origin, val3, DebugColorCyan, 0f);
		DrawDebugLine(origin, val4, DebugColorCyan, 0f);
		DrawDebugLine(val, val2, DebugColorYellow, 0f);
		DrawDebugLine(val2, val3, DebugColorYellow, 0f);
		DrawDebugLine(val3, val4, DebugColorYellow, 0f);
		DrawDebugLine(val4, val, DebugColorYellow, 0f);
		DrawDebugSphere(origin, DebugColorCyan, 10f, 0f);
	}

	private void DrawDebugSphere(FVectorDouble position, FLinearColor color, float radius = 18f, float duration = 5f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, position, radius, 12, (Nullable)color, duration, 2f);
	}

	private void DrawDebugArrow(FVectorDouble start, FVectorDouble end, FLinearColor color)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugArrow((UObject)(object)GlobalData.World, start, end, 24f, color, 5f, 2f);
	}

	private void DrawDebugDirection(FVectorDouble start, IVector direction, FLinearColor color, float scale = 120f)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble end = new FVectorDouble(start.X + ((IVector2D)direction).X * (double)scale, start.Y + ((IVector2D)direction).Y * (double)scale, start.Z + direction.Z * (double)scale);
		DrawDebugArrow(start, end, color);
	}

	private void DrawDebugTransform(FTransformDouble transform, float scale = 80f, float duration = 5f)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugCoordinateSystem((UObject)(object)GlobalData.World, transform.GetLocation(), transform.Rotator(), scale, duration, 2f);
	}

	private void DrawDebugLine(FVectorDouble start, FVectorDouble end, FLinearColor color, float duration = 5f)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, start, end, color, duration, 2f);
	}

	public Vector? GetMappingPosToOtherPortal(Vector mapFromPos, long portalId, bool bA2B, Vector outPos, bool enableDebug = false)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (portalId == 0L)
		{
			outPos.DeepCopy(mapFromPos);
			return outPos;
		}
		BP_Portal_C portal = PortalModel.Instance.GetPortal(portalId);
		if (portal == null || !portal.Portal1Enable || !portal.Portal2Enable)
		{
			return null;
		}
		FTransformDouble portalOutTf;
		FTransformDouble portalInTf;
		if (!bA2B)
		{
			FTransformDouble portalWorldTransform = portal.PortalWorldTransform2;
			FTransformDouble portalWorldTransform2 = portal.PortalWorldTransform1;
			portalOutTf = portalWorldTransform2;
			portalInTf = portalWorldTransform;
		}
		else
		{
			FTransformDouble portalWorldTransform3 = portal.PortalWorldTransform1;
			FTransformDouble portalWorldTransform2 = portal.PortalWorldTransform2;
			portalOutTf = portalWorldTransform2;
			portalInTf = portalWorldTransform3;
		}
		return GetMappingPosByPortalTransform(mapFromPos, portalInTf, portalOutTf, outPos, enableDebug);
	}

	public Vector GetMappingPosByPortalTransform(Vector mapFromPos, FTransformDouble portalInTf, FTransformDouble portalOutTf, Vector outPos, bool enableDebug = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = mapFromPos.ToUeVector(false);
		FVectorDouble val2 = portalInTf.InverseTransformPosition(ref val);
		FVectorDouble val3 = PortalRotateTf.TransformPosition(ref val2);
		FVectorDouble end = portalOutTf.TransformPosition(ref val3);
		outPos.DeepCopy(ref end);
		if (enableDebug)
		{
			DrawDebugArrow(portalInTf.GetLocation(), mapFromPos.ToUeVector(false), DebugColorCyan);
			DrawDebugArrow(portalOutTf.GetLocation(), end, DebugColorGreen);
		}
		return outPos;
	}

	public Vector GetMappingVecByPortalTransform(Vector mapFromVec, FTransformDouble portalInTf, FTransformDouble portalOutTf, Vector outVec, bool enableDebug = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = mapFromVec.ToUeVector(false);
		FVectorDouble val2 = portalInTf.InverseTransformVector(ref val);
		FVectorDouble val3 = PortalRotateTf.TransformVector(ref val2);
		FVectorDouble val4 = portalOutTf.TransformVector(ref val3);
		outVec.DeepCopy(ref val4);
		if (enableDebug)
		{
			FVectorDouble location = portalInTf.GetLocation();
			FVectorDouble location2 = portalOutTf.GetLocation();
			FVectorDouble val5 = portalInTf.TransformVector(ref val3);
			DrawDebugDirection(location, (IVector)(object)mapFromVec, DebugColorCyan);
			DrawDebugArrow(location, new FVectorDouble(location.X + val5.X, location.Y + val5.Y, location.Z + val5.Z), DebugColorYellow);
			DrawDebugArrow(location2, new FVectorDouble(location2.X + val4.X, location2.Y + val4.Y, location2.Z + val4.Z), DebugColorGreen);
		}
		return outVec;
	}

	public Nullable GetMappingTransformToOtherPortal(FTransformDouble mapFromTf, long portalId, bool bA2B)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (portalId == 0L)
		{
			return mapFromTf;
		}
		BP_Portal_C portal = PortalModel.Instance.GetPortal(portalId);
		if (portal == null || !portal.Portal1Enable || !portal.Portal2Enable)
		{
			return null;
		}
		FTransformDouble portalOutTf;
		FTransformDouble portalInTf;
		if (!bA2B)
		{
			FTransformDouble portalWorldTransform = portal.PortalWorldTransform2;
			FTransformDouble portalWorldTransform2 = portal.PortalWorldTransform1;
			portalOutTf = portalWorldTransform2;
			portalInTf = portalWorldTransform;
		}
		else
		{
			FTransformDouble portalWorldTransform3 = portal.PortalWorldTransform1;
			FTransformDouble portalWorldTransform2 = portal.PortalWorldTransform2;
			portalOutTf = portalWorldTransform2;
			portalInTf = portalWorldTransform3;
		}
		return GetMappingTransformByPortalTransform(mapFromTf, portalInTf, portalOutTf);
	}

	public FTransformDouble GetMappingTransformByPortalTransform(FTransformDouble mapFromTf, FTransformDouble portalInTf, FTransformDouble portalOutTf, bool enableDebug = false)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble relativeTransform = mapFromTf.GetRelativeTransform(ref portalInTf);
		FTransformDouble val = (ref relativeTransform) * (ref portalOutTf);
		if (enableDebug)
		{
			DrawDebugTransform(portalInTf);
			DrawDebugTransform(portalOutTf);
			DrawDebugTransform(mapFromTf, 60f);
			DrawDebugTransform(val, 100f);
			DrawDebugArrow(mapFromTf.GetLocation(), val.GetLocation(), DebugColorGreen);
		}
		return val;
	}

	public Nullable GetMappingOffsetTransformToOtherPortal(FTransformDouble mapFromTf, long portalId, bool bA2B, IVector? mapFromOffsetDir = null, float offset = 0f, bool enableGroundFix = false, bool enableDebug = false)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (portalId == 0L)
		{
			return mapFromTf;
		}
		BP_Portal_C portal = PortalModel.Instance.GetPortal(portalId);
		if (portal == null || !portal.Portal1Enable || !portal.Portal2Enable)
		{
			return null;
		}
		FTransformDouble portalOutTf;
		FTransformDouble portalInTf;
		if (!bA2B)
		{
			FTransformDouble portalWorldTransform = portal.PortalWorldTransform2;
			FTransformDouble portalWorldTransform2 = portal.PortalWorldTransform1;
			portalOutTf = portalWorldTransform2;
			portalInTf = portalWorldTransform;
		}
		else
		{
			FTransformDouble portalWorldTransform3 = portal.PortalWorldTransform1;
			FTransformDouble portalWorldTransform2 = portal.PortalWorldTransform2;
			portalOutTf = portalWorldTransform2;
			portalInTf = portalWorldTransform3;
		}
		return GetMappingOffsetTransformByPortalTransform(in mapFromTf, in portalInTf, in portalOutTf, null, mapFromOffsetDir, offset, enableGroundFix, enableDebug);
	}

	public Nullable GetMappingOffsetTransformByPortalTransform(in FTransformDouble mapFromTf, in FTransformDouble portalInTf, in FTransformDouble portalOutTf, IVector? portalOutGravityDirect = null, IVector? mapFromOffsetDir = null, float offset = 0f, bool enableGroundFix = false, bool enableDebug = false)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Unknown result type (might be due to invalid IL or missing references)
		//IL_019e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		if (portalOutGravityDirect == null)
		{
			portalOutGravityDirect = (IVector?)(object)Vector.DownVectorProxy;
		}
		FTransformDouble mapToTf = GetMappingTransformByPortalTransform(mapFromTf, portalInTf, portalOutTf, enableDebug);
		Vector tempTargetTfUpVec = TempTargetTfUpVec;
		tempTargetTfUpVec.FromConfigVector(portalOutGravityDirect);
		tempTargetTfUpVec.UnaryNegation(tempTargetTfUpVec);
		tempTargetTfUpVec.GetSafeNormal(tempTargetTfUpVec, 9.99999993922529E-09);
		Vector tempSourceForwardVec = TempSourceForwardVec;
		Quat.Create(mapFromTf.GetRotation()).GetForwardVector(tempSourceForwardVec);
		Vector tempSourceRightVec = TempSourceRightVec;
		Quat.Create(mapFromTf.GetRotation()).GetRightVector(tempSourceRightVec);
		Vector tempMappedForwardVec = TempMappedForwardVec;
		GetMappingVecByPortalTransform(tempSourceForwardVec, portalInTf, portalOutTf, tempMappedForwardVec);
		tempMappedForwardVec.GetSafeNormal(tempMappedForwardVec, 9.99999993922529E-09);
		Vector tempMappedRightVec = TempMappedRightVec;
		GetMappingVecByPortalTransform(tempSourceRightVec, portalInTf, portalOutTf, tempMappedRightVec);
		tempMappedRightVec.GetSafeNormal(tempMappedRightVec, 9.99999993922529E-09);
		Vector tempProjectedForwardVec = TempProjectedForwardVec;
		GravityPlaneProjection(tempMappedForwardVec, tempTargetTfUpVec, tempProjectedForwardVec);
		Vector tempProjectedRightVec = TempProjectedRightVec;
		GravityPlaneProjection(tempMappedRightVec, tempTargetTfUpVec, tempProjectedRightVec);
		Quat val = Quat.Create(mapToTf.GetRotation());
		if (tempProjectedForwardVec.SizeSquared() > tempProjectedRightVec.SizeSquared())
		{
			MathUtils.Instance.LookRotationForwardFirst(tempProjectedForwardVec, tempTargetTfUpVec, (object)val);
		}
		else
		{
			Vector tempNewForwardVec = TempNewForwardVec;
			tempProjectedRightVec.CrossProduct(tempTargetTfUpVec, tempNewForwardVec);
			MathUtils.Instance.LookRotationForwardFirst(tempNewForwardVec, tempTargetTfUpVec, (object)val);
		}
		FQuat val2 = val.ToUeQuat();
		mapToTf.SetRotation(ref val2);
		if (mapFromOffsetDir != null && offset != 0f)
		{
			AddMappedOffset(ref mapToTf, in portalInTf, in portalOutTf, tempTargetTfUpVec, tempMappedForwardVec, mapFromOffsetDir, offset, enableDebug);
		}
		if (enableGroundFix)
		{
			TryFixUndergroundByProjectedGravityColumn(ref mapToTf, portalOutTf, portalOutGravityDirect, enableDebug);
		}
		return mapToTf;
	}

	private void AddMappedOffset(ref FTransformDouble mapToTf, in FTransformDouble portalInTf, in FTransformDouble portalOutTf, Vector upVec, Vector fallbackDir, IVector mapFromOffsetDir, float offset, bool enableDebug)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		Vector tempMapFromOffsetDirVec = TempMapFromOffsetDirVec;
		tempMapFromOffsetDirVec.FromUeVector(mapFromOffsetDir);
		Vector tempMappedOffsetDirVec = TempMappedOffsetDirVec;
		GetMappingVecByPortalTransform(tempMapFromOffsetDirVec, portalInTf, portalOutTf, tempMappedOffsetDirVec);
		Vector tempOffsetDirOnUpPlaneVec = TempOffsetDirOnUpPlaneVec;
		GravityPlaneProjection(tempMappedOffsetDirVec, upVec, tempOffsetDirOnUpPlaneVec);
		tempOffsetDirOnUpPlaneVec.GetSafeNormal(tempOffsetDirOnUpPlaneVec, 9.99999993922529E-09);
		Vector val = (Vector)(tempOffsetDirOnUpPlaneVec.IsNearlyZero(9.999999747378752E-05) ? ((object)fallbackDir) : ((object)tempOffsetDirOnUpPlaneVec));
		Vector tempOffsetVec = TempOffsetVec;
		val.Multiply((double)offset, tempOffsetVec);
		FVectorDouble location = mapToTf.GetLocation();
		FVectorDouble val2 = new FVectorDouble(tempOffsetVec.X, tempOffsetVec.Y, tempOffsetVec.Z);
		mapToTf.AddToTranslation(ref val2);
		if (enableDebug)
		{
			DrawDebugDirection(location, (IVector)(object)val, DebugColorOrange);
			DrawDebugSphere(mapToTf.GetLocation(), DebugColorOrange, 22f);
		}
	}

	private void TryFixUndergroundByProjectedGravityColumn(ref FTransformDouble mapToTf, FTransformDouble portalOutTf, IVector portalOutGravityDirect, bool enableDebug)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0205: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		Vector tempGroundFixGravityDir = TempGroundFixGravityDir;
		tempGroundFixGravityDir.FromConfigVector(portalOutGravityDirect);
		if (!tempGroundFixGravityDir.Normalize(9.99999993922529E-09))
		{
			return;
		}
		Vector tempGroundFixPortalOutLocation = TempGroundFixPortalOutLocation;
		FVectorDouble location = portalOutTf.GetLocation();
		tempGroundFixPortalOutLocation.FromUeVector(ref location);
		Vector tempGroundFixMapToLocation = TempGroundFixMapToLocation;
		location = mapToTf.GetLocation();
		tempGroundFixMapToLocation.FromUeVector(ref location);
		Vector tempGroundFixOffsetVec = TempGroundFixOffsetVec;
		tempGroundFixMapToLocation.Subtraction(tempGroundFixPortalOutLocation, tempGroundFixOffsetVec);
		double num = tempGroundFixOffsetVec.DotProduct(tempGroundFixGravityDir);
		if (num <= 25.0)
		{
			return;
		}
		Vector tempGroundFixTraceStart = TempGroundFixTraceStart;
		GravityPlaneProjection(tempGroundFixOffsetVec, tempGroundFixGravityDir, tempGroundFixTraceStart);
		tempGroundFixTraceStart.AdditionEqual(tempGroundFixPortalOutLocation);
		Vector tempGroundFixTraceEnd = TempGroundFixTraceEnd;
		tempGroundFixGravityDir.Multiply(num, tempGroundFixTraceEnd);
		tempGroundFixTraceEnd.AdditionEqual(tempGroundFixTraceStart);
		UTraceLineElement lineTrace = TraceElementModel.Instance.GetLineTrace();
		((UTraceBaseElement)lineTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		((UTraceBaseElement)lineTrace).ActorsToIgnore.Empty(true);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)tempGroundFixTraceStart);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)lineTrace, (IVector)(object)tempGroundFixTraceEnd);
		if (enableDebug)
		{
			((UTraceBaseElement)lineTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			DrawDebugSphere(tempGroundFixTraceStart.ToUeVector(false), DebugColorLightBlue, 14f);
			DrawDebugSphere(mapToTf.GetLocation(), DebugColorRed, 16f);
			DrawDebugLine(tempGroundFixTraceStart.ToUeVector(false), tempGroundFixTraceEnd.ToUeVector(false), DebugColorLightBlue);
		}
		bool flag = TraceElementCommon.Instance.LineTrace(lineTrace, "PortalUtils.TryFixUndergroundByProjectedGravityColumn");
		UKuroHitResult hitResult = ((UTraceBaseElement)lineTrace).HitResult;
		((UTraceBaseElement)lineTrace).ClearCacheData(false);
		if (flag && hitResult != null && hitResult.bBlockingHit)
		{
			Vector tempGroundFixHitPoint = TempGroundFixHitPoint;
			TraceElementCommon.Instance.GetHitLocation(hitResult, 0, (IVector)(object)tempGroundFixHitPoint);
			tempGroundFixGravityDir.Multiply(25.0, TempGroundFixGravityProjection);
			tempGroundFixHitPoint.Subtraction(TempGroundFixGravityProjection, tempGroundFixMapToLocation);
			location = tempGroundFixMapToLocation.ToUeVector(false);
			mapToTf.SetLocation(ref location);
			if (enableDebug)
			{
				DrawDebugSphere(tempGroundFixHitPoint.ToUeVector(false), DebugColorYellow);
				DrawDebugSphere(mapToTf.GetLocation(), DebugColorMintGreen, 20f);
				DrawDebugLine(tempGroundFixHitPoint.ToUeVector(false), mapToTf.GetLocation(), DebugColorMintGreen);
			}
		}
	}

	public bool UpdateCaptureCamera(Transform playerCameraTrans, FTransformDouble sourcePortalWorld, FTransformDouble targetPortalWorld, FVector sourcePortalBounds, USceneCaptureComponent2D capture, bool enableDebug = false)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0325: Unknown result type (might be due to invalid IL or missing references)
		capture.bUseCustomProjectionMatrix = false;
		Transform tmpCaptureT = TmpCaptureT1;
		GetMappingCameraTransformToOtherPortal(playerCameraTrans, sourcePortalWorld, targetPortalWorld, tmpCaptureT);
		tmpCaptureT.GetScale3D().Set(1.0, 1.0, 1.0);
		Transform tmpCaptureT2 = TmpCaptureT2;
		tmpCaptureT2.FromUeTransform(ref targetPortalWorld);
		Vector tmpCaptureV = TmpCaptureV1;
		tmpCaptureV.FromUeVector(ref sourcePortalBounds);
		tmpCaptureT2.GetScale3D().Multiply(tmpCaptureV, tmpCaptureV);
		FTransformDouble val = UKismetMathLibrary.MakeTransformDouble(tmpCaptureT2.GetLocation().ToUeVector(false), tmpCaptureT2.GetRotation().Rotator((Rotator)null).ToUeRotator(), Vector.OneVector);
		FVectorDouble val2 = tmpCaptureT.GetLocation().ToUeVector(false);
		FVectorDouble val3 = val.InverseTransformPosition(ref val2);
		if (val3.X >= 0.0)
		{
			return false;
		}
		double num = ((val3.Y > 0.0) ? (0.0 - tmpCaptureV.Y) : tmpCaptureV.Y);
		double num2 = ((val3.Z > 0.0) ? (0.0 - tmpCaptureV.Z) : tmpCaptureV.Z);
		double num3 = 0.0 - val3.X;
		double num4 = num - val3.Y;
		double num5 = num2 - val3.Z;
		double num6 = num3 * num3 + num4 * num4;
		if (num6 <= 9.999999747378752E-05)
		{
			return false;
		}
		double num7 = Math.Sqrt(num6);
		double num8 = Math.Atan2(num4, num3) - Math.Asin(MathCommon.Clamp(num / num7, -1.0, 1.0));
		double num9 = Math.Cos(num8);
		double num10 = Math.Sin(num8);
		double num11 = num9;
		double num12 = num10;
		double num13 = 0.0 - num10;
		double num14 = num9;
		double num15 = num3 * num11 + num4 * num12;
		double num16 = num15 * num15 + num5 * num5;
		if (num16 <= 9.999999747378752E-05)
		{
			return false;
		}
		double num17 = Math.Sqrt(num16);
		double num18 = Math.Atan2(num5, num15) - Math.Asin(MathCommon.Clamp(num2 / num17, -1.0, 1.0));
		double num19 = Math.Cos(num18);
		double num20 = Math.Sin(num18);
		double num21 = num19 * num11;
		double num22 = num19 * num12;
		double num23 = num20;
		double num24 = (0.0 - num20) * num11;
		double num25 = (0.0 - num20) * num12;
		double num26 = num19;
		double num27 = num3 * num21 + num4 * num22 + num5 * num23;
		if (num27 <= 9.999999747378752E-05)
		{
			return false;
		}
		double num28 = Math.Max(tmpCaptureV.Y / num27, 9.999999747378752E-05);
		double num29 = Math.Max(tmpCaptureV.Z / num27, 9.999999747378752E-05);
		double num30 = Math.Atan(num28) * 57.295780181884766;
		FRotator val4 = UKismetMathLibrary.D_MakeRotationFromAxes(new FVectorDouble(num21, num22, num23), new FVectorDouble(num13, num14, 0.0), new FVectorDouble(num24, num25, num26));
		FRotator val5 = UKismetMathLibrary.D_TransformRotation(ref val, val4);
		FTransformDouble captureTransform = UKismetMathLibrary.MakeTransformDouble(tmpCaptureT.GetLocation().ToUeVector(false), val5, Vector.OneVector);
		((USceneComponent)capture).D_K2_SetWorldTransform(ref captureTransform, false, ref WorldGlobal.SweepHitResult, true);
		capture.FOVAngle = (float)(num30 * 2.0);
		capture.CustomAspectRatio = (float)(num28 / num29);
		capture.bUseCustomAspectRatio = true;
		capture.CustomNearClippingPlane = (float)num27;
		if (enableDebug)
		{
			DrawCaptureDebug(playerCameraTrans, sourcePortalWorld, targetPortalWorld, captureTransform, num27, 0.0, 0.0, tmpCaptureV.Y, tmpCaptureV.Z);
		}
		return true;
	}

	public bool UpdateCaptureCameraOffAxis(Transform playerCameraTrans, FTransformDouble sourcePortalWorld, FTransformDouble targetPortalWorld, FVector sourcePortalBounds, USceneCaptureComponent2D capture, bool enableDebug = false)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		Transform tmpOffAxisCamTrans = TmpOffAxisCamTrans;
		GetMappingCameraTransformToOtherPortal(playerCameraTrans, sourcePortalWorld, targetPortalWorld, tmpOffAxisCamTrans);
		Transform tmpOffAxisTargetTrans = TmpOffAxisTargetTrans;
		tmpOffAxisTargetTrans.FromUeTransform(ref targetPortalWorld);
		Vector tmpOffAxisBounds = TmpOffAxisBounds;
		tmpOffAxisBounds.FromUeVector(ref sourcePortalBounds);
		tmpOffAxisTargetTrans.GetScale3D().Multiply(tmpOffAxisBounds, tmpOffAxisBounds);
		FTransformDouble captureTransform = UKismetMathLibrary.MakeTransformDouble(tmpOffAxisCamTrans.GetLocation().ToUeVector(false), tmpOffAxisCamTrans.GetRotation().Rotator((Rotator)null).ToUeRotator(), Vector.OneVector);
		FVectorDouble val = tmpOffAxisTargetTrans.GetLocation().ToUeVector(false);
		FVectorDouble val2 = captureTransform.InverseTransformPosition(ref val);
		double x = val2.X;
		if (x <= 9.999999747378752E-05)
		{
			return false;
		}
		double num = val2.Y / x;
		double num2 = val2.Z / x;
		double num3 = Math.Max(tmpOffAxisBounds.Y / x, 0.0001);
		double num4 = Math.Max(tmpOffAxisBounds.Z / x, 0.0001);
		double num5 = num - num3;
		double num6 = num + num3;
		double num7 = num2 - num4;
		double num8 = num2 + num4;
		((USceneComponent)capture).D_K2_SetWorldTransform(ref captureTransform, false, ref WorldGlobal.SweepHitResult, true);
		if (enableDebug)
		{
			DrawCaptureDebug(playerCameraTrans, sourcePortalWorld, targetPortalWorld, captureTransform, x, val2.Y, val2.Z, tmpOffAxisBounds.Y, tmpOffAxisBounds.Z);
		}
		return UKuroRenderingRuntimeBPPluginBPLibrary.SetSceneCaptureOffAxisProjection(capture, (float)num5, (float)num6, (float)num7, (float)num8, (float)x);
	}

	public void GetMappingCameraTransformToOtherPortal(Transform playerCameraTrans, FTransformDouble sourcePortalWorld, FTransformDouble targetPortalWorld, Transform outTf)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble val = playerCameraTrans.ToUeTransform();
		FTransformDouble relativeTransform = val.GetRelativeTransform(ref sourcePortalWorld);
		FTransformDouble val2 = (ref relativeTransform) * (ref PortalRotateTf);
		FTransformDouble val3 = (ref val2) * (ref targetPortalWorld);
		Vector location = outTf.GetLocation();
		FVectorDouble location2 = val3.GetLocation();
		location.FromUeVector(ref location2);
		outTf.GetRotation().FromUeQuat(targetPortalWorld.GetRotation());
		outTf.GetScale3D().Set(1.0, 1.0, 1.0);
	}

	public EPortalCaptureLevel ComputeCapturePerformanceLevel(bool portalEnabled, Transform playerCameraTrans, FTransformDouble portalWorldTransform, PortalCapturePerformanceConfig? config = null)
	{
		if (!portalEnabled)
		{
			return EPortalCaptureLevel.VeryLow;
		}
		if (config == null)
		{
			config = DefaultCapturePerformanceConfig;
		}
		PortalPlatformCaptureConfig portalPlatformCaptureConfig = ((GetCurrentPlatform() == EPortalPlatform.Mobile) ? config.Mobile : config.Pc);
		Transform tmpCaptureT = TmpCaptureT3;
		tmpCaptureT.FromUeTransform(ref portalWorldTransform);
		double num = Vector.Distance(playerCameraTrans.GetLocation(), tmpCaptureT.GetLocation());
		Dictionary<EPortalCaptureLevel, double> levelMinDist = portalPlatformCaptureConfig.LevelMinDist;
		if (num > levelMinDist.GetValueOrDefault(EPortalCaptureLevel.VeryLow, 0.0))
		{
			return EPortalCaptureLevel.VeryLow;
		}
		if (num > levelMinDist.GetValueOrDefault(EPortalCaptureLevel.Low, 0.0))
		{
			return EPortalCaptureLevel.Low;
		}
		if (num > levelMinDist.GetValueOrDefault(EPortalCaptureLevel.Mid, 0.0))
		{
			return EPortalCaptureLevel.Mid;
		}
		return EPortalCaptureLevel.High;
	}

	public FSceneCaptureComponent2DParams? ApplyCapturePerformance(USceneCaptureComponent2D capture, EPortalCaptureLevel configLevel, float captureMaxViewDistance, PortalCapturePerformanceConfig? config = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		if (config == null)
		{
			config = DefaultCapturePerformanceConfig;
		}
		if (!((GetCurrentPlatform() == EPortalPlatform.Mobile) ? config.Mobile : config.Pc).CaptureParams.TryGetValue(configLevel, out FSceneCaptureComponent2DParams value))
		{
			return null;
		}
		FSceneCaptureComponent2DParams val = new FSceneCaptureComponent2DParams
		{
			CaptureInterval = value.CaptureInterval,
			CaptureMaxRTSize = value.CaptureMaxRTSize,
			CaptureMaxRTSizeXScale = value.CaptureMaxRTSizeXScale,
			CaptureMaxRTSizeYScale = value.CaptureMaxRTSizeYScale,
			MaxViewDistanceOverride = value.MaxViewDistanceOverride,
			bEnableCapture = value.bEnableCapture,
			bCaptureSkeletal = value.bCaptureSkeletal,
			bCaptureDynamicShadows = value.bCaptureDynamicShadows,
			bCaptureParticles = value.bCaptureParticles
		};
		if (Info.Instance.IsMacPlatform())
		{
			val.bCaptureParticles = false;
		}
		val.MaxViewDistanceOverride = captureMaxViewDistance;
		capture.UpdateCaptureParams(ref val, false);
		return val;
	}

	private static EPortalPlatform GetCurrentPlatform()
	{
		if (!Info.Instance.IsMobilePlatform())
		{
			return EPortalPlatform.Pc;
		}
		return EPortalPlatform.Mobile;
	}

	private void GravityPlaneProjection(Vector v, Vector up, Vector outV)
	{
		up.Multiply(v.DotProduct(up), TempProjectionScratch);
		v.Subtraction(TempProjectionScratch, outV);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		PortalUtils? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static PortalUtils()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public PortalUtils()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_0225: Unknown result type (might be due to invalid IL or missing references)
		FQuat val = new FQuat(ref Vector.ZAxisVector, (float)Math.PI);
		PortalRotateTf = new FTransformDouble(ref val);
		TempTargetTfUpVec = Vector.Create();
		TempSourceForwardVec = Vector.Create();
		TempSourceRightVec = Vector.Create();
		TempMappedForwardVec = Vector.Create();
		TempMappedRightVec = Vector.Create();
		TempProjectedForwardVec = Vector.Create();
		TempProjectedRightVec = Vector.Create();
		TempNewForwardVec = Vector.Create();
		TempProjectionScratch = Vector.Create();
		TempMapFromOffsetDirVec = Vector.Create();
		TempMappedOffsetDirVec = Vector.Create();
		TempOffsetDirOnUpPlaneVec = Vector.Create();
		TempOffsetVec = Vector.Create();
		TempGroundFixGravityDir = Vector.Create();
		TempGroundFixPortalOutLocation = Vector.Create();
		TempGroundFixMapToLocation = Vector.Create();
		TempGroundFixOffsetVec = Vector.Create();
		TempGroundFixGravityProjection = Vector.Create();
		TempGroundFixTraceStart = Vector.Create();
		TempGroundFixTraceEnd = Vector.Create();
		TempGroundFixHitPoint = Vector.Create();
		TmpCaptureV1 = Vector.Create();
		TmpCaptureT1 = Transform.Create();
		TmpCaptureT2 = Transform.Create();
		TmpCaptureT3 = Transform.Create();
		TmpOffAxisCamTrans = Transform.Create();
		TmpOffAxisTargetTrans = Transform.Create();
		TmpOffAxisBounds = Vector.Create();
		DebugColorCyan = new FLinearColor(0f, 1f, 1f, 1f);
		DebugColorGreen = new FLinearColor(0f, 1f, 0f, 1f);
		DebugColorOrange = new FLinearColor(1f, 0.5f, 0f, 1f);
		DebugColorLightBlue = new FLinearColor(0.2f, 0.8f, 1f, 1f);
		DebugColorRed = new FLinearColor(1f, 0.3f, 0.3f, 1f);
		DebugColorYellow = new FLinearColor(1f, 1f, 0f, 1f);
		DebugColorMintGreen = new FLinearColor(0f, 1f, 0.2f, 1f);
		((Singleton)this)._002Ector();
	}
}
