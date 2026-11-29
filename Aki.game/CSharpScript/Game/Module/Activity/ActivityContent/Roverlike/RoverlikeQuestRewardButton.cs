using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeQuestRewardButton : RoverlikeRewardButton
{
	protected override void OnStart()
	{
		ClickCallback = () =>
		{
			UiManager.Instance.OpenView(EUiViewName.RoverlikeQuestRewardView);
		};
	}

	public void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotRoverlikeQuestRewardBtn, GetItem(2));
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotRoverlikeQuestRewardBtn, GetItem(2));
	}
}
