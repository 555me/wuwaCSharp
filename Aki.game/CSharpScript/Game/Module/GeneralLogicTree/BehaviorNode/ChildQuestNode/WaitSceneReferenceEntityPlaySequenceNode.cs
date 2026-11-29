using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.NewWorld.SceneItem;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class WaitSceneReferenceEntityPlaySequenceNode(int nodeId) : TickBehaviorNode(nodeId)
{
	private int PbDataId;

	private string Mark = "";

	private bool SubmitSuccess;

	private readonly List<int> InnerCorrelativeEntities = new List<int>();

	protected override List<int> CorrelativeEntities => InnerCorrelativeEntities;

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
		WaitUntilLevelSequenceReachMark val2 = (WaitUntilLevelSequenceReachMark)(object)((condition is WaitUntilLevelSequenceReachMark) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		PbDataId = val2.EntityId;
		InnerCorrelativeEntities.Clear();
		InnerCorrelativeEntities.Add(PbDataId);
		Mark = val2.Mark;
		return true;
	}

	protected override void OnStart(ENodeStatusUpdateReason reason)
	{
		base.OnStart(reason);
		SubmitSuccess = false;
	}

	protected override void OnTick(float delta)
	{
		if (SubmitSuccess)
		{
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(PbDataId);
		if (entityByPbDataId == null)
		{
			return;
		}
		WorldEntity? entity = entityByPbDataId.Entity;
		if (((entity != null) ? new bool?(((ObjectBase)entity).Valid) : ((bool?)null)) == true && ((Entity)entityByPbDataId.Entity).IsInit)
		{
			SceneItemReferenceComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<SceneItemReferenceComponent>();
			if (component == null)
			{
				RemoveTimer();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("treeConfigId", TreeConfigId);
				buffer[1] = ("nodeId", NodeId);
				buffer[2] = ("pbDataId", PbDataId);
				instance.Error((ELogModule)157, (ELogAuthor)19, "WaitSceneReferenceEntityPlaySequenceNode.OnTick:找不到实体身上的SceneItemReferenceComponent组件", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (component.IsPlayToMarkFinished(Mark))
			{
				SubmitNode();
			}
		}
	}

	protected override void OnAfterSubmit(bool submitSuccess)
	{
		base.OnAfterSubmit(submitSuccess);
		SubmitSuccess = submitSuccess;
	}
}
