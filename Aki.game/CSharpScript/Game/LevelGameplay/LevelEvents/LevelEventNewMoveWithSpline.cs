using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventNewMoveWithSpline : LevelEventBase
{
	public LevelEventNewMoveWithSpline(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		NewMoveWithSpline val = (NewMoveWithSpline)(object)((inParams is NewMoveWithSpline) ? inParams : null);
		if (GeneralContext.ExtractContext<SplinePointArrivalContext>(BaseContext ?? context, EGeneralContextType.SplinePointArrival) != null)
		{
			TryClientSceneItemSplineMove(val);
		}
		FinishExecute(value: true);
	}

	private void TryClientSceneItemSplineMove(NewMoveWithSpline @params)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		if ((int)@params.MoveTarget.Type != 2)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)40, "[LevelEventNewMoveWithSpline] 新样条运动客户端先行: 非SceneItem目标，跳过客户端先行", new ReadOnlySpan<(string, object)>(("SplineEntityId", (object)@params.SplineEntityId)));
			return;
		}
		if (!IsAsync)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)40, "[LevelEventNewMoveWithSpline] 新样条运动客户端先行: 不支持同步行为，跳过客户端先行", new ReadOnlySpan<(string, object)>(("SplineEntityId", (object)@params.SplineEntityId)));
			return;
		}
		INewSplineMoveTarget moveTarget = @params.MoveTarget;
		ISceneItemNewSplineMoveTarget val = (ISceneItemNewSplineMoveTarget)(object)((moveTarget is ISceneItemNewSplineMoveTarget) ? moveTarget : null);
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(val.EntityId);
		object obj;
		if (entityByPbDataId == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = entityByPbDataId.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<SceneItemMoveComponent>() : null);
		}
		SceneItemMoveComponent sceneItemMoveComponent = (SceneItemMoveComponent)obj;
		if (sceneItemMoveComponent == null || !((EntityComponent)sceneItemMoveComponent).Valid)
		{
			Log.Instance.Warn((ELogModule)76, (ELogAuthor)40, "[LevelEventNewMoveWithSpline] SceneItemMoveComponent无效，跳过客户端先行移动", new ReadOnlySpan<(string, object)>(("PbDataId", (object)val.EntityId)));
			return;
		}
		ISceneItemSplineMoveConfig sceneItemSplineMoveConfig = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralConfig();
		if (!SceneItemSplineMoveTaskUtils.ParseNewMoveWithSplineActionToGeneralConfig(@params, sceneItemSplineMoveConfig))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", val.EntityId);
			buffer[1] = ("SplineEntityId", @params.SplineEntityId);
			instance.Warn((ELogModule)76, (ELogAuthor)40, "[LevelEventNewMoveWithSpline] 解析新样条配置失败，跳过客户端先行", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SceneItemSplineMoveRuntimeData sceneItemSplineMoveRuntimeData = SceneItemSplineMoveTaskUtils.CreateDefaultGeneralRuntimeData();
		if (@params.IsStartFromCurrentPos == true)
		{
			object obj2;
			if (entityByPbDataId == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity2 = entityByPbDataId.Entity;
				obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj2;
			if (baseActorComponent != null)
			{
				sceneItemSplineMoveRuntimeData.CurPos = Vector.Create((IVector)(object)baseActorComponent.ActorLocationProxy);
				sceneItemSplineMoveRuntimeData.CurRot = Rotator.Create((IRotator)(object)baseActorComponent.ActorRotationProxy);
			}
		}
		if (sceneItemMoveComponent.GetCurSplineMoveTask() != null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", val.EntityId);
			buffer2[1] = ("SplineEntityId", @params.SplineEntityId);
			instance2.Info((ELogModule)76, (ELogAuthor)40, "[LevelEventNewMoveWithSpline] 样条运动中，客户端先行切轨", (ReadOnlySpan<(string, object)>)buffer2);
			sceneItemMoveComponent.SwitchSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = @params.SplineEntityId,
				SplineMoveConfig = sceneItemSplineMoveConfig,
				EnableSplineMoveSync = true,
				EnableMovementSync = false,
				NeedMoveToStartPoint = false,
				SplineMoveRuntimeData = sceneItemSplineMoveRuntimeData,
				Context = BaseContext
			});
		}
		else
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", val.EntityId);
			buffer3[1] = ("SplineEntityId", @params.SplineEntityId);
			instance3.Info((ELogModule)76, (ELogAuthor)40, "[LevelEventNewMoveWithSpline] 未在样条运动中，客户端先行启动新样条", (ReadOnlySpan<(string, object)>)buffer3);
			sceneItemMoveComponent.StartSplineMoveTask(new SceneItemSplineMoveTaskParam
			{
				SplineId = @params.SplineEntityId,
				SplineMoveConfig = sceneItemSplineMoveConfig,
				EnableSplineMoveSync = true,
				EnableMovementSync = false,
				NeedMoveToStartPoint = false,
				SplineMoveRuntimeData = sceneItemSplineMoveRuntimeData,
				Context = BaseContext
			});
		}
	}
}
