using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleRoleSelectFetterItem : GridProxyAbstract<RoleBondInfo>
{
	public Action<RoleBondInfo>? OnToggleClick;

	private RoleBondInfo BondInfo;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleSelect)) };
	}

	public override void Refresh(RoleBondInfo bondInfo, bool isSelected, int gridIndex)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		int configId = bondInfo.ConfigId;
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(configId);
		BondInfo = bondInfo;
		int level = bondInfo.Level;
		Nullable bondLvConfigByLv = RogueBattleConfig.Instance.GetBondLvConfigByLv(level);
		if (rogueResBond.HasValue && bondLvConfigByLv.HasValue)
		{
			UUITexture texture = GetTexture(2);
			UUIText text = GetText(3);
			UUIText text2 = GetText(4);
			bool num = level == 0 && !isSelected;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(num, ref val);
			RogueResBond value = rogueResBond.Value;
			SetTextureShowUntilLoaded(value.Icon, texture);
			UUISprite? sprite = GetSprite(1);
			RogueResBondLv value2 = bondLvConfigByLv.Value;
			FColor color = FColor.FromHex(value2.LvColor);
			((UUIItem)sprite).SetColor(color);
			((UUIItem)sprite).SetUIActive(level > 0 && !isSelected);
			((UUIItem)text).SetColor(color);
			((UUIItem)text2).SetColor(color);
			LguiUtil.Instance.SetLocalTextNew(text, "RogueResSynergyLV", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
			LguiUtil instance = LguiUtil.Instance;
			value = rogueResBond.Value;
			instance.SetLocalTextNew(text2, value.Name);
		}
	}

	private void OnToggleSelect(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnToggleClick?.Invoke(BondInfo);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(1);
		UUITexture texture = GetTexture(2);
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(false, ref val);
		((UUIItem)sprite).SetUIActive(false);
		GetExtendToggle(0).SetToggleState((EToggleState)1, fireEvent, false, false);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		int level = BondInfo.Level;
		UUISprite? sprite = GetSprite(1);
		UUITexture texture = GetTexture(2);
		((UUIItem)sprite).SetUIActive(level > 0);
		bool flag = level == 0;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag, ref val);
		GetExtendToggle(0).SetToggleState((EToggleState)0, fireEvent, false, false);
	}

	public override object GetKey(RoleBondInfo data, int displayIndex)
	{
		return data.ConfigId;
	}
}
