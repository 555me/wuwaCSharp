using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemDeliver;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class DeliverBehaviorNode(int nodeId) : ChildQuestNodeBase(nodeId)
{
	private int InnerInteractEntityDataId;

	private IAddInteractOption? InnerInteractOption;

	private List<IHandInItem>? HandInItems;

	private IHandInGroup? HandInGroup;

	private string DescText = "";

	private string? TitleText;

	public bool CanRepeat;

	private readonly List<int> InnerCorrelativeEntities = new List<int>();

	protected override List<int> CorrelativeEntities => InnerCorrelativeEntities;

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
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
		IHandInItemsCondition val2 = (IHandInItemsCondition)(object)((condition is IHandInItemsCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		IAddInteractOption addOption = val2.AddOption;
		if ((int)addOption.Option.Type.Type != 1)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)19, "交付道具任务配置的交互类型错误，应配置行为序列类型的交互", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		HandInItems = val2.HandInItems.Items;
		HandInGroup = val2.HandInItems.GroupConfig;
		DescText = val2.HandInItems.TidDescText;
		TitleText = val2.HandInItems.TidTitleText;
		CanRepeat = val2.HandInItems.RepeatItems;
		InnerInteractEntityDataId = addOption.EntityId;
		InnerInteractOption = addOption;
		InnerCorrelativeEntities.Clear();
		InnerCorrelativeEntities.Add(addOption.EntityId);
		return true;
	}

	protected override void OnDestroy()
	{
		InnerInteractOption = null;
		HandInItems = null;
		base.OnDestroy();
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		EventSystem.Instance.Add<string>(EEventName.DynamicInteractServerResponse, OnDynamicInteract);
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		EventSystem.Instance.Remove<string>(EEventName.DynamicInteractServerResponse, OnDynamicInteract);
		base.RemoveEventsOnChildQuestEnd();
	}

	private void OnDynamicInteract(string optionGuid)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (InnerInteractOption == null || InnerInteractOption.Option.Guid != optionGuid)
		{
			return;
		}
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(InnerInteractEntityDataId);
		if (entityByPbDataId == null)
		{
			Log.Instance.Error((ELogModule)106, (ELogAuthor)59, "交付道具的NPC不存在", new ReadOnlySpan<(string, object)>(("实体Id", (object)InnerInteractEntityDataId)));
			return;
		}
		string npcName = ((Entity)entityByPbDataId.Entity).GetComponent<PawnInfoManageComponent>()?.PawnName ?? "";
		if (HandInItems != null)
		{
			ItemDeliverController.Instance.OpenItemDeliverViewByHandInItem(HandInItems, npcName, TitleText, DescText, Context);
		}
		else if (HandInGroup != null)
		{
			ItemDeliverController.Instance.OpenItemDeliverViewByHandInGroup(HandInGroup, npcName, TitleText, DescText, Context);
		}
	}
}
