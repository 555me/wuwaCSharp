using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roulette.View;

public class RouletteAssemblyTipsVehicleSelectPanel : UiPanelBase
{
	protected GenericScrollViewNew<RouletteAssemblyTipsVehicleSelectItem, ISelectedData>? ScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		ScrollView = new GenericScrollViewNew<RouletteAssemblyTipsVehicleSelectItem, ISelectedData>(scrollViewWithScrollbar, InitItem);
	}

	private RouletteAssemblyTipsVehicleSelectItem InitItem()
	{
		RouletteAssemblyTipsVehicleSelectItem rouletteAssemblyTipsVehicleSelectItem = new RouletteAssemblyTipsVehicleSelectItem();
		rouletteAssemblyTipsVehicleSelectItem.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		rouletteAssemblyTipsVehicleSelectItem.BindOnExtendToggleClicked(OnClick);
		return rouletteAssemblyTipsVehicleSelectItem;
	}

	private void OnClick(MediumItemGridExtendCallback callback)
	{
		UiManager.Instance.OpenView(EUiViewName.RouletteAssemblyTipsVehicleSelectInfoView, callback.MediumItemGrid);
	}

	public void Refresh()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		List<ISelectedData> list = new List<ISelectedData>();
		foreach (VehicleIntegration ownedVehicleIntegration in RouletteModel.Instance.OwnedVehicleIntegrations)
		{
			VehicleIntegration current = ownedVehicleIntegration;
			SelectedData item = new SelectedData
			{
				ItemId = current.Id
			};
			list.Add(item);
		}
		ScrollView.RefreshByData(list);
	}
}
