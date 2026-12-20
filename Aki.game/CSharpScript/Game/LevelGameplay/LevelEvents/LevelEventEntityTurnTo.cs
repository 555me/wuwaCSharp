using System;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Npc.Logics;
using Google.Protobuf;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventEntityTurnTo : LevelEventBase
{
	private EntityTurnTo? Param;

	private EntityHandle? EntityHandle;

	public LevelEventEntityTurnTo(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		Param = (EntityTurnTo?)(object)((inParams is EntityTurnTo) ? inParams : null);
		CreateWaitEntityTask(Param.EntityId);
	}

	protected override void ExecuteWhenEntitiesReady()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected I4, but got Unknown
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_0279: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(Param.EntityId);
		if (entityByPbDataId == null || !entityByPbDataId.IsInit)
		{
			FinishExecute(value: true);
			return;
		}
		BasePerformComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<BasePerformComponent>();
		if (component == null)
		{
			FinishExecute(value: true);
			return;
		}
		Vector val = null;
		Nullable val2 = null;
		EActorTurnToMode type = Param.Target.Type;
		switch (type - 2)
		{
		case 0:
		{
			CreatureModel instance = CreatureModel.Instance;
			IActorTurnToData target2 = Param.Target;
			EntityHandle? entityByPbDataId2 = instance.GetEntityByPbDataId(((IActorTurnToEntityData)((target2 is IActorTurnToEntityData) ? target2 : null)).EntityId);
			object obj2;
			if (entityByPbDataId2 == null)
			{
				obj2 = null;
			}
			else
			{
				WorldEntity? entity2 = entityByPbDataId2.Entity;
				obj2 = ((entity2 != null) ? ((Entity)entity2).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent2 = (BaseActorComponent)obj2;
			if (baseActorComponent2 != null)
			{
				val = Vector.Create((IVector)(object)baseActorComponent2.ActorLocationProxy);
				val2 = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(baseActorComponent2);
			}
			break;
		}
		case 1:
		{
			val = Vector.Create();
			Vector val3 = val;
			IActorTurnToData target = Param.Target;
			val3.FromConfigVector(((IActorTurnToPositionData)((target is IActorTurnToPositionData) ? target : null)).Pos);
			val2 = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(val);
			break;
		}
		case 2:
		{
			EntityHandle? getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
			object obj;
			if (getCurrentEntity == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
			}
			BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
			if (baseActorComponent != null)
			{
				val = Vector.Create((IVector)(object)baseActorComponent.ActorLocationProxy);
				val2 = OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(baseActorComponent);
			}
			break;
		}
		}
		if (val == null)
		{
			FinishExecute(value: true);
			return;
		}
		CharacterActorComponent component2 = ((Entity)entityByPbDataId.Entity).GetComponent<CharacterActorComponent>();
		CommonNpcPerformComponent component3 = ((Entity)entityByPbDataId.Entity).GetComponent<CommonNpcPerformComponent>();
		bool flag = Param.UseLookAtForSmallAngle == true && component2 != null && component3 != null && NpcTurnToLookAtUtils.ShouldUseLookAtForSmallAngle(component2, val);
		if (!flag)
		{
			BaseActorComponent component4 = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>();
			Vector val4 = Vector.Create();
			Rotator val5 = Rotator.Create();
			val.Subtraction(component4.ActorLocationProxy, val4);
			val4.ToOrientationRotator((IRotator)(object)val5);
			val5.Pitch = 0f;
			val5.Roll = 0f;
			EntitySimplyMoveInfoPackagePush val6 = EntitySimplyMoveInfoPackagePush.Create();
			EntitySimplyMoveInfo val7 = EntitySimplyMoveInfo.Create();
			val7.EntityId = entityByPbDataId.CreatureDataId;
			val7.Location = component4.ActorLocationProxy.ToProtocolVector();
			val7.Rotation = val5.ToProtocolRotator();
			val6.MoveInfos.Add(val7);
			Net.Instance.Send((EPushMessageId)27962, (IMessage)(object)val6);
		}
		TurnParam param = new TurnParam
		{
			TargetLocation = val,
			UseLookAtForThisTurn = flag,
			SightTarget = (val2 ?? OneOf<BaseActorComponent, Vector, AActor>.op_Implicit(val))
		};
		if (!IsAsync)
		{
			EntityHandle = entityByPbDataId;
			EventSystem.Instance.AddWithTarget<ERemoveEntityType, EntityHandle>(entityByPbDataId, EEventName.RemoveEntity, OnRemoveEntity);
			component.PerformTurn(EPerformMode.Action, param, null, OnEnd);
		}
		else
		{
			component.PerformTurn(EPerformMode.Action, param);
			FinishExecute(value: true);
		}
	}

	private void OnRemoveEntity(ERemoveEntityType removeType, EntityHandle handle)
	{
		if (EntityHandle == handle)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)27, "实体被移除 LevelEventEntityTurnTo保底结束", new ReadOnlySpan<(string, object)>(("PbDataId", (object)handle.PbDataId)));
			OnEnd(0);
		}
	}

	private void OnEnd(int _)
	{
		if (EventSystem.Instance.HasWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity))
		{
			EventSystem.Instance.RemoveWithTarget<ERemoveEntityType, EntityHandle>(EntityHandle, EEventName.RemoveEntity, OnRemoveEntity);
		}
		FinishExecute(value: true);
	}
}
