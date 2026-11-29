using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SubPackageDownLoadMobileClearTitleItem : UiPanelBase
{
	private class ESubPackageDownLoadMobileClearTitleItem
	{
		public const int Text = 0;

		public const int HelpBtn = 1;
	}

	public Action<int, UUIItem>? OnClickHelpBtnCallBack;

	private int TitleType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickHelpBtn)) };
	}

	public void RefreshItem(int type)
	{
		TitleType = type;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "SubPackageClearTipsTitle_" + SubPackageDefineClearTypeToTipsNumber.clearTypeToTipsNumber[(ESubPackageDownLoadPackageType)TitleType]);
	}

	private void OnClickHelpBtn()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (OnClickHelpBtnCallBack != null)
		{
			OnClickHelpBtnCallBack(TitleType, ((ULGUIBehaviour)GetButton(1)).RootUIComp.Get());
		}
	}
}
