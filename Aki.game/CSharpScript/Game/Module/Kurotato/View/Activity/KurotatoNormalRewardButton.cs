namespace CSharpScript.Game.Module.Kurotato.View.Activity;

public class KurotatoNormalRewardButton : KurotatoRewardButton
{
	public void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotKurotatoNormalRewardBtn, GetItem(2));
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotKurotatoNormalRewardBtn, GetItem(2));
	}
}
