using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class SubPackageDownLoadTitleItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	public void RefreshItem(ESubPackageDownLoadVersionType type)
	{
		if (type == ESubPackageDownLoadVersionType.Key)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageDownLoadTitle_Must");
		}
		if (type == ESubPackageDownLoadVersionType.Optional)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageDownLoadTitle_Optional");
		}
		if (type == ESubPackageDownLoadVersionType.Expand)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "SubPackageDownLoadTitle_Expand");
		}
	}
}
