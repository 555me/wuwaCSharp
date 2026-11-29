using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Ui;

public class RecallInstanceLoadingChecker : ISpecialCustomLoadingTypeChecker
{
	public bool CanHandle(int instanceId)
	{
		return RecallQuestModel.Instance.IsInRecallInstance();
	}

	public EUiViewName? GetLoadingViewName(int instanceId)
	{
		return EUiViewName.RecallLoadingView;
	}
}
