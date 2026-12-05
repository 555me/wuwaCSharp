namespace CSharpScript.Game.Module.UiNavigation;

public class FindNavigationResult
{
	public EFindNavigationResult Result;

	public TsUiNavigationBehaviorListener? Listener;

	public bool IsFindNavigation()
	{
		return Result == EFindNavigationResult.CanFocus;
	}

	public bool IsInLoopingProcess()
	{
		return Result == EFindNavigationResult.LoopOrLayoutAnimation;
	}

	public bool IsNotFindNavigation()
	{
		return Result == EFindNavigationResult.CantFocus;
	}

	public bool IsFinishFind()
	{
		if (Result != EFindNavigationResult.CanFocus)
		{
			return Result == EFindNavigationResult.CantFocus;
		}
		return true;
	}
}
