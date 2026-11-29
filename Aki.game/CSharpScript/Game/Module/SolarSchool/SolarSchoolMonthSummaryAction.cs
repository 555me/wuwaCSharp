using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMonthSummaryAction : SolarSchoolActionBase
{
	private bool ViewOpened;

	protected override void OnStart()
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolMonthSummaryView, new Action(OnViewClosed));
		ViewOpened = true;
		void OnViewClosed()
		{
			ViewOpened = false;
			MarkDone();
		}
	}

	protected override void OnDelete()
	{
		CloseOpenedView();
	}

	private void CloseOpenedView()
	{
		if (ViewOpened)
		{
			ViewOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolMonthSummaryView);
		}
	}
}
