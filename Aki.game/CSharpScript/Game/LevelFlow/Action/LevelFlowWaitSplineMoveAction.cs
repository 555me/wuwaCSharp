using System;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowWaitSplineMoveAction : LevelFlowActionBase
{
	private int EntityId;

	private int SplineId;

	private float TimeKey;

	private BaseSplineMoveComponent? SplineMoveComponent;

	private BaseActorComponent? ActorComponent;

	private USplineComponent? SplineComponent;

	[StaticVariableRuleIgnore]
	private static readonly Vector extent = Vector.Create(30.0, 300.0, 500.0);

	public LevelFlowWaitSplineMoveAction Init(int entityId, int splineId, float timeKey)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		EntityId = entityId;
		SplineId = splineId;
		TimeKey = timeKey;
		if (LevelFlowModel.Instance.IsDebug)
		{
			SplineComponent = GameSplineModel.Instance.LoadAndGetSplineComponent(splineId, entityId, EIdType.EntityId);
			if (SplineComponent == null)
			{
				Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "[LevelFlowWaitSplineMoveAction] 行为传入的路径未找到", new ReadOnlySpan<(string, object)>(("PbDataId", (object)SplineId)));
				return this;
			}
			FVectorDouble val = SplineComponent.D_GetLocationAtSplineInputKey(TimeKey, (ESplineCoordinateSpace)1);
			FRotator rotationAtSplineInputKey = SplineComponent.GetRotationAtSplineInputKey(TimeKey, (ESplineCoordinateSpace)1);
			UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, val, extent.ToUeVector(false), ColorUtils.LinearGreen, rotationAtSplineInputKey, 1000f, 10f);
		}
		return this;
	}

	protected override void OnExecute()
	{
		SplineComponent = GameSplineModel.Instance.LoadAndGetSplineComponent(SplineId, EntityId, EIdType.EntityId);
		if (SplineComponent == null)
		{
			Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "[LevelFlowWaitSplineMoveAction] 行为传入的路径未找到", new ReadOnlySpan<(string, object)>(("PbDataId", (object)SplineId)));
			FinishExecute(isSuccess: false);
			return;
		}
		EntityHandle entityById = CreatureModel.Instance.GetEntityById(EntityId);
		if (entityById != null && entityById.Valid)
		{
			WorldEntity? entity = entityById.Entity;
			if (entity != null && ((ObjectBase)entity).Valid)
			{
				SplineMoveComponent = ((Entity)entityById.Entity).GetComponent<BaseSplineMoveComponent>();
				if (SplineMoveComponent == null)
				{
					Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "[LevelFlowWaitSplineMoveAction] 行为传入的实体未找到路径移动组件", new ReadOnlySpan<(string, object)>(("PbDataId", (object)EntityId)));
					FinishExecute(isSuccess: false);
					return;
				}
				ActorComponent = ((Entity)entityById.Entity).GetComponent<BaseActorComponent>();
				if (ActorComponent == null)
				{
					Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "[LevelFlowWaitSplineMoveAction] 行为传入的实体未找到基础组件", new ReadOnlySpan<(string, object)>(("PbDataId", (object)EntityId)));
					FinishExecute(isSuccess: false);
				}
				else
				{
					CheckTimeKey();
				}
				return;
			}
		}
		Log.Instance.Error((ELogModule)278, (ELogAuthor)59, "[LevelFlowWaitSplineMoveAction] 行为传入的实体未找到", new ReadOnlySpan<(string, object)>(("PbDataId", (object)EntityId)));
		FinishExecute(isSuccess: false);
	}

	protected override void OnTick(float deltaTime)
	{
		CheckTimeKey();
	}

	private void CheckTimeKey()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		BaseSplineMoveComponent? splineMoveComponent = SplineMoveComponent;
		if (splineMoveComponent != null && ((EntityComponent)splineMoveComponent).Valid)
		{
			BaseActorComponent? actorComponent = ActorComponent;
			if (actorComponent != null && ((EntityComponent)actorComponent).Valid)
			{
				USplineComponent? splineComponent = SplineComponent;
				if (splineComponent != null && ((UnrealObject)splineComponent).IsValid())
				{
					USplineComponent? splineComponent2 = SplineComponent;
					FVectorDouble val = ActorComponent.ActorLocationProxy.ToUeVector(false);
					if (splineComponent2.D_FindInputKeyClosestToWorldLocationInGravity(ref val, ActorComponent.ActorGravityDirectProxy.ToUeVectorOld(), 100000f) >= TimeKey)
					{
						FinishExecute(isSuccess: true);
					}
					return;
				}
			}
		}
		FinishExecute(isSuccess: false);
	}

	protected override void OnReset()
	{
		SplineMoveComponent = null;
		ActorComponent = null;
		SplineComponent = null;
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		buffer[2] = ("EntityId", EntityId);
		buffer[3] = ("SplineId", SplineId);
		buffer[4] = ("TimeKey", TimeKey);
		instance.Info((ELogModule)278, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
