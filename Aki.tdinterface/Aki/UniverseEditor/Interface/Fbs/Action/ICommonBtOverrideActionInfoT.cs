namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtOverrideActionInfoT
{
	public ECommonBtPlaceholderTargetType Type { get; set; }

	public IActionInfoT Action { get; set; }

	public ICommonBtOverrideActionInfoT()
	{
		Type = ECommonBtPlaceholderTargetType.Action;
		Action = null;
	}
}
