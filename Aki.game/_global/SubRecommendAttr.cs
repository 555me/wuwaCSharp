using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class SubRecommendAttr : UiPanelBase
{
	private GenericLayout<AttrContent, RecommendItemData>? Layout;

	public Action<EToggleState>? OnToggleAllCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIVerticalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIExtendToggle))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action<EToggleState>(OnClickToggleAll)) };
	}

	protected override void OnStart()
	{
		Layout = new GenericLayout<AttrContent, RecommendItemData>((UUILayoutBase)(object)GetVerticalLayout(0), InitItem);
	}

	private AttrContent InitItem()
	{
		return new AttrContent();
	}

	private void OnClickToggleAll(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleAllCallback?.Invoke(state);
	}

	public void SetToggleAllState(bool isAllSelected)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(2);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isAllSelected ? 1 : 0), false, false, false);
		}
	}

	public void Refresh(List<RecommendItemData> data)
	{
		Layout?.RefreshByData(data);
	}
}
