using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventStopSceneItemMove : LevelEventBase
{
	private StopSceneItemMove? Params;

	public LevelEventStopSceneItemMove(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "参数配置错误", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: false);
		}
		else
		{
			Params = (StopSceneItemMove?)(object)((inParams is StopSceneItemMove) ? inParams : null);
			List<int> entityIds = Params.EntityIds;
			CreateWaitEntityTask(entityIds);
		}
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_039e: Unknown result type (might be due to invalid IL or missing references)
		//IL_03a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		//IL_0264: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_029a: Unknown result type (might be due to invalid IL or missing references)
		if (Params == null)
		{
			return;
		}
		List<int> entityIds = Params.EntityIds;
		List<(Entity, Vector, Nullable)> list = new List<(Entity, Vector, Nullable)>();
		SceneItemStopRequest val = SceneItemStopRequest.Create();
		bool flag = (int)Params.StopType.GetValueOrDefault() == 1;
		foreach (int item in entityIds)
		{
			SceneItemStopInfo val2 = SceneItemStopInfo.Create();
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(item);
			if (entityByPbDataId == null || !entityByPbDataId.Valid)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "实体不合法", new ReadOnlySpan<(string, object)>(("entityId", (object)item)));
				continue;
			}
			SceneItemMoveComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemMoveComponent>();
			if (component == null || !((EntityComponent)component).Valid)
			{
				Log.Instance.Error((ELogModule)10, (ELogAuthor)32, "Entity找不到SceneItemMoveComponent", new ReadOnlySpan<(string, object)>(("entityId", (object)item)));
				continue;
			}
			(bool, FVectorDouble, FVectorDouble)? tuple = null;
			if (flag)
			{
				tuple = component.GetNextTarget();
			}
			CreatureDataComponent component2 = ((Entity)entityByPbDataId.Entity).GetComponent<CreatureDataComponent>();
			BaseActorComponent component3 = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>();
			val2.EntityId = MathUtils.Instance.NumberToLong(component2.GetCreatureDataId());
			val2.Location = Vector.Create();
			val2.Location.X = (float)component3.ActorLocationProxy.X;
			val2.Location.Y = (float)component3.ActorLocationProxy.Y;
			val2.Location.Z = (float)component3.ActorLocationProxy.Z;
			(WorldEntity, Vector, Nullable) tuple2 = (entityByPbDataId.Entity, Vector.Create((IVector)(object)component3.ActorLocationProxy), (!tuple.HasValue || !tuple.GetValueOrDefault().Item1) ? ((Nullable)null) : tuple?.Item3);
			if (flag && tuple.Value.Item1)
			{
				val2.Location.X = (float)tuple.Value.Item2.X;
				val2.Location.Y = (float)tuple.Value.Item2.Y;
				val2.Location.Z = (float)tuple.Value.Item2.Z;
				tuple2.Item2 = Vector.Create((IVector)(object)tuple.Value.Item2);
				tuple2.Item3 = tuple.Value.Item3;
			}
			if (component.IsMoving)
			{
				val.StopInfos.Add(val2);
			}
			(WorldEntity, Vector, Nullable) tuple3 = tuple2;
			list.Add(((Entity)(object)tuple3.Item1, tuple3.Item2, tuple3.Item3));
		}
		Net.Instance.Call((ERequestMessageId)29926, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			SceneItemStopResponse val4 = (SceneItemStopResponse)msg;
			if ((int)val4.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val4.ErrorCode, (EResponseMessageId)20130);
			}
		}), 0);
		foreach (var item2 in list)
		{
			SceneItemMoveComponent component4 = item2.Item1.GetComponent<SceneItemMoveComponent>();
			component4.StopMove();
			Vector val3 = Vector.Create((IVector)(object)item2.Item1.GetComponent<BaseActorComponent>()?.ActorLocationProxy);
			if (item2.Item3.HasValue)
			{
				double num = Vector.Distance(val3, item2.Item2);
				FVectorDouble value = item2.Item3.Value;
				double num2 = num / value.Size();
				component4.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)item2.Item2, (float)num2));
			}
		}
	}

	protected override void OnReset()
	{
		Params = null;
	}
}
