using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueResTrialView : UiViewBase
{
	private int CurSeason;

	private GenericScrollViewNew<RogueResTrialTabItem, ERogueResTrialType>? ScrollView;

	private const int BTN_HELPID = 261;

	public RogueResTrialView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBtn)) };
	}

	protected override void OnStart()
	{
		CurSeason = (int)OpenParam;
		ScrollView = new GenericScrollViewNew<RogueResTrialTabItem, ERogueResTrialType>(GetScrollViewWithScrollbar(1), InitTab);
	}

	protected override void OnBeforeShow()
	{
		RefreshTab();
	}

	protected override void OnBeforeDestroy()
	{
		ScrollView = null;
	}

	private RogueResTrialTabItem InitTab()
	{
		return new RogueResTrialTabItem
		{
			SeasonId = CurSeason
		};
	}

	private void OnClickBtn()
	{
		HelpController.Instance.OpenHelpById(261);
	}

	public void RefreshTab()
	{
		List<ERogueResTrialType> data = new List<ERogueResTrialType>
		{
			ERogueResTrialType.Dynamic,
			ERogueResTrialType.Static
		};
		ScrollView?.RefreshByData(data);
	}
}
