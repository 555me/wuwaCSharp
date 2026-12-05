using CSharpScript.Game.Ui;

public interface ISpecialCustomLoadingTypeChecker
{
	bool CanHandle(int instanceId);

	EUiViewName? GetLoadingViewName(int instanceId);
}
