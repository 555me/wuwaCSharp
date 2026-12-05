using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BusinessSkipItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int Tips = 0;

		public const int RoleIcon = 1;

		public const int Button = 2;
	}

	private BusinessViewController? Vc;

	private (EMoonChasingUnlockType, int) UnlockData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (2, new Action(OnSkipToOther)) };
	}

	private void OnSkipToOther()
	{
		if (UnlockData.Item1 == EMoonChasingUnlockType.Building)
		{
			Vc?.SkipToBuild();
		}
		else if (UnlockData.Item1 == EMoonChasingUnlockType.BranchTask)
		{
			MoonChasingController.Instance.OpenTaskView(EMoonChasingTaskType.BranchLine, UnlockData.Item2);
		}
	}

	public void RegisterViewController(BusinessViewController vc)
	{
		Vc = vc;
	}

	public void Refresh()
	{
		(EMoonChasingUnlockType, int)? firstUnlockData = MoonChasingModel.Instance.GetFirstUnlockData();
		if (firstUnlockData.HasValue)
		{
			string textStringId = "";
			UnlockData = firstUnlockData.Value;
			if (UnlockData.Item1 == EMoonChasingUnlockType.Building)
			{
				textStringId = "Moonfiesta_PartnerTip2";
			}
			else if (UnlockData.Item1 == EMoonChasingUnlockType.BranchTask)
			{
				textStringId = "Moonfiesta_PartnerTip1";
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId);
		}
	}
}
