using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillChainItem : UiPanelBase
{
	protected readonly List<RoleSkillTreeSkillItemBase> SkillNodeItemList = new List<RoleSkillTreeSkillItemBase>();

	protected readonly List<UUIItem> LineItemList = new List<UUIItem>();

	protected bool IsSkillBranchEnable;

	public void Update(int roleId, int startSkillNodeId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		SkillNodeItemList[0].Update(roleId, startSkillNodeId);
		SkillTree value = RoleSkillConfig.Instance.GetSkillTreeNode(startSkillNodeId).Value;
		int nodeIndex = value.NodeIndex;
		RoleDataBase roleDataBase = RoleModel.Instance.GetRoleInstanceById(roleId);
		if (roleDataBase == null)
		{
			roleDataBase = RoleModel.Instance.GetRoleDataById(roleId);
		}
		IReadOnlyList<SkillTree> roleSkillTreeConfig = roleDataBase.GetRoleSkillTreeConfig();
		for (int i = 1; i < SkillNodeItemList.Count; i++)
		{
			foreach (SkillTree item in roleSkillTreeConfig)
			{
				SkillTree current = item;
				if (current.ParentNodesLength == 1 && current.ParentNodes(0) == nodeIndex)
				{
					SkillNodeItemList[i].Update(roleId, current.Id);
					nodeIndex = current.NodeIndex;
					break;
				}
			}
		}
		RefreshLine();
	}

	public void RefreshLine()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < LineItemList.Count; i++)
		{
			int num = i + 1;
			if (num >= SkillNodeItemList.Count)
			{
				break;
			}
			RoleSkillTreeSkillItemBase roleSkillTreeSkillItemBase = SkillNodeItemList[num];
			int skillNodeId = roleSkillTreeSkillItemBase.GetSkillNodeId();
			int roleId = roleSkillTreeSkillItemBase.GetRoleId();
			int roleSkillTreeNodeLevel = RoleModel.Instance.GetRoleSkillTreeNodeLevel(roleId, skillNodeId);
			UUIItem val = LineItemList[i];
			bool flag = roleSkillTreeNodeLevel == 0;
			Nullable val2 = val.changeColor;
			val.SetChangeColor(flag, ref val2);
		}
	}

	public void OnNodeLevelChange(int nodeId)
	{
		foreach (RoleSkillTreeSkillItemBase skillNodeItem in SkillNodeItemList)
		{
			skillNodeItem.OnNodeLevelChange(nodeId);
		}
		RefreshLine();
	}

	public IReadOnlyList<RoleSkillTreeSkillItemBase> GetSkillNodeItems()
	{
		return SkillNodeItemList;
	}

	public void SetSkillBranchEnable(bool isEnable)
	{
		IsSkillBranchEnable = isEnable;
	}

	public void OnSkillBranchChanged()
	{
		foreach (RoleSkillTreeSkillItemBase skillNodeItem in SkillNodeItemList)
		{
			skillNodeItem.OnSkillBranchChanged();
		}
	}

	public UUIItem? FindDoubleTagSkillTog()
	{
		foreach (RoleSkillTreeSkillItemBase skillNodeItem in SkillNodeItemList)
		{
			if (skillNodeItem != null && skillNodeItem.HasActiveBranchItem())
			{
				return skillNodeItem.GetRootItem();
			}
		}
		return null;
	}
}
