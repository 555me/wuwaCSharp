using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RogueBattleMapFetterTabItem : GridProxyAbstract<IRogueBattleMapFetterTabInfo>
{
	private IRogueBattleMapFetterTabInfo? BondData;

	private GenericLayout<RogueBattleMapFetterTabChildItem, int>? Layout;

	private int? CurrentSelected;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIVerticalLayout)),
			(4, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<RogueBattleMapFetterTabChildItem, int>((UUILayoutBase)(object)GetVerticalLayout(3), InitItem);
		EventSystem.Instance.Add(EEventName.RogueResMapSummaryBondUpdate, (Delegate)new Action<int>(OnClickSelected));
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.RogueResMapSummaryBondUpdate, (Delegate)new Action<int>(OnClickSelected));
	}

	public override void Refresh(IRogueBattleMapFetterTabInfo data, bool isSelected, int gridIndex)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		BondData = data;
		List<int> list = new List<int>();
		foreach (int item in data.Config)
		{
			list.Add(item);
		}
		Layout.RefreshByData(list, () =>
		{
			Layout.BindLateUpdate((float _) =>
			{
				EventSystem.Instance.Emit(EEventName.RogueResMapSummaryFettersSubTabUpdate);
				Layout.UnBindLateUpdate();
			});
		});
		Layout.SetActive(data.IsSelected);
		SelectedTab(data.IsSelected);
		int id = data.Config[0];
		Nullable rogueResBond = RogueBattleConfig.Instance.GetRogueResBond(id);
		RogueBattleConfig instance = RogueBattleConfig.Instance;
		RogueResBond value = rogueResBond.Value;
		Nullable rogueResBondTypeById = instance.GetRogueResBondTypeById(value.Rarity);
		LguiUtil instance2 = LguiUtil.Instance;
		UUIText? text = GetText(1);
		RogueResSynergyType value2 = rogueResBondTypeById.Value;
		instance2.SetLocalTextNew(text, value2.SynergyTypeName);
	}

	private void SelectedTab(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	private void OnClickToggle(EToggleState state)
	{
		BondData.IsSelected = !BondData.IsSelected;
		Layout?.SetActive(BondData.IsSelected);
	}

	private RogueBattleMapFetterTabChildItem InitItem()
	{
		return new RogueBattleMapFetterTabChildItem
		{
			CanExecuteChangeFunction = CanExecuteChangeFunction
		};
	}

	private void OnClickSelected(int bondId)
	{
		int? currentSelected = CurrentSelected;
		CurrentSelected = (BondData.Config.Contains(bondId) ? new int?(bondId) : ((int?)null));
		if (currentSelected.HasValue)
		{
			int index = BondData.Config.IndexOf(currentSelected.Value);
			Layout.GetLayoutItemByIndex(index)?.SetSelected(isSelected: false);
		}
		if (CurrentSelected.HasValue)
		{
			int gridIndex = BondData.Config.IndexOf(bondId);
			Layout.SelectGridProxy(gridIndex);
			Layout.GetSelectedProxy()?.SetSelected(isSelected: true);
		}
	}

	private bool CanExecuteChangeFunction(int bondId, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			return CurrentSelected != bondId;
		}
		return true;
	}
}
