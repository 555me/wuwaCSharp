using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleSkillBranchTipsItem : UiPanelBase
{
	private enum EComponent
	{
		RootItem,
		ContentLayout,
		ContentItem
	}

	private GenericLayout<RoleSkillBranchTipsContentItem, IRoleSkillBranchTipsContentItemData>? ContentLayout;

	private LevelSequencePlayer? LevelSequencePlayer;

	private bool IsTipsVisibleIntl;

	public bool IsTipsVisible => IsTipsVisibleIntl;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceStartEvent(OnSequenceStart);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		ContentLayout = new GenericLayout<RoleSkillBranchTipsContentItem, IRoleSkillBranchTipsContentItemData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateItem);
	}

	private RoleSkillBranchTipsContentItem CreateItem()
	{
		return new RoleSkillBranchTipsContentItem();
	}

	public void RefreshView(int roleId, bool showActivated = true)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		int roleCurrentBranchId = RoleModel.Instance.GetRoleCurrentBranchId(roleId);
		List<SkillBranch> roleBranchList = RoleConfig.Instance.GetRoleBranchList(roleId);
		List<IRoleSkillBranchTipsContentItemData> list = new List<IRoleSkillBranchTipsContentItemData>();
		foreach (SkillBranch item2 in roleBranchList)
		{
			SkillBranch current = item2;
			RoleSkillBranchTipsContentItemData item = new RoleSkillBranchTipsContentItemData
			{
				IconPath = current.Icon,
				TitleKey = current.Name,
				DescKey = current.Desc,
				IsHighlight = (showActivated && current.Id == roleCurrentBranchId)
			};
			list.Add(item);
		}
		ContentLayout.RefreshByData(list);
	}

	public void SetTipsVisible(bool isVisible, bool playAnim = true)
	{
		IsTipsVisibleIntl = isVisible;
		if (!playAnim)
		{
			GetRootItem().SetUIActive(isVisible);
			return;
		}
		LevelSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		if (isVisible)
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Start");
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
		}
	}

	private void OnSequenceStart(string sequenceName)
	{
		if (sequenceName == "Start".ToString())
		{
			GetRootItem().SetUIActive(true);
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Close".ToString())
		{
			GetRootItem().SetUIActive(false);
		}
	}
}
