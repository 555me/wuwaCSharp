using System;
using CSharpScript.Launcher.Ui;
using CSharpScript.Launcher.Ui.HotFix;
using UnrealEngine;

namespace CSharpScript.Game.Module.Launcher.Action;

public class SubPackageDownLoadMobileClearTitleItem : LaunchComponentsAction
{
	private class ESubPackageDownLoadMobileClearTitleItem
	{
		public const int Text = 0;

		public const int HelpBtn = 1;

		public const int SelectItem = 2;
	}

	public Action<int, UUIItem>? OnClickHelpBtnCallBack;

	private int TitleType;

	protected override void OnStart()
	{
		GetButton(1).OnClickCallBack.Bind((System.Action)OnClickHelpBtn);
		GetItem(2).SetUIActive(false);
	}

	public void RefreshItem(int type)
	{
		TitleType = type;
		HotFixManager.SetLocalText(GetText(0), "HotFixSubPackageClearTipsTitle_" + HotFixDownSubPackageDownLoadMobileClearPopViewDefine.ClearTypeToTipsNumber[TitleType]);
	}

	private void OnClickHelpBtn()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("SubPackageDownLoadMobileClearTitleItem HelpBtn", default(ReadOnlySpan<(string, object)>));
		if (OnClickHelpBtnCallBack != null)
		{
			OnClickHelpBtnCallBack(TitleType, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(1)).RootUIComp));
		}
	}

	public void SelectItem()
	{
		LauncherLog.Instance.Info("SubPackageDownLoadMobileClearTitleItem SelectItem", ("TitleType", (object)TitleType));
		GetItem(2).SetUIActive(true);
	}

	public void UnSelectItem()
	{
		LauncherLog.Instance.Info("SubPackageDownLoadMobileClearTitleItem UnSelectItem", ("TitleType", (object)TitleType));
		GetItem(2).SetUIActive(false);
	}

	public void ClickItemOnGamePad()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		LauncherLog.Instance.Info("SubPackageDownLoadMobileClearTitleItem HelpBtn ClickItemOnGamePad", default(ReadOnlySpan<(string, object)>));
		OnClickHelpBtnCallBack?.Invoke(TitleType, TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(1)).RootUIComp));
	}
}
