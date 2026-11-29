namespace CSharpScript.Game.Module.UiNavigation;

public abstract class FindActionBase
{
	protected object[] Params = new object[0];

	public TsUiNavigationPanelConfig? PanelConfig;

	public abstract void FindNavigation(FindNavigationResult result);

	public void AddParam(object[] param)
	{
		object[] array = new object[Params.Length + param.Length];
		Params.CopyTo(array, 0);
		param.CopyTo(array, Params.Length);
		Params = array;
	}
}
