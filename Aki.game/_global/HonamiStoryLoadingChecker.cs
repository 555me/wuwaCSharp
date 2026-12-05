using CSharpScript.Game.Ui;

public class HonamiStoryLoadingChecker : ISpecialCustomLoadingTypeChecker
{
	public bool CanHandle(int instanceId)
	{
		return HonamiStoryUtil.CheckEnterOrExitHonamiStoryDungeon(instanceId);
	}

	public EUiViewName? GetLoadingViewName(int instanceId)
	{
		return HonamiStoryModel.Instance.GetCurLoadViewName();
	}
}
