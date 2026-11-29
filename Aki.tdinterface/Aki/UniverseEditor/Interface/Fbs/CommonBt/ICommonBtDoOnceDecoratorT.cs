namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtDoOnceDecoratorT
{
	public ECommonBtDecoratorType Type { get; set; }

	public ICommonBtDoOnceDecoratorT()
	{
		Type = ECommonBtDecoratorType.Condition;
	}
}
