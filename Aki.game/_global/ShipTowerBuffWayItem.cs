using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ShipTowerBuffWayItem : GridProxyAbstract<IGetWayItemData>
{
	private static class EChildType
	{
		public const int BtnWay = 0;

		public const int TxtWay = 1;
	}

	private IGetWayItemData? ItemData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnBtnWayClick)) };
	}

	public override void Refresh(IGetWayItemData data, bool isSelected, int gridIndex)
	{
		ItemData = data;
		GetText(1).SetText(ItemData.Text, true);
	}

	private void OnBtnWayClick()
	{
		ItemData?.Function?.Invoke();
	}
}
