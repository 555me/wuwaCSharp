using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryRoleInfoPanel : UiPanelBase
{
	internal enum EComponentType
	{
		SkillTypeNameText,
		SkillNameText,
		SkillInfoText,
		EquipInfoVerticalLayout,
		EquipInfoItem,
		EquipTitleItem
	}

	private int RoleId;

	private GenericLayout<HonamiStoryEquipItemInfoItem, IHonamiStoryTipsBuffInfo>? ActiveLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ActiveLayout = new GenericLayout<HonamiStoryEquipItemInfoItem, IHonamiStoryTipsBuffInfo>((UUILayoutBase)(object)GetVerticalLayout(3), CreateEquipItemInfoItem);
	}

	private HonamiStoryEquipItemInfoItem CreateEquipItemInfoItem()
	{
		return new HonamiStoryEquipItemInfoItem();
	}

	public void SetData(int roleId)
	{
		RoleId = roleId;
		RefreshEquipInfo();
	}

	private void RefreshEquipInfo()
	{
		HonamiStoryRoleEquipData roleEquipDataByRoleId = HonamiStoryModel.Instance.GetRoleEquipDataByRoleId(RoleId);
		if (roleEquipDataByRoleId == null)
		{
			ActiveLayout?.SetActive(bActive: false);
			GetItem(5).SetUIActive(false);
			return;
		}
		List<HonamiStoryEquipItemData> equipRoleItemList = roleEquipDataByRoleId.GetEquipRoleItemList();
		List<IHonamiStoryTipsBuffInfo> list = new List<IHonamiStoryTipsBuffInfo>();
		foreach (HonamiStoryEquipItemData item in equipRoleItemList)
		{
			if (HonamiStoryUtil.CheckRolePowerValid(RoleId, item.GetRoleId()))
			{
				List<IHonamiStoryTipsBuffInfo> buffTempIdList = item.GetBuffTempIdList(fromTeamView: true);
				if (buffTempIdList.Count > 0)
				{
					list.Add(buffTempIdList[0]);
				}
			}
		}
		bool flag = list.Count > 0;
		if (flag)
		{
			ActiveLayout?.RefreshByData(list);
		}
		ActiveLayout?.SetActive(flag);
		GetItem(5).SetUIActive(flag);
	}

	public void RefreshSkillInfo(string skillName, string skillInfo, string skillType, string[] skillInfoParam)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(1), skillName);
		if (skillInfoParam != null && skillInfoParam.Length != 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), skillInfo, skillInfoParam);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), skillInfo);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(skillType, true);
		}
		ActiveLayout?.RefreshWithoutDataSync();
	}
}
