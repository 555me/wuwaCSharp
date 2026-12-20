using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleSummaryRoleItem : UiPanelBase
{
	private GenericScrollViewNew<RogueBattleMapRoleLayoutGrid, IRogueBattleMapRoleGridInfo>? LoopScroll;

	protected List<AttributeItem> AttributeItemList = new List<AttributeItem>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(6, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickMore)) };
	}

	protected override void OnStart()
	{
		LoopScroll = new GenericScrollViewNew<RogueBattleMapRoleLayoutGrid, IRogueBattleMapRoleGridInfo>(GetScrollViewWithScrollbar(5), CreateLoopItem);
		InitAttributeItemList();
	}

	protected override void OnBeforeShow()
	{
		UpdateAttribute();
		RefreshFormation();
	}

	protected override void OnBeforeDestroy()
	{
		LoopScroll = null;
		foreach (AttributeItem attributeItem in AttributeItemList)
		{
			attributeItem.Destroy();
		}
		AttributeItemList.Clear();
	}

	private RogueBattleMapRoleLayoutGrid CreateLoopItem()
	{
		return new RogueBattleMapRoleLayoutGrid();
	}

	private void RefreshFormation()
	{
		List<IRogueBattleMapRoleGridInfo> list = new List<IRogueBattleMapRoleGridInfo>();
		List<SceneTeamItem> teamNormalRoleItems = SceneTeamModel.Instance.GetTeamNormalRoleItems();
		List<int> list2 = new List<int> { teamNormalRoleItems[0].GetConfigId };
		for (int i = 1; i < teamNormalRoleItems.Count; i++)
		{
			RogueBattleMapRoleGridInfo item = new RogueBattleMapRoleGridInfo
			{
				ConfigId = teamNormalRoleItems[i].GetConfigId,
				IsGain = true,
				NeedLevel = false
			};
			list.Add(item);
			list2.Add(teamNormalRoleItems[i].GetConfigId);
		}
		RogueBattleModel.Instance.SummaryRoleList = list2;
		LoopScroll?.RefreshByData(list);
	}

	private void InitAttributeItemList()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(2);
		UUIItem val = null;
		int count = intArrayConfig.Count;
		for (int i = 0; i < count; i++)
		{
			val = ((i != 0) ? LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item) : item2);
			int id = intArrayConfig[i];
			AttributeItem attributeItem = new AttributeItem();
			attributeItem.CreateThenShowByActor(((UActorComponent)val).GetOwner());
			attributeItem.UpdateParam(id, isRatio: false);
			if (count > 2 && i % 2 == 0)
			{
				attributeItem.SetBgActive(bActive: true);
			}
			else
			{
				attributeItem.SetBgActive(bActive: false);
			}
			AttributeItemList.Add(attributeItem);
		}
	}

	protected void UpdateAttribute()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("RoleAttributeDisplay6");
		SceneTeamItem sceneTeamItem = SceneTeamModel.Instance.GetTeamNormalRoleItems()[0];
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(sceneTeamItem.GetConfigId);
		for (int i = 0; i < AttributeItemList.Count; i++)
		{
			AttributeItem attributeItem = AttributeItemList[i];
			int id = intArrayConfig[i];
			float showAttributeValueById = roleDataById.GetShowAttributeValueById(id);
			attributeItem.SetCurrentValue(showAttributeValueById);
			attributeItem.SetActive(visibility: true);
		}
	}

	private void OnClickMore()
	{
		SceneTeamItem sceneTeamItem = SceneTeamModel.Instance.GetTeamNormalRoleItems()[0];
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(sceneTeamItem.GetConfigId);
		UiManager.Instance.OpenView(EUiViewName.RoleAttributeDetailView, roleDataById.GetShowAttrList());
	}
}
