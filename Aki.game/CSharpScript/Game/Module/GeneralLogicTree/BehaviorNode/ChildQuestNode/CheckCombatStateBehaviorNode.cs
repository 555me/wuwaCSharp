using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.NewWorld.Common.Component;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class CheckCombatStateBehaviorNode(int nodeId) : TickBehaviorNode(nodeId)
{
	private int CheckGameplayTag;

	private int EntityDataId;

	private readonly List<int> InnerCorrelativeEntities = new List<int>();

	private bool IsEquip = true;

	protected override List<int> CorrelativeEntities => InnerCorrelativeEntities;

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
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
		IDetectCombatStateCondition val2 = (IDetectCombatStateCondition)(object)((condition is IDetectCombatStateCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		EntityDataId = val2.EntityId;
		InnerCorrelativeEntities.Clear();
		InnerCorrelativeEntities.Add(val2.EntityId);
		if (EntityDataId == 0)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "行为树检测实体的GameplayTag时，实体不存在", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CheckGameplayTag = GameplayTagUtils.GetTagIdByName(val2.State);
		if (CheckGameplayTag == 0)
		{
			Log.Instance.Error((ELogModule)154, (ELogAuthor)19, "行为树检测的GameplayTag不存在", new ReadOnlySpan<(string, object)>(("tag", (object)val2.State)));
			return false;
		}
		IsEquip = (int)val2.Compare.GetValueOrDefault() != 1;
		return true;
	}

	protected override void OnTick(float _)
	{
		if (Submitting || CheckGameplayTag == 0)
		{
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(EntityDataId);
		if (entityByPbDataId == null || !entityByPbDataId.IsInit)
		{
			return;
		}
		BaseTagComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<BaseTagComponent>();
		if (component == null)
		{
			component = ((Entity)entityByPbDataId.Entity).GetComponent<LevelTagComponent>();
			if (component == null)
			{
				return;
			}
		}
		if (component.HasTag(CheckGameplayTag))
		{
			if (IsEquip)
			{
				SubmitNode();
			}
		}
		else if (!IsEquip)
		{
			SubmitNode();
		}
	}
}
