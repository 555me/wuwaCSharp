using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PersonalRoleDisplayItem : GridProxyAbstract<int>
{
	private int RoleId;

	private int GirdIndex;

	private TPersonalRoleDisplayItemClickFunction? OnClickCallback;

	public PersonalRoleDisplayItem(UUIItem item)
	{
		if (item != null)
		{
			CreateThenShowByActor(((UActorComponent)item).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClickItem)) };
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		InitAllItemState();
		RoleId = roleId;
		GirdIndex = gridIndex;
		((UUIItem)GetTexture(0)).SetUIActive(RoleId != -1);
		if (RoleId != -1)
		{
			bool flag = RoleModel.Instance.GetRoleInstanceById(RoleId) != null;
			GetItem(12).SetUIActive(!flag);
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
			RoleInfo value = roleConfig.Value;
			SetTextureByPath(value.RoleHeadIconBig, GetTexture(0));
			RefreshQualitySprite();
		}
	}

	private void RefreshQualitySprite()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId).Value;
		int qualityId = value.QualityId;
		Nullable roleQualityInfo = RoleConfig.Instance.GetRoleQualityInfo(qualityId);
		RoleQualityInfo value2 = roleQualityInfo.Value;
		SetSpriteByPath(value2.Image, GetSprite(1), setSize: false);
	}

	public void ShowLevelText()
	{
		UUIText text = GetText(2);
		((UUIItem)text).SetUIActive(true);
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(RoleId);
		if (roleInstanceById != null)
		{
			RoleLevelData levelData = roleInstanceById.GetLevelData();
			if (levelData != null)
			{
				int level = levelData.GetLevel();
				LguiUtil.Instance.SetLocalText(text, "LevelShow", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
			}
		}
	}

	public void ShowNameText()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(4);
		((UUIItem)text).SetUIActive(true);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			text.ShowTextNew(value.Name);
		}
	}

	public void InitAllItemState()
	{
		((UUIItem)GetText(2)).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		((UUIItem)GetText(4)).SetUIActive(false);
		((UUIItem)GetTexture(5)).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		((UUIItem)GetText(8)).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
	}

	private void OnClickItem()
	{
		OnClickCallback(RoleId, GirdIndex);
	}

	public void SetToggleState(EToggleState state)
	{
	}

	public void SetClickCallback(TPersonalRoleDisplayItemClickFunction clickFunction)
	{
		OnClickCallback = clickFunction;
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public int GetGirdIndex()
	{
		return GirdIndex;
	}

	public void SetUseState(bool isUsing)
	{
		GetItem(10).SetUIActive(isUsing);
	}

	public void SetSelectState(int curSelectRoleId, bool bFireEvent = false)
	{
	}
}
