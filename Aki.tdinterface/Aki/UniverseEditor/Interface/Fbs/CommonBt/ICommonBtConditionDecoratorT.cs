namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtConditionDecoratorT
{
	public ECommonBtDecoratorType Type { get; set; }

	public ICommonBtConditionGroupT Condition { get; set; }

	public bool Reverse { get; set; }

	public ECommonBtAbortType AbortType { get; set; }

	public byte NullMask { get; set; }

	public ICommonBtConditionDecoratorT()
	{
		Type = ECommonBtDecoratorType.Condition;
		Condition = null;
		Reverse = false;
		AbortType = ECommonBtAbortType.None;
		NullMask = 0;
	}
}
