using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Dango.DangoAbyssGetDangoView;

internal class DangoGetDetailPanel : UiPanelBase
{
	public Action? OnClickCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtnConfirm)) };
	}

	public void OnClickBtnConfirm()
	{
		OnClickCallback?.Invoke();
	}

	public void RefreshView(DangoAbyssDefine.IDangoUnlockData data)
	{
		GetText(1).SetText(data.DetailName, true);
		bool flag = data.DetailDialog != "";
		((UUIItem)GetText(3)).SetUIActive(flag);
		if (flag)
		{
			GetText(3).SetText(data.DetailDialog, true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(6), "AbyssDangoLV", new _003C_003Ez__ReadOnlySingleElementList<object>(data.DangoLevel));
	}
}
