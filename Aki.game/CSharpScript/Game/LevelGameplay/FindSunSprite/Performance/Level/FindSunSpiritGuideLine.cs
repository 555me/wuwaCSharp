using System;
using AkiClient.Game.Aki.Data.PathLine;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.FindSunSprite.Performance.Level;

public class FindSunSpiritGuideLine
{
	private AActor? SplineActor;

	private USplineComponent? SplineComp;

	private TArray<FVectorDouble>? SplinePoints;

	private string EffectPath = "";

	private int EffectHandle;

	private TimerHandle? StopEffectTimer;

	public void Init(Transform transform)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		AActor? splineActor = SplineActor;
		if (splineActor != null && ((UnrealObject)splineActor).IsValid())
		{
			AActor? splineActor2 = SplineActor;
			FTransformDouble val = transform.ToUeTransform();
			ActorExtensions.D_K2_SetActorTransform(splineActor2, ref val, false, (FHitResult)null, true);
		}
		else
		{
			UActorComponent componentByClass = (SplineActor = ActorSystem.Instance.Get(BP_BasePathLine_C.StaticClass(), transform.ToUeTransform(), (AActor)null, true)).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(USplineComponent.StaticClass()));
			USplineComponent val2 = (USplineComponent)(object)((componentByClass is USplineComponent) ? componentByClass : null);
			val2.ClearSplinePoints(true);
			SplineComp = val2;
			SplinePoints = new TArray<FVectorDouble>();
		}
	}

	public void Clear()
	{
		SplineComp = null;
		SplinePoints = null;
		TimerHandle? stopEffectTimer = StopEffectTimer;
		if (stopEffectTimer != null)
		{
			stopEffectTimer.Remove();
		}
		StopEffectTimer = null;
		int effectHandle = EffectHandle;
		if (!EffectSystem.Instance.IsValid(effectHandle))
		{
			clearSplineActor(0);
			return;
		}
		EffectSystem.Instance.AddFinishCallback(effectHandle, clearSplineActor);
		EffectSystem.Instance.StopEffectById(effectHandle, "[FindSunSpiritGuideLine.Clear]", immediately: false);
		void clearSplineActor(int _)
		{
			AActor? splineActor = SplineActor;
			if (splineActor != null && ((UnrealObject)splineActor).IsValid())
			{
				ActorSystem.Instance.Put("FindSunSpiritGuideLine.Clear", SplineActor, (TClearFunction)null);
				SplineActor = null;
			}
		}
	}

	public void SpawnGuideLine(string effectPath, Vector[] path, int duration)
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_015f: Expected Obj, but got Unknown
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		AActor? splineActor = SplineActor;
		if (splineActor == null || !((UnrealObject)splineActor).IsValid())
		{
			return;
		}
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			if (effectPath == EffectPath)
			{
				UpdateSplinePoint(path);
				TimerHandle? stopEffectTimer = StopEffectTimer;
				if (stopEffectTimer != null)
				{
					stopEffectTimer.Remove();
				}
				StopEffectTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)StopEffect, (float)duration, (Stat)null, (string)null, true, 1f);
				return;
			}
			EffectSystem.Instance.StopEffectById(EffectHandle, "[FindSunSpiritGuideLine.Clear]", immediately: false);
		}
		int num = EffectSystem.Instance.SpawnEffect((UObject?)(object)GlobalData.World, new Nullable(MathUtils.Instance.DefaultTransformDouble), effectPath, "[FindSunSpiritGuideLine.SpawnGuideLine]", new EffectContext(null, (UObject?)(object)SplineActor));
		if (!EffectSystem.Instance.IsValid(num))
		{
			Log.Instance.Error((ELogModule)107, (ELogAuthor)49, "虚影找日灵SpawnGuideLine失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EffectHandle = num;
		EffectPath = effectPath;
		EffectSystem.Instance.GetEffectActor(num).K2_AttachToActor(SplineActor, (Nullable)null, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, bWeldSimulatedBodies: false);
		UpdateSplinePoint(path);
		StopEffectTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)StopEffect, (float)duration, (Stat)null, (string)null, true, 1f);
	}

	private void UpdateSplinePoint(Vector[] path)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		SplinePoints.Empty(true);
		foreach (Vector val in path)
		{
			SplinePoints.Add(val.ToUeVector(false));
		}
		SplineComp.D_SetSplinePoints(ref SplinePoints, (ESplineCoordinateSpace)1, true);
	}

	private void StopEffect(float _)
	{
		StopEffectTimer = null;
		if (EffectSystem.Instance.IsValid(EffectHandle))
		{
			EffectSystem.Instance.StopEffectById(EffectHandle, "[FindSunSpiritGuideLine.Clear]", immediately: false);
		}
	}
}
