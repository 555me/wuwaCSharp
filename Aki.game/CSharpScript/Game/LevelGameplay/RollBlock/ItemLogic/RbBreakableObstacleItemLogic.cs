using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Data.Gameplay.RollBlock;
using CSharpScript.Game.Effect;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.RollBlock.ItemLogic;

public class RbBreakableObstacleItemLogic(RbItemComponent owner) : RbItemLogicBase(owner)
{
	private int? EffectHandle;

	private TArray<FVectorDouble>? Points;

	private readonly Vector Location = Vector.Create(0.0, 0.0, 0.0);

	public override void Start(OneOf<RbBreakableObstaclePbType, RbLaserEmitterPbType> info)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		FTransformDouble actorTransform = Owner.ActorTransform;
		FVectorDouble location = actorTransform.GetLocation();
		RbBreakableObstaclePbType asT = info.AsT1;
		Points = new TArray<FVectorDouble>();
		foreach (Vector linkPoint in asT.LinkPoints)
		{
			TArray<FVectorDouble>? points = Points;
			_ = linkPoint.X;
			double num = (double)linkPoint.X - location.X;
			_ = linkPoint.Y;
			double num2 = (double)linkPoint.Y - location.Y;
			_ = linkPoint.Z;
			points.Add(new FVectorDouble(num, num2, (double)linkPoint.Z - location.Z));
		}
		BP_RollBlockGameplaySetting_C? gameplaySetting = RollBlockController.Instance.GameplaySetting;
		string text = ((gameplaySetting != null) ? ((FSoftObjectPtr)gameplaySetting.BreakableObstacleLinkEffect).ToAssetPathName() : null);
		Location.FromUeVector(ref location);
		if (string.IsNullOrEmpty(text))
		{
			return;
		}
		IGuideEffectSpline guideEffectSpline = GameSplineUtils.GenerateGuideEffect(Location, Points, text);
		if (guideEffectSpline == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", Owner.CreatureDataId);
			buffer[1] = ("EffectPath", text);
			instance.Error((ELogModule)304, (ELogAuthor)32, "[RbBreakableObstacleItemLogic] GenerateGuideEffect failed", (ReadOnlySpan<(string, object)>)buffer);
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

	public override void End()
	{
		if (EffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(EffectHandle.Value, "RbBreakableObstacleItemLogic End", immediately: false);
			EffectHandle = null;
		}
	}

	public override void OnStateChange(int stateId)
	{
		//IL_0183: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		if (stateId != GameplayTagDefine.EGameplayTagId["关卡.Common.状态.销毁"] && stateId != GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"])
		{
			return;
		}
		bool flag = stateId == GameplayTagDefine.EGameplayTagId["关卡.Common.状态.销毁"];
		if (EffectHandle.HasValue)
		{
			EffectSystem.Instance.StopEffectById(EffectHandle.Value, "RbBreakableObstacleItemLogic OnStateChange", flag);
			EffectHandle = null;
		}
		if (flag)
		{
			return;
		}
		BP_RollBlockGameplaySetting_C? gameplaySetting = RollBlockController.Instance.GameplaySetting;
		string text = ((gameplaySetting != null) ? ((FSoftObjectPtr)gameplaySetting.BreakableObstacleDestroyLinkEffect).ToAssetPathName() : null);
		if (string.IsNullOrEmpty(text) || Points == null)
		{
			return;
		}
		IGuideEffectSpline guideEffectSpline = GameSplineUtils.GenerateGuideEffect(Location, Points, text);
		if (guideEffectSpline == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", Owner.CreatureDataId);
			buffer[1] = ("EffectPath", text);
			instance.Error((ELogModule)304, (ELogAuthor)32, "[RbBreakableObstacleItemLogic] GenerateGuideEffect failed", (ReadOnlySpan<(string, object)>)buffer);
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
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			if (EffectHandle.HasValue)
			{
				EffectSystem.Instance.StopEffectById(EffectHandle.Value, "RbBreakableObstacleItemLogic OnStateChange", immediately: false);
				EffectHandle = null;
			}
		}), RollBlockController.Instance.GameplaySetting?.DestroyTime ?? 1000f, (Stat)null, (string)null, true, 1f);
	}
}
