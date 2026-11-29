namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorDrinkHandle : SpringManorGameHandleBase
{
	public override int GetCurrentProgress()
	{
		return SpringManorModel.Instance?.ActivityData.GetDrinksCurrentProgress() ?? 0;
	}

	public override int GetTotalProgress()
	{
		return SpringManorModel.Instance?.ActivityData.GetDrinksTotalProgress() ?? 0;
	}

	public override void EnterGame()
	{
		DrinksController.Instance.OpenMainView(EDrinksGameplayOpenWay.FromView);
	}

	public override ERedDotName? GetRedDotName()
	{
		return ERedDotName.DrinksUnlockLevel;
	}
}
