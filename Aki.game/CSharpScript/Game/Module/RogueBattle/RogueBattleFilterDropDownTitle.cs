using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleFilterDropDownTitle : TitleItemBase<RoleBondInfo>
{
	public RogueBattleFilterDropDownTitle(UUIItem uiItem)
		: base(uiItem)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIItem))
		};
	}

	public override void ShowTemp(RoleBondInfo fetterInfo, DropDownItemBase<RoleBondInfo> selectedItemObj)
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
			UUITexture texture = GetTexture(1);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(0);
			value = rogueResBond.Value;
			instance.SetLocalTextNew(text, value.Name);
			GetItem(2).SetUIActive(uIActive);
		}
	}

	private void SetFetterAllSelect()
	{
		string resourcePath = UiResourceConfig.Instance.GetResourcePath("T_RogueSelectAll");
		SetTextureShowUntilLoaded(resourcePath, GetTexture(1));
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "RogueRes_BondSelect_Desc");
		GetItem(2).SetUIActive(false);
	}
}
