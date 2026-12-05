namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoLimitTimeRewardButton : KurotatoRewardButton
{
	public void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotKurotatoLimitRewardBtn, GetItem(2));
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotKurotatoLimitRewardBtn, GetItem(2));
	}
}
