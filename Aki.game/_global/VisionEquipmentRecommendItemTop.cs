using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class VisionEquipmentRecommendItemTop : UiPanelBase
{
	private GenericLayout<FetterIconItem, IVisionNewRecommendFetterItemData>? Layout;

	public Action<EToggleState>? OnToggleClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUILayoutBase))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleClickCallback?.Invoke(state);
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, false, false, false);
		}
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<FetterIconItem, IVisionNewRecommendFetterItemData>(GetLayoutBase(1), InitElementItem);
	}

	private FetterIconItem InitElementItem()
	{
		return new FetterIconItem();
	}

	public void Refresh(List<IVisionNewRecommendFetterItemData> data)
	{
		Layout?.RefreshByData(data);
	}
}
