using CSharpScript.Game.Ui;

public class ActivitySubViewTheme26 : ActivitySubViewSevenHills
{
	protected override void OnConfirmBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.Theme26MainView, ActivityData);
	}
}
