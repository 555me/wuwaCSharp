using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolEndingSummaryAction : SolarSchoolActionBase
{
	private bool ViewOpened;

	protected override void OnStart()
	{
		SolarSchoolModel.Instance.BeginDayChangeLoading();
		SolarSchoolEndingSummaryViewParam param = new SolarSchoolEndingSummaryViewParam(SolarSchoolGamePlayModel.Instance.ActivityId, MarkDone);
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolEndingSummaryView, param);
		ViewOpened = true;
	}

	protected override void OnDelete()
	{
		if (ViewOpened)
		{
			ViewOpened = false;
			UiManager.Instance.CloseView(EUiViewName.SolarSchoolEndingSummaryView);
		}
	}
}
