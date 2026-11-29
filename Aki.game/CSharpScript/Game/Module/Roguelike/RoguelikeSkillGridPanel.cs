using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSkillGridPanel : UiPanelBase, IGridProxy<List<RogueTalentTree>>
{
	private class ERoguelikeSkillGridPanelDefine
	{
		public const int Pos1 = 0;

		public const int Pos2 = 1;

		public const int Pos3 = 2;
	}

	public List<RoguelikeSkillNode> NodeMap = new List<RoguelikeSkillNode>();

	public List<RogueTalentTree> NodeDataList = new List<RogueTalentTree>();

	public IScrollViewDelegate<IGridProxy<List<RogueTalentTree>>, List<RogueTalentTree>>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public RoguelikeSkillNode GetNodeByPos(int pos)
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
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		foreach (RogueTalentTree nodeData in NodeDataList)
		{
			RogueTalentTree current = nodeData;
			UUIItem item = GetItem(current.Row);
			RoguelikeSkillNode skillNode = new RoguelikeSkillNode(item, current, RootItem);
			while (NodeMap.Count <= current.Row)
			{
				NodeMap.Add(null);
			}
			NodeMap[current.Row] = skillNode;
			UniTaskExtensions.ContinueWith(skillNode.CreateThenShowByResourceIdAsync("RoguelikeSkillNodeB", item), (Action)(() =>
			{
				skillNode.Refresh();
			}));
		}
	}

	public void Refresh(List<RogueTalentTree> data, bool isSelected, int gridIndex)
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

	public object GetKey(List<RogueTalentTree> data, int gridIndex)
	{
		return null;
	}
}
