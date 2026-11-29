using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace Aki.Game.Module.VehicleSystem.View.Item;

public class VehicleSwitchButtonItem(EFunctionType selectedFunctionType) : UiPanelBase
{
	private static class EComponents
	{
		public const int BtnVehicleChange2 = 0;

		public const int UiItem_Commonhongdian_Prefab3 = 1;
	}

	private UUIButtonComponent BtnVehicleChange2 => GetButton(0);

	private UUIItem UiItem_Commonhongdian_Prefab3 => GetItem(1);

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnVehicleChange2Click));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.VehicleSwitch, UiItem_Commonhongdian_Prefab3, null, (int)selectedFunctionType);
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUiAndDeleteData(ERedDotName.VehicleSwitch, UiItem_Commonhongdian_Prefab3, (int)selectedFunctionType);
	}

	private void OnBtnVehicleChange2Click()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (VehicleSystemModel.Instance.IsVehicleFunction((int)selectedFunctionType))
		{
			UniTaskExtensions.Forget<bool>(VehicleSystemController.Instance.OpenSwitchView(selectedFunctionType));
		}
	}
}
