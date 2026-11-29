using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPrizeDrawingTearCoverItemBase : UiPanelBase
{
	protected SolarSchoolPrizeDrawingTearItemBase? TearItem;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void AttachTearItemToContent(SolarSchoolPrizeDrawingTearItemBase tearItem)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		if (TearItem != null)
		{
			TearItem.Destroy();
		}
		TearItem = tearItem;
		((USceneComponent)tearItem.GetRootItem()).K2_AttachTo((USceneComponent)(object)GetItem(0), default(FName), (EAttachLocation)0, true);
	}

	public SolarSchoolPrizeDrawingTearItemBase? GetTearItem()
	{
		return TearItem;
	}
}
