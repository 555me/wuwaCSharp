using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class SubPackageTab : GridProxyAbstract<int>
{
	private int CurrentType;

	public Action<UUIExtendToggle, int>? OnClickCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnToggleClick)) };
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		if (data == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageDownLoad_Key_Tab");
		}
		if (data == 1)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageDownLoad_Expend_Tab");
		}
		CurrentType = data;
	}

	private void OnToggleClick(EToggleState state)
	{
		OnClickCallBack?.Invoke(GetExtendToggle(0), CurrentType);
	}

	public void SelectToggle()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)1, true, false, false);
	}
}
