using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageTitlePanel : UiPanelBase
{
	private class ENode
	{
		public const int TextTitle = 0;

		public const int TextTime = 1;

		public const int TextDescription = 2;

		public const int BtnHelp = 3;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickHelp)) };
	}

	public void RefreshTime(long time)
	{
		ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(time);
		UUIText text = GetText(1);
		LguiUtil.Instance.SetLocalTextNew(text, "TotalTopUp_1001", new _003C_003Ez__ReadOnlySingleElementList<object>(remainTimeDataFormat.CountDownText ?? string.Empty));
	}

	private void OnClickHelp()
	{
		HelpController.Instance.OpenHelpById(516);
	}
}
