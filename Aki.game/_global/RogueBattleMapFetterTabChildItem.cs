using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RogueBattleMapFetterTabChildItem : GridProxyAbstract<int>
{
	private int BondId;

	public Func<int, EToggleState, bool>? CanExecuteChangeFunction;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	public void SetSelected(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	private bool CanExecuteChange()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (CanExecuteChangeFunction != null)
		{
			return CanExecuteChangeFunction(BondId, GetExtendToggle(0).GetToggleState());
		}
		return true;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		BondId = data;
		SetSelected(BondId == RogueBattleModel.Instance.CurrentMapSummaryBond);
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(BondId);
		RoleBondInfo roleBondDataById = RogueBattleModel.Instance.GetRoleBondDataById(BondId);
		RogueResBondLv value = RogueBattleConfig.Instance.GetBondLvConfigByLv(roleBondDataById.Level).Value;
		FColor color = FColor.FromHex(value.LvColor);
		UUIText text = GetText(1);
		UUIText text2 = GetText(2);
		((UUIItem)text).SetColor(color);
		LguiUtil instance = LguiUtil.Instance;
		RogueResBond value2 = rogueResBond.Value;
		instance.SetLocalTextNew(text, value2.Name);
		if (roleBondDataById != null && roleBondDataById.Level > 0)
		{
			((UUIItem)text2).SetColor(color);
			LguiUtil.Instance.SetLocalTextNew(text2, "RogueResSynergyLV", new _003C_003Ez__ReadOnlySingleElementList<object>(roleBondDataById.Level));
			((UUIItem)GetText(2)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetText(2)).SetUIActive(false);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		RogueBattleModel.Instance.CurrentMapSummaryBond = BondId;
		EventSystem.Instance.Emit(EEventName.RogueResMapSummaryBondUpdate, BondId);
	}
}
