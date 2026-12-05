using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineNormalItem : UiPanelBase
{
	private Action<int>? ClickFunction;

	private QuestMultiLineBranchData? BranchData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClick)) };
	}

	public void RefreshItem(QuestMultiLineBranchData branchData)
	{
		if (branchData == null)
		{
			BranchData = null;
			GetItem(1).SetUIActive(false);
			SetUiActive(visibility: false);
		}
		else
		{
			SetUiActive(visibility: true);
			BranchData = branchData;
			SetTextureByPath(QuestMultiLineUtils.GetIconForGender(branchData.Icons), GetTexture(0));
			GetItem(1).SetUIActive(branchData.State == EBranchState.Finish);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), branchData.Name);
		}
	}

	public void SetClickFunction(Action<int> clickFunction)
	{
		ClickFunction = clickFunction;
	}

	public void ResetFinishIcon()
	{
		GetItem(1).SetUIActive(false);
	}

	private void OnClick()
	{
		QuestMultiLineBranchData? branchData = BranchData;
		if (branchData == null || branchData.State != EBranchState.Finish)
		{
			ClickFunction?.Invoke(BranchData.BranchId);
		}
	}
}
