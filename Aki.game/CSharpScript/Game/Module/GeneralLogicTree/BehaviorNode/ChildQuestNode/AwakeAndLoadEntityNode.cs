using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class AwakeAndLoadEntityNode : TickBehaviorNode
{
	private class ESubmitState
	{
		public const int BeforeSubmit = 0;

		public const int Submitting = 1;

		public const int Submitted = 2;
	}

	private List<int>? EntityIds;

	private int SubmitState;

	private bool NeedCheckVisible;

	public AwakeAndLoadEntityNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		IAwakeAndLoadEntityCondition val2 = (IAwakeAndLoadEntityCondition)(object)((condition is IAwakeAndLoadEntityCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		EntityIds = val2.EntityIds;
		IntervalTime = 1000f;
		NeedCheckVisible = val2.IsWaitForShow == true;
		return true;
	}

	protected override void OnTick(float _)
	{
		if (SubmitState != 0)
		{
			return;
		}
		if (EntityIds == null || EntityIds.Count == 0)
		{
			Submit();
			return;
		}
		foreach (int entityId in EntityIds)
		{
			if (CreatureModel.Instance.GetEntityData(entityId) == null)
			{
				Log.Instance.Error((ELogModule)9, (ELogAuthor)19, "GeneralLogicTree.AwakeAndLoadEntityNode 找不到实体配置", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				continue;
			}
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(entityId);
			if (entityByPbDataId == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("TreeConfigId", TreeConfigId);
				buffer[1] = ("NodeId", NodeId);
				buffer[2] = ("pbDataId", entityId);
				instance.Info((ELogModule)9, (ELogAuthor)19, "GeneralLogicTree.AwakeAndLoadEntityNode AOI范围外的实体", (ReadOnlySpan<(string, object)>)buffer);
				continue;
			}
			if (!entityByPbDataId.IsInit)
			{
				return;
			}
			SceneItemManipulatableComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemManipulatableComponent>();
			if (component != null && !component.LoadingBaseConfigFinish)
			{
				return;
			}
			SceneItemActorComponent component2 = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemActorComponent>();
			if (!NeedCheckVisible || component2 == null || component2.GetIsSceneInteractionLoadCompleted())
			{
				continue;
			}
			return;
		}
		Submit();
	}

	private void Submit()
	{
		if (!Blackboard.ContainTag(EBehaviorTreeTag.RollbackWaiting) && !Blackboard.IsSuspend())
		{
			OnBeforeSubmitNode();
			GeneralLogicTreeController.Instance.RequestSubmitAwakeAndLoadEntityNode(Context, OnAfterSubmitNode);
		}
	}

	private void OnBeforeSubmitNode()
	{
		SubmitState = 1;
	}

	private void OnAfterSubmitNode(bool submitSuccess)
	{
		SubmitState = (submitSuccess ? 2 : 0);
	}
}
