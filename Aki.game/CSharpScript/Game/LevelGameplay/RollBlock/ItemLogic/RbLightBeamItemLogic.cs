using System;
using System.Collections.Generic;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Gameplay.RollBlock;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Effect;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.Render;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.ItemLogic;

public class RbLightBeamItemLogic(RbItemComponent owner) : RbItemLogicBase(owner)
{
	private const int LIGHT_BEAM_BOX_EXTENT_WIDTH = 5;

	private const int LIGHT_BEAM_BOX_EXTENT_HEIGHT = 5;

	private Nullable OriginLocation;

	private int? EffectHandle;

	private int? HitEffectHandle;

	private int? StartEffectHandle;

	private readonly TArray<FVectorDouble> RelativePoints = new TArray<FVectorDouble>();

	private readonly Vector Location = Vector.Create(0.0, 0.0, 0.0);

	private UTraceBoxElement? TraceElement;

	private RangeComponent? RangeComp;

	private readonly Vector BoxExtent = Vector.Create(0.0, 5.0, 5.0);

	private readonly TArray<FVectorDouble> AbsolutePoints = new TArray<FVectorDouble>();

	private readonly TArray<FVectorDouble> AbsoluteOriginPoint = new TArray<FVectorDouble>();

	private FVectorDouble ImpactPoint = new FVectorDouble();

	private bool IgnoreOverlap;

	public override void Start(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType> info)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = Owner.ActorTransform;
		OriginLocation = actorTransform.GetLocation();
		RangeComp = ((EntityComponent)Owner).Entity.GetComponent<RangeComponent>();
		RbLaserEmitterPbType asT = info.AsT2;
		UpdatePoints((IList<Vector>)asT.LaserPoints);
		if (RelativePoints.Num() > 1)
		{
			UpdateRange();
			UpdateEffectByTrace();
		}
		StartOverlap();
		EventSystem.Instance.AddWithTarget((object)((EntityComponent)Owner).Entity, EEventName.OnSceneItemLockPropChange, (Delegate)new Action<bool>(OnSceneItemLockPropChange));
	}

	public override void End()
	{
		StopAllEffect();
		RelativePoints.Empty(true);
		AbsolutePoints.Empty(true);
		TraceElement = null;
		StopOverlap();
		EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)Owner).Entity, EEventName.OnSceneItemLockPropChange, (Delegate)new Action<bool>(OnSceneItemLockPropChange));
	}

	public override void OnStateChange(int stateId)
	{
		if (stateId == GameplayTagDefine.EGameplayTagId["关卡.Common.状态.销毁"])
		{
			StopAllEffect();
			StopOverlap();
			RelativePoints.Empty(true);
			AbsolutePoints.Empty(true);
			TraceElement = null;
		}
	}

	public override void OnRbItemUpdate(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType> info)
	{
		RbLaserEmitterPbType asT = info.AsT2;
		bool flag = UpdatePoints((IList<Vector>)asT.LaserPoints);
		IgnoreOverlap = true;
		if (RelativePoints.Num() > 1)
		{
			if (flag)
			{
				UpdateRange();
			}
			UpdateEffectByTrace();
			UpdateStartEffect();
		}
		IgnoreOverlap = false;
	}

	private bool UpdatePoints(IList<Vector> points)
	{
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0135: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (points.Count > 0)
		{
			Vector val = Vector.Create((IVector)(object)points[0]);
			Vector val2 = Vector.Create((IVector)(object)points[points.Count - 1]);
			if (AbsolutePoints.Num() > 0)
			{
				Vector val3 = Vector.Create((IVector)(object)AbsoluteOriginPoint.Get(0));
				Vector val4 = Vector.Create((IVector)(object)AbsoluteOriginPoint.Get(AbsoluteOriginPoint.Num() - 1));
				if (val.Equals(val3, 9.999999747378752E-05) && val2.Equals(val4, 9.999999747378752E-05))
				{
					return false;
				}
			}
			RelativePoints.Empty(true);
			AbsolutePoints.Empty(true);
			AbsoluteOriginPoint.Empty(true);
			RelativePoints.Add(new FVectorDouble(val.X - OriginLocation.Value.X, val.Y - OriginLocation.Value.Y, val.Z - OriginLocation.Value.Z));
			FVectorDouble val5 = new FVectorDouble(val.X, val.Y, val.Z);
			AbsolutePoints.Add(val5);
			AbsoluteOriginPoint.Add(val5);
			if (!val.Equals(val2, 9.999999747378752E-05))
			{
				RelativePoints.Add(new FVectorDouble(val2.X - OriginLocation.Value.X, val2.Y - OriginLocation.Value.Y, val2.Z - OriginLocation.Value.Z));
				FVectorDouble val6 = new FVectorDouble(val2.X, val2.Y, val2.Z);
				AbsolutePoints.Add(val6);
				AbsoluteOriginPoint.Add(val6);
			}
			return true;
		}
		return false;
	}

	private void UpdateEffectByTrace()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		ExecuteTrace();
		ref FVectorDouble impactPoint = ref ImpactPoint;
		FVectorDouble val = AbsolutePoints.Get(AbsolutePoints.Num() - 1);
		if (!impactPoint.Equals(ref val, 9.999999747378752E-05) || !EffectHandle.HasValue)
		{
			AbsolutePoints.Set(AbsolutePoints.Num() - 1, ref ImpactPoint);
			TArray<FVectorDouble> relativePoints = RelativePoints;
			int num = RelativePoints.Num() - 1;
			ref FVectorDouble impactPoint2 = ref ImpactPoint;
			val = OriginLocation.Value;
			FVectorDouble val2 = (ref impactPoint2) - (ref val);
			relativePoints.Set(num, ref val2);
			UpdateLightBeam();
		}
	}

	private void UpdateRange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = AbsolutePoints.Get(0);
		FVectorDouble val2 = AbsolutePoints.Get(AbsolutePoints.Num() - 1);
		Vector centerOfPoints = MathUtils.Instance.GetCenterOfPoints(new Vector[2]
		{
			Vector.Create((IVector)(object)val),
			Vector.Create((IVector)(object)val2)
		});
		FTransformDouble actorTransform = Owner.ActorComp.ActorTransform;
		FVectorDouble val3 = centerOfPoints.ToUeVector(false);
		FVectorDouble location = actorTransform.InverseTransformPosition(ref val3);
		val3 = (ref val) - (ref val2);
		double num = val3.Size();
		BoxExtent.X = num * 0.5;
		RangeComp.UpdateBoxRange(location, BoxExtent.ToUeVector(false));
	}

	private void ExecuteTrace()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		InitTraceElement(AbsoluteOriginPoint.Get(0), AbsoluteOriginPoint.Get(AbsoluteOriginPoint.Num() - 1));
		TraceElementCommon.Instance.BoxTrace(TraceElement, "[RbLightBeamItemLogic.UpdateLightBeam]");
		UKuroHitResult hitResult = ((UTraceBaseElement)TraceElement).HitResult;
		if (hitResult != null && hitResult.bBlockingHit && hitResult.Actors.Get(0).IsValid(false, false))
		{
			ImpactPoint.X = hitResult.ImpactPointX_Array.Get(0);
			ImpactPoint.Y = hitResult.ImpactPointY_Array.Get(0);
			ImpactPoint.Z = hitResult.ImpactPointZ_Array.Get(0);
		}
		else
		{
			int num = AbsoluteOriginPoint.Num() - 1;
			ImpactPoint.X = AbsoluteOriginPoint.Get(num).X;
			ImpactPoint.Y = AbsoluteOriginPoint.Get(num).Y;
			ImpactPoint.Z = AbsoluteOriginPoint.Get(num).Z;
		}
	}

	private void UpdateStartEffect()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		if (!StartEffectHandle.HasValue && RelativePoints.Num() != 0)
		{
			BP_RollBlockGameplaySetting_C? gameplaySetting = RollBlockController.Instance.GameplaySetting;
			string text = ((gameplaySetting != null) ? ((FSoftObjectPtr)gameplaySetting.LightBeamStartEffect).ToAssetPathName() : null);
			if (!string.IsNullOrEmpty(text))
			{
				FTransformDouble value = new FTransformDouble();
				FVectorDouble val = AbsolutePoints.Get(0);
				FVectorDouble val2 = AbsolutePoints.Get(AbsolutePoints.Num() - 1);
				Vector val3 = Vector.Create((IVector)(object)((ref val2) - (ref val)));
				val3.Normalize(9.99999993922529E-09);
				float num = (float)MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(Vector.LeftVectorProxy), Vector.op_Implicit(val3));
				FRotator val4 = new FRotator(0f, num, 0f);
				FVectorDouble val5 = val3.ToUeVector(false);
				FVectorDouble val6 = (ref val5) * 50.0;
				FVectorDouble val7 = (ref val) + (ref val6);
				value.SetTranslation(ref val7);
				FQuat val8 = val4.Quaternion();
				value.SetRotation(ref val8);
				int num2 = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value), text, "[RbLightBeamItemLogic] HitEffect]", new EffectContext(((ObjectBase)((EntityComponent)Owner).Entity).Id));
				EffectSystem.Instance.GetEffectActor(num2).K2_AttachToActor(Owner.ActorComp.Owner, (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
				StartEffectHandle = num2;
			}
		}
	}

	private void UpdateLightBeam()
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01db: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Unknown result type (might be due to invalid IL or missing references)
		//IL_024b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0250: Unknown result type (might be due to invalid IL or missing references)
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
		StopBeamEffect();
		TArray<FVectorDouble> relativePoints = RelativePoints;
		if (relativePoints != null && relativePoints.Num() == 0)
		{
			return;
		}
		BP_RollBlockGameplaySetting_C? gameplaySetting = RollBlockController.Instance.GameplaySetting;
		string text = ((gameplaySetting != null) ? ((FSoftObjectPtr)gameplaySetting.LightBeamEffect).ToAssetPathName() : null);
		Vector location = Location;
		FVectorDouble value = OriginLocation.Value;
		location.FromUeVector(ref value);
		if (!string.IsNullOrEmpty(text))
		{
			IGuideEffectSpline guideEffectSpline = GameSplineUtils.GenerateGuideEffect(Location, RelativePoints, text);
			if (guideEffectSpline == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("CreatureDataId", Owner.CreatureDataId);
				buffer[1] = ("EffectPath", text);
				instance.Error((ELogModule)304, (ELogAuthor)94, "[RbLightBeamItemLogic] GenerateGuideEffect failed", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			EffectHandle = guideEffectSpline.EffectHandle;
			USplineComponent splineComp = guideEffectSpline.SplineComp;
			if (splineComp != null)
			{
				int numberOfSplinePoints = splineComp.GetNumberOfSplinePoints();
				for (int i = 0; i < numberOfSplinePoints; i++)
				{
					splineComp.SetSplinePointType(i, (ESplinePointType)0, false);
				}
				splineComp.UpdateSpline();
			}
		}
		FVectorDouble val = AbsoluteOriginPoint.Get(AbsoluteOriginPoint.Num() - 1);
		FVectorDouble val2 = AbsolutePoints.Get(AbsolutePoints.Num() - 1);
		string text2 = null;
		FTransformDouble value2 = new FTransformDouble();
		if (val.Equals(ref val2, 9.999999747378752E-05))
		{
			BP_RollBlockGameplaySetting_C? gameplaySetting2 = RollBlockController.Instance.GameplaySetting;
			text2 = ((gameplaySetting2 != null) ? ((FSoftObjectPtr)gameplaySetting2.LightBeamHitWallEffect).ToAssetPathName() : null);
			FVectorDouble val3 = AbsolutePoints.Get(0);
			Vector val4 = Vector.Create((IVector)(object)((ref val3) - (ref val2)));
			val4.Normalize(9.99999993922529E-09);
			float num = (float)MathUtils.Instance.GetAngleByVectorDot(Vector.op_Implicit(Vector.RightVectorProxy), Vector.op_Implicit(val4));
			FRotator val5 = new FRotator(0f, num, 0f);
			FQuat val6 = val5.Quaternion();
			value2.SetRotation(ref val6);
		}
		else
		{
			BP_RollBlockGameplaySetting_C? gameplaySetting3 = RollBlockController.Instance.GameplaySetting;
			text2 = ((gameplaySetting3 != null) ? ((FSoftObjectPtr)gameplaySetting3.LightBeamHitEffect).ToAssetPathName() : null);
		}
		if (!string.IsNullOrEmpty(text2))
		{
			value = AbsolutePoints.Get(AbsolutePoints.Num() - 1);
			value2.SetTranslation(ref value);
			int num2 = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(value2), text2, "[RbLightBeamItemLogic] HitEffect]", new EffectContext(((ObjectBase)((EntityComponent)Owner).Entity).Id));
			EffectSystem.Instance.GetEffectActor(num2).K2_AttachToActor(Owner.ActorComp.Owner, (Nullable)null, (EAttachmentRule)1, (EAttachmentRule)1, (EAttachmentRule)1, bWeldSimulatedBodies: false);
			HitEffectHandle = num2;
		}
	}

	private void InitTraceElement(FVectorDouble traceStartPoint, FVectorDouble traceEndPoint)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		if (TraceElement == null)
		{
			TraceElement = new UTraceBoxElement();
			((UTraceBaseElement)TraceElement).bIgnoreSelf = true;
			((UTraceBaseElement)TraceElement).bIsSingle = true;
			((UTraceBaseElement)TraceElement).ActorsToIgnore.Empty(true);
			TArray<AActor> sceneInteractionAllActorsInLevel = SceneInteractionManager.Get().GetSceneInteractionAllActorsInLevel(Owner.ActorComp.GetSceneInteractionLevelHandleId());
			for (int i = 0; i < sceneInteractionAllActorsInLevel.Num(); i++)
			{
				((UTraceBaseElement)TraceElement).ActorsToIgnore.Add(sceneInteractionAllActorsInLevel.Get(i));
			}
			TraceElement.SetBoxHalfSize(5f, 5f, 5f);
			TArray<TEnumAsByte<EObjectTypeQuery>> val = new TArray<TEnumAsByte<EObjectTypeQuery>>();
			val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldStatic));
			val.Add(TEnumAsByte<EObjectTypeQuery>.op_Implicit(KuroObjectTypeQuery.WorldDynamic));
			((UTraceBaseElement)TraceElement).SetObjectTypesQuery(ref val);
			((UTraceBaseElement)TraceElement).WorldContextObject = (UObject)(object)Owner.ActorComp.Owner;
		}
		((UTraceBaseElement)TraceElement).SetStartLocation(traceStartPoint.X, traceStartPoint.Y, traceStartPoint.Z);
		((UTraceBaseElement)TraceElement).SetEndLocation(traceEndPoint.X, traceEndPoint.Y, traceEndPoint.Z);
	}

	private void OnActorOverlapCallback(bool isEnter, AActor actor)
	{
		if (!IgnoreOverlap)
		{
			EntityHandle entityHandle = ExtractEntity(actor);
			if (entityHandle == null || entityHandle.Id != ((ObjectBase)((EntityComponent)Owner).Entity).Id)
			{
				UpdateEffectByTrace();
			}
		}
	}

	private EntityHandle? ExtractEntity(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		return CreatureModel.Instance.GetEntityByChildActor(actor);
	}

	private void OnSceneItemLockPropChange(bool isLock)
	{
		if (isLock)
		{
			StopAllEffect();
			RelativePoints.Empty(true);
			AbsolutePoints.Empty(true);
			StopOverlap();
		}
		else
		{
			UpdateEffectByTrace();
			StartOverlap();
		}
	}

	private void StartOverlap()
	{
		if (!EventSystem.Instance.HasWithTarget((object)((EntityComponent)Owner).Entity, EEventName.OnActorInOutRangeLocal, (Delegate)new Action<bool, AActor>(OnActorOverlapCallback)))
		{
			EventSystem.Instance.AddWithTarget((object)((EntityComponent)Owner).Entity, EEventName.OnActorInOutRangeLocal, (Delegate)new Action<bool, AActor>(OnActorOverlapCallback));
		}
	}

	private void StopOverlap()
	{
		if (EventSystem.Instance.HasWithTarget((object)((EntityComponent)Owner).Entity, EEventName.OnActorInOutRangeLocal, (Delegate)new Action<bool, AActor>(OnActorOverlapCallback)))
		{
			EventSystem.Instance.RemoveWithTarget((object)((EntityComponent)Owner).Entity, EEventName.OnActorInOutRangeLocal, (Delegate)new Action<bool, AActor>(OnActorOverlapCallback));
		}
	}

	private void StopAllEffect()
	{
		StopBeamEffect();
		if (StartEffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(StartEffectHandle.Value, "RbLightBeamItemLogic StopAllEffect", immediately: true);
			StartEffectHandle = null;
		}
	}

	private void StopBeamEffect()
	{
		if (EffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(EffectHandle.Value, "RbLightBeamItemLogic StopBeamEffect", immediately: true);
			EffectHandle = null;
		}
		if (HitEffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(HitEffectHandle.Value, "RbLightBeamItemLogic StopBeamEffect", immediately: true);
			HitEffectHandle = null;
		}
	}
}
