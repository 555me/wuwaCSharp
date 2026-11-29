namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtAlwaysFalseDecoratorT
{
	public ECommonBtDecoratorType Type { get; set; }

	public ICommonBtAlwaysFalseDecoratorT()
	{
		Type = ECommonBtDecoratorType.Condition;
	}
}
