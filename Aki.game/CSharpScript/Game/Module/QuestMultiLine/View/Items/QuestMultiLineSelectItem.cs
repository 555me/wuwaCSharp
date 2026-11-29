using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineData;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.QuestMultiLine.View.Items;

public class QuestMultiLineSelectItem : UiPanelBase
{
	private Action<int>? ClickFunction;

	private QuestMultiLineBranchData? BranchData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnClickOk)) };
	}

	public void RefreshItem(QuestMultiLineBranchData branchData)
	{
		if (branchData == null)
		{
			BranchData = null;
			SetUiActive(visibility: false);
		}
		else
		{
			BranchData = branchData;
			SetTextureByPath(QuestMultiLineUtils.GetIconForGender(branchData.Icons), GetTexture(0));
			LguiUtil.Instance.SetLocalTextNew(GetText(2), branchData.Desc);
		}
	}

	public void SetClickFunction(Action<int> clickFunction)
	{
		ClickFunction = clickFunction;
	}

	private void OnClickOk()
	{
		ClickFunction?.Invoke(BranchData.BranchId);
	}
}
