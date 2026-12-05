namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IReignsSetUiEffectT
{
	public string Effect { get; set; }

	public bool IsVisible { get; set; }

	public IReignsSetUiEffectT()
	{
		Effect = null;
		IsVisible = false;
	}
}
