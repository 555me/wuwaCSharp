using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerBossTipsView : UiViewBase
{
	private static class EChildType
	{
		public const int TxtTitle = 0;
	}

	public RoleTowerBossTipsView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		UiViewSequence?.AddSequenceFinishEvent("Start", (string _) =>
		{
			CloseMe();
		});
	}

	protected override void OnBeforeShow()
	{
		RefreshTips();
	}

	private void RefreshTips()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		object? openParam = OpenParam;
		object? obj = ((openParam is IRoleTowerStrongEnemyWarning) ? openParam : null);
		string text = ((obj != null) ? ((IRoleTowerStrongEnemyWarning)obj).TidMainText : null);
		if (!string.IsNullOrEmpty(text))
		{
			UUIText? text2 = GetText(0);
			if (text2 != null)
			{
				text2.ShowTextNew(text);
			}
			return;
		}
		Nullable branchCfg = RoleTowerModel.Instance.GetBranchCfg(RoleTowerModel.Instance.GetSelectBranchId());
		if (branchCfg.HasValue)
		{
			UUIText? text3 = GetText(0);
			if (text3 != null)
			{
				RoleTowerBranch value = branchCfg.Value;
				text3.ShowTextNew(value.BranchTitle);
			}
		}
	}
}
