using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleFilterDropDownItem : DropDownItemBase<RoleBondInfo>
{
	public RogueBattleFilterDropDownItem(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem))
		};
	}

	protected override UUIExtendToggle? GetDropDownToggle()
	{
		return GetExtendToggle(0);
	}

	protected override void OnShowDropDownItemBase(RoleBondInfo fetterInfo)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (fetterInfo.ConfigId == 0)
		{
			SetFetterAllSelect();
			return;
		}
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(fetterInfo.ConfigId);
		if (rogueResBond.HasValue)
		{
			bool uIActive = RogueBattleModel.Instance.IsBondLinkCanActivate(fetterInfo.ConfigId);
			UUITexture texture = GetTexture(2);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			value = rogueResBond.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "RogueResSynergyLV", new _003C_003Ez__ReadOnlySingleElementList<object>(fetterInfo.Level));
			((UUIItem)GetText(3)).SetUIActive(true);
			GetItem(4).SetUIActive(uIActive);
		}
	}

	private void SetFetterAllSelect()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_RogueSelectAll");
		SetTextureShowUntilLoaded(resourcePath, GetTexture(2));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), "RogueRes_BondSelect_Desc");
		((UUIItem)GetText(3)).SetUIActive(false);
		GetItem(4).SetUIActive(false);
	}
}
