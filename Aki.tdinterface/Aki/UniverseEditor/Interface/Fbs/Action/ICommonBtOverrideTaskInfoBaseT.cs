namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonBtOverrideTaskInfoBaseT
{
	public ECommonBtPlaceholderTargetType Type { get; set; }

	public ICommonBtOverrideTaskInfoBaseT()
	{
		Type = ECommonBtPlaceholderTargetType.Action;
	}
}
