namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtAlwaysTrueDecoratorT
{
	public ECommonBtDecoratorType Type { get; set; }

	public ICommonBtAlwaysTrueDecoratorT()
	{
		Type = ECommonBtDecoratorType.Condition;
	}
}
