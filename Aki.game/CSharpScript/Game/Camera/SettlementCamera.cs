using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.UI.Manager;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class SettlementCamera
{
	public class YawRange(float from, float to)
	{
		public float Min = from;

		public float Max = to;
	}

	private const int MIN_CAMERA_DISTANCE = 100;

	private const int TARGET_PITCH_MIN = -5;

	private const int TARGET_PITCH_MAX = -8;

	private const int TRACE_TOP_ADDITION_Z = 50;

	private const int TRACE_BOTTOM_ADDITION_Z = 50;

	private const int LEFT_YAW_RANGE_MIN = -180;

	private const int LEFT_YAW_RANGE_MAX = 0;

	private const int RIGHT_YAW_RANGE_MIN = 0;

	private const int RIGHT_YAW_RANGE_MAX = 180;

	private const int MIN_VALID_YAW_RANGE = 0;

	private const int MIN_SHAPE_RADUIS = 30;

	private const int MAX_CACHE_CAPSULE_COUNT = 4;

	private const int PITCH_MAX = 90;

	private const int PITCH_MIN = -90;

	private const int MINUS_FLAT_ANGLE = -180;

	private const int FLAT_ANGLE = 180;

	private const string PROFILE_KEY = "FightCameraLogicComponent_TraceValidRange_Camera";

	[StaticVariableRuleIgnore]
	private static readonly int BanSettlementCamera = GameplayTagDefine.EGameplayTagId["功能.通用镜头.屏蔽终结镜头"];

	private const double DEBUG_DRAW_DURATION = 10.0;

	private const double DEBUG_DRAW_RADIUS = 10.0;

	private const int DEBUG_DRAW_SEGMENTS = 12;

	private const double THICKNESS = 5.0;

	private FightCameraLogicComponent? Camera;

	private float CameraSphereRadius = 100f;

	private UTraceSphereElement? CameraSphereTrace;

	private SSettlementCamera? SettlementCameraConfig;

	private SCameraModifier? CameraModifier;

	private float CameraModifierArmLength = 100f;

	private float CameraModifierPitchMin = -5f;

	private float CameraModifierPitchMax = -8f;

	private float CameraModifierTopAdditionZ = 50f;

	private float CameraModifierBottomAdditionZ = 50f;

	private float CameraModifierLeftYawRangeMin = -180f;

	private float CameraModifierLeftYawRangeMax;

	private float CameraModifierRightYawRangeMin;

	private float CameraModifierRightYawRangeMax = 180f;

	private float CameraModifierValidRangeMin;

	private readonly Vector CameraModifierCharacterOffset = Vector.Create();

	private float PlayerYaw;

	private Vector? PlayerLocation;

	private readonly Rotator FinalRotator = Rotator.Create();

	private readonly Dictionary<AActor, int> ActorHitResultIndexMap = new Dictionary<AActor, int>();

	private readonly Dictionary<AActor, List<int>> ActorHitResultIndexArrayMap = new Dictionary<AActor, List<int>>();

	private readonly Dictionary<int, float> HitResultIndexRadiusMap = new Dictionary<int, float>();

	private FVector Extent = new FVector();

	private readonly List<YawRange> InvalidYawRangeArray = new List<YawRange>();

	private readonly List<YawRange> LeftYawRangeArray = new List<YawRange>();

	private readonly List<YawRange> RightYawRangeArray = new List<YawRange>();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly List<YawRange> TmpYawRange = new List<YawRange>();

	public bool EnableDebugDraw;

	public void Init(FightCameraLogicComponent camera)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		Camera = camera;
		CameraSphereTrace = new UTraceSphereElement
		{
			bIsSingle = false,
			bTraceComplex = false,
			bIgnoreSelf = true
		};
	}

	private void SetSettlementCamera(EDynamicSettlementType settlementConfigType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0771: Unknown result type (might be due to invalid IL or missing references)
		//IL_0776: Unknown result type (might be due to invalid IL or missing references)
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		SSettlementCamera dataTableRowFromName = DataTableUtil.GetDataTableRowFromName<SSettlementCamera>(EDataTable.FightSettlementCamera, EDynamicSettlementTypeExtensions.ToEnumString(settlementConfigType));
		if ((UnrealScriptStructProxy)(object)dataTableRowFromName == (UnrealScriptStructProxy)null)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "无结算镜头配置数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SettlementCameraConfig = dataTableRowFromName;
		CameraModifier = dataTableRowFromName.CameraModifier;
		CameraModifierArmLength = CameraModifier.Settings.ArmLength;
		if (CameraModifierArmLength < 100f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】臂长配置过小:{CameraModifierArmLength},将自动修正为:{100}", default(ReadOnlySpan<(string, object)>));
			CameraModifierArmLength = 100f;
		}
		CameraModifierPitchMin = SettlementCameraConfig.MinRandomPitch;
		if (CameraModifierPitchMin > 90f || CameraModifierPitchMin < -90f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】最小Pitch配置不正确:{CameraModifierPitchMin},合理区间为({-90},{90}),将自动修正为:{-5}", default(ReadOnlySpan<(string, object)>));
			CameraModifierPitchMin = -5f;
		}
		CameraModifierPitchMax = SettlementCameraConfig.MaxRandomPitch;
		if (CameraModifierPitchMax > 90f || CameraModifierPitchMax < -90f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】最大Pitch配置不正确:{CameraModifierPitchMax},合理区间为({-90},{90}),将自动修正为:{-8}", default(ReadOnlySpan<(string, object)>));
			CameraModifierPitchMax = -8f;
		}
		CameraModifierTopAdditionZ = SettlementCameraConfig.TopAdditionZ;
		if (CameraModifierTopAdditionZ < 50f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】探测合法值上限叠加值过小:{CameraModifierTopAdditionZ},将自动修正为:{50}", default(ReadOnlySpan<(string, object)>));
			CameraModifierTopAdditionZ = 50f;
		}
		CameraModifierBottomAdditionZ = SettlementCameraConfig.BottomAdditionZ;
		if (CameraModifierBottomAdditionZ < 50f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】探测合法值下限叠加值过小:{CameraModifierBottomAdditionZ},将自动修正为:{50}", default(ReadOnlySpan<(string, object)>));
			CameraModifierBottomAdditionZ = 50f;
		}
		CameraModifierLeftYawRangeMin = SettlementCameraConfig.LeftMinYawRange;
		CameraModifierLeftYawRangeMax = SettlementCameraConfig.LeftMaxYawRange;
		if (CameraModifierLeftYawRangeMin < -180f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】左侧Yaw区间合法值最小值过小:{CameraModifierLeftYawRangeMin},将自动修正为:{-180}", default(ReadOnlySpan<(string, object)>));
			CameraModifierLeftYawRangeMin = -180f;
		}
		if (CameraModifierLeftYawRangeMax > 0f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】左侧Yaw区间合法值最大值过大:{CameraModifierLeftYawRangeMax},将自动修正为:{0}", default(ReadOnlySpan<(string, object)>));
			CameraModifierLeftYawRangeMax = 0f;
		}
		if (CameraModifierLeftYawRangeMax < CameraModifierLeftYawRangeMin)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】左侧Yaw区间合法值最小值大于最大值,最小值:{CameraModifierLeftYawRangeMin},最大值:{CameraModifierLeftYawRangeMax},将自动修正为,最小值:{-180},最大值:{0}", default(ReadOnlySpan<(string, object)>));
			CameraModifierLeftYawRangeMin = -180f;
			CameraModifierLeftYawRangeMax = 0f;
		}
		CameraModifierRightYawRangeMin = SettlementCameraConfig.RightMinYawRange;
		CameraModifierRightYawRangeMax = SettlementCameraConfig.RightMaxYawRange;
		if (CameraModifierRightYawRangeMin < 0f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】右侧Yaw区间合法值最小值过小:{CameraModifierRightYawRangeMin},将自动修正为:{0}", default(ReadOnlySpan<(string, object)>));
			CameraModifierRightYawRangeMin = 0f;
		}
		if (CameraModifierRightYawRangeMax > 180f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】右侧Yaw区间合法值最大值过大:{CameraModifierRightYawRangeMax},将自动修正为:{180}", default(ReadOnlySpan<(string, object)>));
			CameraModifierRightYawRangeMax = 180f;
		}
		if (CameraModifierRightYawRangeMax < CameraModifierRightYawRangeMin)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】右侧Yaw区间合法值最小值大于最大值,最小值:{CameraModifierRightYawRangeMin},最大值:{CameraModifierRightYawRangeMax},将自动修正为,最小值:{0},最大值:{180}", default(ReadOnlySpan<(string, object)>));
			CameraModifierRightYawRangeMin = 0f;
			CameraModifierRightYawRangeMax = 180f;
		}
		CameraModifierValidRangeMin = SettlementCameraConfig.MinValidYawRange;
		if (CameraModifierValidRangeMin < 0f)
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, $"【结算镜头】最小合法区间过小:{CameraModifierValidRangeMin},将自动修正为:{0}", default(ReadOnlySpan<(string, object)>));
			CameraModifierValidRangeMin = 0f;
		}
		if (StringUtils.IsEmpty(CameraModifier.Settings.ModifySettingsAdditional.Name))
		{
			Log.Instance.Error((ELogModule)28, (ELogAuthor)58, "【结算镜头】没有配置CameraModifier名称，将自动修正为 SettlementCamera", default(ReadOnlySpan<(string, object)>));
			CameraModifier.Settings.ModifySettingsAdditional.Name = "SettlementCamera";
		}
		Vector cameraModifierCharacterOffset = CameraModifierCharacterOffset;
		FVector characterOffset = SettlementCameraConfig.CharacterOffset;
		FVectorDouble val = FVectorDouble.op_Implicit(ref characterOffset);
		cameraModifierCharacterOffset.DeepCopy(ref val);
	}

	public void PlaySettlementCamera(EDynamicSettlementType settlementType)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		if (CameraController.Instance.IsSequenceCameraInCinematic(Camera.CameraModel.CameraName) || Camera.ContainsTag(BanSettlementCamera))
		{
			return;
		}
		SetSettlementCamera(settlementType);
		if (!((UnrealScriptStructProxy)(object)SettlementCameraConfig == (UnrealScriptStructProxy)null) && !((UnrealScriptStructProxy)(object)CameraModifier == (UnrealScriptStructProxy)null))
		{
			PlayerYaw = Camera.PlayerRotatorInGravity.Yaw;
			PlayerLocation = Camera.PlayerLocation;
			CameraSphereRadius = Math.Max(Camera.FinalCameraDistance, CameraModifierArmLength);
			((UTraceBaseElement)CameraSphereTrace).bTraceComplex = false;
			UKuroHitResult hitResult = ((UTraceBaseElement)CameraSphereTrace).HitResult;
			if (hitResult != null)
			{
				hitResult.Clear();
			}
			((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			CameraSphereTrace.Radius = CameraSphereRadius;
			((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Add((AActor)(object)Camera.Character);
			((UTraceBaseElement)CameraSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
			((UTraceBaseElement)CameraSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
			((UTraceBaseElement)CameraSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
			((UTraceBaseElement)CameraSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)Camera.PlayerLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)Camera.PlayerLocation);
			TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "FightCameraLogicComponent_TraceValidRange_Camera");
			UpdateRotator(((UTraceBaseElement)CameraSphereTrace).HitResult);
			PlaySettlementCameraInternal();
			BP_EventManager_C bpEventManager = GlobalData.BpEventManager;
			if (((UnrealObject)bpEventManager).IsValid())
			{
				bpEventManager.当触发结算镜头时.Broadcast();
			}
		}
	}

	public void UpdateRotator(UKuroHitResult hitResult)
	{
		UpdateHitActorMap(hitResult);
		UpdateInvalidYawRangeArray(hitResult);
		UpdateValidYawRangeArray();
		UpdateFinalRotator();
	}

	public void UpdateFinalRotator()
	{
		TmpYawRange.Clear();
		foreach (YawRange item in LeftYawRangeArray)
		{
			if (item.Max - item.Min > CameraModifierValidRangeMin)
			{
				TmpYawRange.Add(item);
			}
		}
		foreach (YawRange item2 in RightYawRangeArray)
		{
			if (item2.Max - item2.Min > CameraModifierValidRangeMin)
			{
				TmpYawRange.Add(item2);
			}
		}
		if (TmpYawRange.Count > 0)
		{
			YawRange randomArrayItem = ObjectUtils.GetRandomArrayItem<YawRange>((IList<YawRange>)TmpYawRange);
			double num = MathUtils.Instance.Lerp(randomArrayItem.Min, randomArrayItem.Max, MathUtils.Instance.Random.NextSingle()) + PlayerYaw;
			FinalRotator.Pitch = MathUtils.Instance.Lerp(CameraModifierPitchMin, CameraModifierPitchMax, MathUtils.Instance.Random.NextSingle());
			FinalRotator.Yaw = (float)MathCommon.WrapAngle(num + 180.0);
			FinalRotator.Roll = 0f;
		}
		else if (Camera.IsInNormalGravityMode())
		{
			Camera.CameraForward.ToOrientationRotator((IRotator)(object)FinalRotator);
		}
		else
		{
			CameraUtility.GetVectorInGravity(Camera.CameraForward, TmpVector);
			TmpVector.Rotation((IRotator)(object)FinalRotator);
		}
	}

	public void PlaySettlementCameraInternal()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		CameraController.Instance.StopAllCameraShakes();
		FinalRotator.SubtractionEqual((IRotator)(object)Camera.PlayerRotatorInGravity);
		CameraModifier.Settings.ArmRotation = new FRotator(FinalRotator.Pitch, FinalRotator.Yaw, FinalRotator.Roll);
		FVector armOffset = CameraModifier.Settings.ModifySettingsAdditional.ArmOffset;
		armOffset.Set((float)CameraModifierCharacterOffset.X, (float)CameraModifierCharacterOffset.Y, (float)CameraModifierCharacterOffset.Z);
		Camera.CameraModifyController.ApplyCameraModify(null, CameraModifier.Duration, CameraModifier.BlendInTime, CameraModifier.BlendOutTime, CameraModifier.BreakBlendOutTime, CameraModifier.Settings, null, new OneOf<CurveBase, SBaseCurve>(CameraModifier.BlendInCurve), new OneOf<CurveBase, SBaseCurve>(CameraModifier.BlendOutCurve), OneOf<TsBaseCharacter, TsBaseVehicle>.op_Implicit(Camera.Character), "HitCase", default);
	}

	public bool IsPlayingSettlementCamera()
	{
		if (!Camera.CameraModifyController.IsModified)
		{
			return false;
		}
		if ((UnrealScriptStructProxy)(object)CameraModifier == (UnrealScriptStructProxy)null)
		{
			return false;
		}
		return Camera.CameraModifyController.ModifySettings.Name == CameraModifier.Settings.ModifySettingsAdditional.Name;
	}

	private void UpdateHitActorMap(UKuroHitResult? hitResult)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		ActorHitResultIndexMap.Clear();
		ActorHitResultIndexArrayMap.Clear();
		HitResultIndexRadiusMap.Clear();
		if (hitResult == null)
		{
			return;
		}
		int hitCount = hitResult.GetHitCount();
		double num = Camera.PlayerLocationInGravity.Z + (double)CameraModifierTopAdditionZ;
		double num2 = Camera.PlayerLocationInGravity.Z - (double)CameraModifierBottomAdditionZ;
		for (int i = 0; i < hitCount; i++)
		{
			AActor val = TWeakObjectPtr<AActor>.op_Implicit(hitResult.Actors.Get(i));
			if (val == null)
			{
				continue;
			}
			Nullable val2 = hitResult.Components?.Get(i);
			USceneComponent val3 = (USceneComponent)(object)(val2.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val2.GetValueOrDefault()) : null);
			if (val3 == null)
			{
				continue;
			}
			TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)CameraSphereTrace).HitResult, i, (IVector)(object)TmpVector);
			double num3 = CameraUtility.GetZnInGravity(TmpVector);
			if (num3 < num2 || num3 > num)
			{
				continue;
			}
			if (val3 is UStaticMeshComponent)
			{
				if (!ActorHitResultIndexMap.TryAdd(val, i))
				{
					int num4 = ActorHitResultIndexMap[val];
					TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)CameraSphereTrace).HitResult, num4, (IVector)(object)TmpVector2);
					double num5 = Vector.DistSquared(TmpVector, Camera.PlayerLocation);
					if (Vector.DistSquared(TmpVector2, Camera.PlayerLocation) < num5)
					{
						ActorHitResultIndexMap[val] = i;
					}
				}
				continue;
			}
			UShapeComponent val4 = (UShapeComponent)(object)((val3 is UShapeComponent) ? val3 : null);
			if (val4 != null && (double)GetShapeComponentRadius(val4) > 30.0)
			{
				if (!ActorHitResultIndexArrayMap.TryGetValue(val, out List<int> value))
				{
					Dictionary<AActor, List<int>> actorHitResultIndexArrayMap = ActorHitResultIndexArrayMap;
					int num6 = 1;
					List<int> list = new List<int>(num6);
					CollectionsMarshal.SetCount(list, num6);
					Span<int> span = CollectionsMarshal.AsSpan(list);
					int index = 0;
					span[index] = i;
					actorHitResultIndexArrayMap[val] = list;
				}
				else
				{
					value.Add(i);
				}
			}
		}
	}

	private (double, double) GetActorBoundExtent(FTransformDouble transform, UStaticMeshComponent staticMeshComponent)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		FVector val = default;
		staticMeshComponent.GetLocalBounds(ref val, ref Extent);
		double item = Extent.X * transform.GetScale3D().X;
		double item2 = Extent.Y * transform.GetScale3D().Y;
		return (item, item2);
	}

	private void UpdateInvalidYawRangeArray(UKuroHitResult hitResult)
	{
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		InvalidYawRangeArray.Clear();
		foreach (KeyValuePair<AActor, int> item in ActorHitResultIndexMap)
		{
			AActor key = item.Key;
			int value = item.Value;
			Nullable val = hitResult.Components?.Get(value);
			USceneComponent val2 = (USceneComponent)(object)(val.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.GetValueOrDefault()) : null);
			if (val2 != null)
			{
				TraceElementCommon.Instance.GetImpactPoint(hitResult, value, (IVector)(object)TmpVector);
				InvalidYawRangeArray.Add(GetStaticMeshInvalidYawRange(key.D_GetTransform(), (UStaticMeshComponent)(object)((val2 is UStaticMeshComponent) ? val2 : null), TmpVector));
			}
		}
		foreach (KeyValuePair<AActor, List<int>> item2 in ActorHitResultIndexArrayMap)
		{
			List<int> value2 = item2.Value;
			value2.Sort((int a, int b) =>
			{
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_005d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0077: Unknown result type (might be due to invalid IL or missing references)
				Nullable val4 = hitResult.Components?.Get(a);
				USceneComponent val5 = (USceneComponent)(object)(val4.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val4.GetValueOrDefault()) : null);
				val4 = hitResult.Components?.Get(b);
				USceneComponent val6 = (USceneComponent)(object)(val4.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val4.GetValueOrDefault()) : null);
				if (val6 == null)
				{
					return -1;
				}
				if (val5 == null)
				{
					return 1;
				}
				double value3 = GetHitComponentRadius((UShapeComponent)(object)((val5 is UShapeComponent) ? val5 : null), a);
				return ((double)GetHitComponentRadius((UShapeComponent)(object)((val6 is UShapeComponent) ? val6 : null), b)).CompareTo(value3);
			});
			for (int num = 0; num < value2.Count && num < 4; num++)
			{
				Nullable val = hitResult.Components?.Get(value2[num]);
				USceneComponent val3 = (USceneComponent)(object)(val.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val.GetValueOrDefault()) : null);
				if (val3 != null)
				{
					InvalidYawRangeArray.Add(GetShapeInvalidYawRange((UShapeComponent)(object)((val3 is UShapeComponent) ? val3 : null), value2[num]));
				}
			}
		}
	}

	private YawRange GetShapeInvalidYawRange(UShapeComponent hitComponent, int hitComponentIndex)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		Vector tmpVector = TmpVector;
		FVectorDouble val = ((USceneComponent)hitComponent).D_K2_GetComponentLocation();
		tmpVector.DeepCopy(ref val);
		float cameraSphereRadius = CameraSphereRadius;
		float hitComponentRadius = GetHitComponentRadius(hitComponent, hitComponentIndex);
		float num = (float)Vector.Dist2D(Camera.PlayerLocation, TmpVector);
		float num2 = ConvertPointToAngle(TmpVector);
		float num3 = ((!(num < cameraSphereRadius)) ? ((float)MathUtils.Instance.GetObliqueTriangleAngle((double)cameraSphereRadius, (double)num, (double)hitComponentRadius)) : ((float)Math.Atan(hitComponentRadius / num)));
		num3 *= 57.29578f;
		return new YawRange(num2 - num3, num2 + num3);
	}

	private YawRange GetStaticMeshInvalidYawRange(FTransformDouble hitTransform, UStaticMeshComponent hitComponent, Vector impactPoint)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_039a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_049e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03de: Unknown result type (might be due to invalid IL or missing references)
		//IL_030c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_06aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0410: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05df: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0514: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0340: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_021e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0617: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0365: Unknown result type (might be due to invalid IL or missing references)
		//IL_0372: Unknown result type (might be due to invalid IL or missing references)
		//IL_038a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0548: Unknown result type (might be due to invalid IL or missing references)
		//IL_052f: Unknown result type (might be due to invalid IL or missing references)
		//IL_045a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0469: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Unknown result type (might be due to invalid IL or missing references)
		//IL_048e: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0258: Unknown result type (might be due to invalid IL or missing references)
		//IL_064b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0632: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_056d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0583: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0661: Unknown result type (might be due to invalid IL or missing references)
		//IL_0670: Unknown result type (might be due to invalid IL or missing references)
		//IL_067d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0695: Unknown result type (might be due to invalid IL or missing references)
		//IL_0276: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = PlayerLocation.ToUeVector(false);
		FVectorDouble val2 = hitTransform.InverseTransformPositionNoScale(ref val);
		val = impactPoint.ToUeVector(false);
		FVectorDouble val3 = hitTransform.InverseTransformPositionNoScale(ref val);
		double num = CameraSphereRadius;
		(double, double) actorBoundExtent = GetActorBoundExtent(hitTransform, hitComponent);
		double item = actorBoundExtent.Item1;
		double item2 = actorBoundExtent.Item2;
		Vector val4 = Vector.Create();
		Vector val5 = Vector.Create();
		if (val2.Y >= 0.0 - item2 && val2.Y <= item2)
		{
			double num2 = item2 + val2.Y;
			double num3 = item2 - val2.Y;
			double num4 = val3.X - val2.X;
			double num5 = ((!(num2 * num2 + num4 * num4 > num * num)) ? (val2.Y - num2) : (val2.Y - Math.Sqrt(num * num - num4 * num4)));
			double num6 = ((!(num3 * num3 + num4 * num4 > num * num)) ? (val2.Y + num3) : (val2.Y + Math.Sqrt(num * num - num4 * num4)));
			val4.X = val3.X;
			val4.Y = (float)((val2.X <= 0.0) ? num5 : num6);
			val4.Z = val3.Z;
			val5.X = val3.X;
			val5.Y = (float)((val2.X > 0.0) ? num5 : num6);
			val5.Z = val3.Z;
		}
		else if (val2.X >= 0.0 - item && val2.X <= item)
		{
			double num7 = item - val2.X;
			double num8 = item + val2.X;
			double num9 = val3.Y - val2.Y;
			double num5 = ((!(num7 * num7 + num9 * num9 > num * num)) ? (val2.X - num7) : (val2.X - Math.Sqrt(num * num - num9 * num9)));
			double num6 = ((!(num8 * num8 + num9 * num9 > num * num)) ? (val2.X + num8) : (val2.X + Math.Sqrt(num * num - num9 * num9)));
			val4.X = ((val2.Y <= 0.0) ? num5 : num6);
			val4.Y = (float)val3.Y;
			val4.Z = val3.Z;
			val5.X = ((val2.Y > 0.0) ? num5 : num6);
			val5.Y = (float)val3.Y;
			val5.Z = val3.Z;
		}
		else if (val2.Y < 0.0 - item2 && val2.X < 0.0 - item)
		{
			double num10 = item - val2.X;
			double num11 = item2 - val2.Y;
			double num12 = val3.X - val2.X;
			double num13 = val3.Y - val2.Y;
			double num5 = ((!(num10 * num10 + num13 * num13 > num * num)) ? (val2.X + num10) : (val2.X + Math.Sqrt(num * num - num13 * num13)));
			double num6 = ((!(num11 * num11 + num12 * num12 > num * num)) ? (val2.Y + num11) : (val2.Y + Math.Sqrt(num * num - num12 * num12)));
			val4.X = num5;
			val4.Y = (float)val3.Y;
			val4.Z = val3.Z;
			val5.X = val3.X;
			val5.Y = (float)num6;
			val5.Z = val3.Z;
		}
		else if (val2.Y > item2 && val2.X < 0.0 - item)
		{
			double num14 = item - val2.X;
			double num15 = item2 + val2.Y;
			double num16 = val3.X - val2.X;
			double num17 = val3.Y - val2.Y;
			double num5 = ((!(num14 * num14 + num17 * num17 > num * num)) ? (val2.X + num14) : (val2.X + Math.Sqrt(num * num - num17 * num17)));
			double num6 = ((!(num15 * num15 + num16 * num16 > num * num)) ? (val2.Y - num15) : (val2.Y - Math.Sqrt(num * num - num16 * num16)));
			val5.X = num5;
			val5.Y = (float)val3.Y;
			val5.Z = val3.Z;
			val4.X = val3.X;
			val4.Y = (float)num6;
			val4.Z = val3.Z;
		}
		else if (val2.Y < 0.0 - item2 && val2.X > item)
		{
			double num18 = item + val2.X;
			double num19 = item2 - val2.Y;
			double num20 = val3.X - val2.X;
			double num21 = val3.Y - val2.Y;
			double num5 = ((!(num18 * num18 + num21 * num21 > num * num)) ? (val2.X - num18) : (val2.X - Math.Sqrt(num * num - num21 * num21)));
			double num6 = ((!(num19 * num19 + num20 * num20 > num * num)) ? (val2.Y + num19) : (val2.Y + Math.Sqrt(num * num - num20 * num20)));
			val4.X = val3.X;
			val4.Y = (float)num6;
			val4.Z = val3.Z;
			val5.X = num5;
			val5.Y = (float)val3.Y;
			val5.Z = val3.Z;
		}
		else if (val2.Y > item2 && val2.X > item)
		{
			double num22 = item + val2.X;
			double num23 = item2 + val2.Y;
			double num24 = val3.X - val2.X;
			double num25 = val3.Y - val2.Y;
			double num5 = ((!(num22 * num22 + num25 * num25 > num * num)) ? (val2.X - num22) : (val2.X - Math.Sqrt(num * num - num25 * num25)));
			double num6 = ((!(num23 * num23 + num24 * num24 > num * num)) ? (val2.Y - num23) : (val2.Y - Math.Sqrt(num * num - num24 * num24)));
			val4.X = num5;
			val4.Y = (float)val3.Y;
			val4.Z = val3.Z;
			val5.X = val3.X;
			val5.Y = (float)num6;
			val5.Z = val3.Z;
		}
		val = val4.ToUeVector(false);
		FVectorDouble uePoint = hitTransform.TransformPositionNoScale(ref val);
		val = val5.ToUeVector(false);
		FVectorDouble uePoint2 = hitTransform.TransformPositionNoScale(ref val);
		float num26 = ConvertUePointToAngle(uePoint);
		float num27 = ConvertUePointToAngle(uePoint2);
		if (Camera.IsInNormalGravityMode())
		{
			return new YawRange(num26, num27);
		}
		double num28 = Math.Abs(num26 - num27);
		double num29 = MathUtils.Instance.WrapAngle((double)(num26 + num27) * 0.5);
		return new YawRange((float)MathUtils.Instance.WrapAngle(num29 - num28 / 2.0), (float)MathUtils.Instance.WrapAngle(num29 + num28 / 2.0));
	}

	private void UpdateValidYawRangeArray()
	{
		LeftYawRangeArray.Clear();
		RightYawRangeArray.Clear();
		LeftYawRangeArray.Add(new YawRange(CameraModifierLeftYawRangeMin, CameraModifierLeftYawRangeMax));
		RightYawRangeArray.Add(new YawRange(CameraModifierRightYawRangeMin, CameraModifierRightYawRangeMax));
		foreach (YawRange item in InvalidYawRangeArray)
		{
			float num = MathCommon.WrapAngle(item.Max - PlayerYaw);
			float num2 = MathCommon.WrapAngle(item.Min - PlayerYaw);
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			float num6 = 0f;
			float num7 = 0f;
			float num8 = 0f;
			float num9 = 0f;
			float num10 = 0f;
			int num11 = 0;
			int num12 = 0;
			if (num < 0f && num2 < 0f)
			{
				if (num < num2)
				{
					num11 = 1;
					num3 = num;
					num4 = num2;
				}
				else
				{
					num11 = 2;
					num3 = -180f;
					num4 = num2;
					num5 = num;
					num6 = 0f;
					num12 = 1;
					num7 = 0f;
					num8 = 180f;
				}
			}
			else if (num > 0f && num2 > 0f)
			{
				if (num < num2)
				{
					num12 = 1;
					num7 = num;
					num8 = num2;
				}
				else
				{
					num12 = 2;
					num7 = 0f;
					num8 = num2;
					num9 = num;
					num10 = 180f;
					num11 = 1;
					num3 = -180f;
					num4 = 0f;
				}
			}
			else if (num < 0f && num2 > 0f)
			{
				num11 = 1;
				num12 = 1;
				num3 = num;
				num4 = 0f;
				num7 = 0f;
				num8 = num2;
			}
			else if (num > 0f && num2 < 0f)
			{
				num11 = 1;
				num12 = 1;
				num3 = -180f;
				num4 = num2;
				num7 = num;
				num8 = 180f;
			}
			for (int num13 = LeftYawRangeArray.Count - 1; num13 >= 0; num13--)
			{
				bool flag = true;
				YawRange yawRange = LeftYawRangeArray[num13];
				if (num11 >= 2 && !(yawRange.Min > num6) && !(yawRange.Max < num5))
				{
					float num14 = Math.Max(yawRange.Min, num5);
					float to = Math.Min(yawRange.Max, num6);
					LeftYawRangeArray.Add(new YawRange(num14, to));
				}
				if (num11 >= 1 && !(yawRange.Min > num4) && !(yawRange.Max < num3))
				{
					flag = false;
					yawRange.Min = Math.Max(yawRange.Min, num3);
					yawRange.Max = Math.Min(yawRange.Max, num4);
				}
				if (flag)
				{
					LeftYawRangeArray.RemoveAt(num13);
				}
			}
			for (int num15 = RightYawRangeArray.Count - 1; num15 >= 0; num15--)
			{
				bool flag2 = true;
				YawRange yawRange2 = RightYawRangeArray[num15];
				if (num12 >= 2 && !(yawRange2.Min > num10) && !(yawRange2.Max < num9))
				{
					float num16 = Math.Max(yawRange2.Min, num9);
					float to2 = Math.Min(yawRange2.Max, num10);
					RightYawRangeArray.Add(new YawRange(num16, to2));
				}
				if (num12 >= 1 && !(yawRange2.Min > num8) && !(yawRange2.Max < num7))
				{
					flag2 = false;
					yawRange2.Min = Math.Max(yawRange2.Min, num7);
					yawRange2.Max = Math.Min(yawRange2.Max, num8);
				}
				if (flag2)
				{
					RightYawRangeArray.RemoveAt(num15);
				}
			}
		}
	}

	private float GetHitComponentRadius(UShapeComponent hitComponent, int index)
	{
		if (!HitResultIndexRadiusMap.ContainsKey(index))
		{
			HitResultIndexRadiusMap[index] = GetShapeComponentRadius(hitComponent);
		}
		return HitResultIndexRadiusMap[index];
	}

	private float GetShapeComponentRadius(UShapeComponent? hitComponent)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (hitComponent == null)
		{
			return 0f;
		}
		UCapsuleComponent val = (UCapsuleComponent)(object)((hitComponent is UCapsuleComponent) ? hitComponent : null);
		if (val != null)
		{
			return val.CapsuleRadius;
		}
		UBoxComponent val2 = (UBoxComponent)(object)((hitComponent is UBoxComponent) ? hitComponent : null);
		if (val2 != null)
		{
			return Math.Max(val2.BoxExtent.X, val2.BoxExtent.Y);
		}
		USphereComponent val3 = (USphereComponent)(object)((hitComponent is USphereComponent) ? hitComponent : null);
		if (val3 != null)
		{
			return val3.SphereRadius;
		}
		return 0f;
	}

	private float ConvertUePointToAngle(FVectorDouble uePoint)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		TmpVector.Set(uePoint.X, uePoint.Y, uePoint.Z);
		return ConvertPointToAngle(TmpVector);
	}

	private float ConvertPointToAngle(Vector point)
	{
		point.Subtraction(PlayerLocation, TmpVector);
		if (Camera.IsInNormalGravityMode())
		{
			return (float)(TmpVector.HeadingAngle() * 57.295780181884766);
		}
		CameraUtility.GetVectorInGravity(TmpVector, TmpVector);
		TmpVector.Rotation((IRotator)(object)TmpRotator);
		return MathUtils.Instance.WrapAngle(TmpRotator.Yaw);
	}

	[Conditional("DEBUG")]
	public void SetDrawDebugEnable(bool isEnable)
	{
	}

	[Conditional("DEBUG")]
	private void DrawDebugInvalidRange()
	{
	}

	[Conditional("DEBUG")]
	private void DrawDebugValidRange()
	{
	}

	private void DrawDebugCameraFocus()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = Camera.Character.CharacterActorComponent.ActorTransform;
		FVectorDouble val = CameraModifierCharacterOffset.ToUeVector(false);
		FVectorDouble val2 = actorTransform.TransformPositionNoScale(ref val);
		UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val2, 10f, 12, (Nullable)new FLinearColor(), 10f, 0f);
	}

	[Conditional("DEBUG")]
	private void DrawDebugFinalDirection()
	{
	}

	public void Clear()
	{
		if (CameraSphereTrace != null)
		{
			((UTraceBaseElement)CameraSphereTrace).Dispose();
			CameraSphereTrace = null;
		}
		Camera = null;
		ActorHitResultIndexMap.Clear();
		ActorHitResultIndexArrayMap.Clear();
		HitResultIndexRadiusMap.Clear();
		InvalidYawRangeArray.Clear();
		LeftYawRangeArray.Clear();
		RightYawRangeArray.Clear();
		TmpYawRange.Clear();
	}

	public SettlementCamera()
	{
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
	}
}
