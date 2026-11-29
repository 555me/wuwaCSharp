using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResSkillGridPanel : UiPanelBase, IGridProxy<List<RogueResTalentTree>>
{
	public List<RogueResSkillNode> NodeMap = new List<RogueResSkillNode>();

	public List<RogueResTalentTree> NodeDataList = new List<RogueResTalentTree>();

	private IGridProxy<List<RogueResTalentTree>> GridProxyImplementation;

	public IScrollViewDelegate<IGridProxy<List<RogueResTalentTree>>, List<RogueResTalentTree>>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem))
		};
	}

	public RogueResSkillNode GetNodeByPos(int pos)
	{
		return NodeMap[pos];
	}

	protected override void OnStart()
	{
	}

	public void BuildNode()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		foreach (RogueResTalentTree nodeData in NodeDataList)
		{
			RogueResTalentTree current = nodeData;
			Nullable config = ConfigRogueResSortById.GetConfig(current.Id, true);
			RogueResSort value = config.Value;
			UUIItem item = GetItem(value.Row);
			RogueResSkillNode skillNode = new RogueResSkillNode(item, current, RootItem);
			while (true)
			{
				int count = NodeMap.Count;
				value = config.Value;
				if (count > value.Row)
				{
					break;
				}
				NodeMap.Add(null);
			}
			List<RogueResSkillNode> nodeMap = NodeMap;
			value = config.Value;
			nodeMap[value.Row] = skillNode;
			UniTaskExtensions.ContinueWith(skillNode.CreateThenShowByResourceIdAsync("RoguelikeSkillNodeB", item), (Action)(() =>
			{
				skillNode.Refresh();
			}));
		}
	}

	public void Refresh(List<RogueResTalentTree> data, bool isSelected, int gridIndex)
	{
		NodeDataList = data;
		BuildNode();
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(List<RogueResTalentTree> data, int gridIndex)
	{
		return GridIndex;
	}
}
