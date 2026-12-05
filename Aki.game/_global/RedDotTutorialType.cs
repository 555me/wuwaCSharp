using CSharpScript.Game.Common.Event;

public class RedDotTutorialType : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionTutorial;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<ETutorialType>(EEventName.RedDotNewTutorialType, OnRedDotNewTutorialType);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<ETutorialType>(EEventName.RedDotNewTutorialType, OnRedDotNewTutorialType);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return TutorialModel.Instance.RedDotCheckIsNewTutorialType((ETutorialType)uId);
	}

	private void OnRedDotNewTutorialType(ETutorialType tutorialType)
	{
		EventCheckWithUid((int)tutorialType);
	}
}
