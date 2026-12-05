using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseTalentTreeViewModel
{
	public List<Action<TrapDefenseTalentTreeNodeData, bool>> DelegatesOnNodeSelect = new List<Action<TrapDefenseTalentTreeNodeData, bool>>();

	public TrapDefenseTalentTreeNodeData? SelectedNode;

	public static TrapDefenseTalentTreeViewModel Create()
	{
		return new TrapDefenseTalentTreeViewModel();
	}

	public void AddDelegateOnNodeSelect(Action<TrapDefenseTalentTreeNodeData, bool> @delegate)
	{
		DelegatesOnNodeSelect.Add(@delegate);
	}

	public void RemoveDelegateOnNodeSelect(Action<TrapDefenseTalentTreeNodeData, bool> @delegate)
	{
		int num = DelegatesOnNodeSelect.IndexOf(@delegate);
		if (num != -1)
		{
			DelegatesOnNodeSelect.RemoveAt(num);
		}
	}

	public void SelectNode(TrapDefenseTalentTreeNodeData node, bool shouldScroll)
	{
		if (node != null && (SelectedNode == null || SelectedNode.Id != node.Id))
		{
			SelectedNode = node;
			NotifyNodeSelect(node, shouldScroll);
		}
	}

	private void NotifyNodeSelect(TrapDefenseTalentTreeNodeData node, bool shouldScroll)
	{
		foreach (Action<TrapDefenseTalentTreeNodeData, bool> item in DelegatesOnNodeSelect)
		{
			item(node, shouldScroll);
		}
	}

	public void OnViewClose()
	{
		DelegatesOnNodeSelect = new List<Action<TrapDefenseTalentTreeNodeData, bool>>();
		SelectedNode = null;
	}
}
