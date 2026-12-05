using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryItemTipsHotKey : UiPanelBase
{
	private enum EDefine
	{
		PnlKeyList,
		PnlLocalOffsetX
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public void SetAutoLocation(UUIItem gridItem)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		Vector adaptiveTipsPosition = LguiUtil.Instance.GetAdaptiveTipsPosition(gridItem, RootItem);
		float width = GetItem(1).Width;
		float num = ((gridItem.Height > gridItem.Width) ? ((0f - gridItem.Width) / 2f) : ((0f - gridItem.Height) / 2f));
		adaptiveTipsPosition.X += (double)width;
		adaptiveTipsPosition.Z += (double)num;
		FVector val = adaptiveTipsPosition.ToUeVectorOld();
		RootItem.SetUIWorldLocation(ref val);
	}
}
