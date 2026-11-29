using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WeeklyRogueEnvironmentTips : UiViewBase
{
	private enum EComponent
	{
		TxtContent,
		BtnBack
	}

	public WeeklyRogueEnvironmentTips(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (1, new Action(OnBtnBack)) };
	}

	protected override void OnBeforeShow()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		RogueWeeklyCycle value = WeeklyRogueModel.Instance.ActivityData.GetCycleConfig().Value;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.BuffDesc, value.BuffDescParam());
	}

	private void OnBtnBack()
	{
		CloseMe();
	}
}
