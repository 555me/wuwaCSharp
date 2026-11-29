using Aki.Protocol;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelGeneralContextUtil
{
	public static GeneralContext? CreateByServerContext(GameCtxPb? contextPb)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Invalid comparison between Unknown and I4
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected I4, but got Unknown
		//IL_0453: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Expected I4, but got Unknown
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_013b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_0173: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0421: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Invalid comparison between Unknown and I4
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Invalid comparison between Unknown and I4
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		if (contextPb == null)
		{
			return null;
		}
		GeneralContext result = null;
		GameCtxType ctxType = contextPb.CtxType;
		if ((int)ctxType <= 76)
		{
			switch (ctxType - 1)
			{
			default:
				if ((int)ctxType == 76)
				{
					result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.CompositionConditionEnterAction.BehaviorTreeCtx);
				}
				break;
			case 0:
				result = CreateEntityContext(contextPb.CtxType, contextPb.Entity);
				break;
			case 1:
				result = CreateEntityContext(contextPb.CtxType, contextPb.NormalInteract.EntityCtx);
				break;
			case 2:
				result = CreateDynamicInteractContext(contextPb.CtxType, contextPb.DynamicInteract.EntityCtx, contextPb.DynamicInteract.FinalOptionCtx);
				break;
			case 3:
				result = CreateEntityContext(contextPb.CtxType, contextPb.RandomInteract.EntityCtx);
				break;
			case 4:
				result = CreateEntityContext(contextPb.CtxType, contextPb.StateChangeAction.EntityCtx);
				break;
			case 5:
				result = CreateEntityContext(contextPb.CtxType, contextPb.EntityGroupAction.EntityCtx);
				break;
			case 6:
				result = CreateEntityContext(contextPb.CtxType, contextPb.EntityTrigger.EntityCtx);
				break;
			case 7:
				result = CreateEntityContext(contextPb.CtxType, contextPb.EntityLeaveTriggerCtx.EntityCtx);
				break;
			case 8:
				result = CreateEntityContext(contextPb.CtxType, contextPb.EntityDestructible.EntityCtx);
				break;
			case 9:
				result = CreateEntityContext(contextPb.CtxType, contextPb.EntityTimelineTrack.EntityCtx);
				break;
			case 20:
				result = CreateEntityContext(contextPb.CtxType, contextPb.EntityConditionListeningAction.EntityCtx);
				break;
			case 10:
				result = LevelPlayContext.Create(contextPb.LevelPlayOpenAction.LevelPlayId, contextPb.CtxType);
				break;
			case 11:
				result = LevelPlayContext.Create(contextPb.LevelPlayRewardAction.LevelPlayId, contextPb.CtxType);
				break;
			case 12:
				result = QuestContext.Create(contextPb.QuestActiveAction.QuestId, contextPb.CtxType);
				break;
			case 13:
				result = QuestContext.Create(contextPb.QuestAcceptAction.QuestId, contextPb.CtxType);
				break;
			case 14:
				result = QuestContext.Create(contextPb.QuestFinishAction.QuestId, contextPb.CtxType);
				break;
			case 15:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.ChildQuestNodeEnterAction.BehaviorTreeCtx);
				break;
			case 16:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.ChildQuestNodeFinishAction.BehaviorTreeCtx);
				break;
			case 19:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.CompositionEnterAction.BehaviorTreeCtx);
				break;
			case 24:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.ActionGroupNodeAction.BehaviorTreeCtx);
				break;
			case 21:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.PlayFlowChildQuestNode.BehaviorTreeCtx);
				break;
			case 22:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.HandInItemChildQuestNode.BehaviorTreeCtx);
				break;
			case 23:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.DoInteractChildQuestNode.BehaviorTreeCtx);
				break;
			case 18:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.FailedNodeAction.BehaviorTreeCtx);
				break;
			case 17:
				result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.SuccessNodeAction.BehaviorTreeCtx);
				break;
			case 32:
				result = FlowActionContext.Create(contextPb.FlowAction, contextPb.CtxType);
				break;
			case 25:
			case 26:
			case 27:
			case 28:
			case 29:
			case 30:
			case 31:
				break;
			}
		}
		else if ((int)ctxType != 89)
		{
			switch (ctxType - 104)
			{
			default:
				if ((int)ctxType == 4001)
				{
					result = CreateEntityContext(contextPb.CtxType, contextPb.FollowShooterInteractPointAction.EntityCtx);
				}
				break;
			case 0:
				result = QuestContext.Create(contextPb.RecallQuestActiveAction.RecallQuestId, contextPb.CtxType);
				break;
			case 1:
				result = QuestContext.Create(contextPb.RecallQuestAcceptAction.RecallQuestId, contextPb.CtxType);
				break;
			case 2:
				result = QuestContext.Create(contextPb.RecallQuestFinishAction.RecallQuestId, contextPb.CtxType);
				break;
			case 3:
				result = QuestContext.Create(contextPb.RecallQuestDestroyAction.RecallQuestId, contextPb.CtxType);
				break;
			}
		}
		else
		{
			result = CreateGeneralLogicTreeContext(contextPb.CtxType, contextPb.RollBlockGamePlayActionCtxPb.BehaviorTreeCtx);
		}
		return result;
	}

	private static GeneralLogicTreeContext CreateGeneralLogicTreeContext(GameCtxType subType, BehaviorTreeCtxPb contextPb)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		long treeIncId = MathUtils.Instance.LongToBigInt(contextPb.IncId);
		return GeneralLogicTreeContext.Create((BtType)contextPb.BtType, treeIncId, contextPb.BtId, contextPb.NodeId, subType);
	}

	private static EntityContext CreateEntityContext(GameCtxType subType, EntityCtxPb contextPb)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		long incId = contextPb.IncId;
		return EntityContext.Create(CreatureModel.Instance.GetEntity(incId)?.Id ?? 0, subType);
	}

	private static DynamicInteractContext CreateDynamicInteractContext(GameCtxType subType, EntityCtxPb entityContextPb, GameCtxPb finalContexrPb)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		long incId = entityContextPb.IncId;
		EntityHandle? entity = CreatureModel.Instance.GetEntity(incId);
		return DynamicInteractContext.Create(finalContexrpb: ((int)finalContexrPb.CtxType != 3) ? CreateByServerContext(finalContexrPb) : null, entityId: entity?.Id ?? 0, subType: subType);
	}
}
