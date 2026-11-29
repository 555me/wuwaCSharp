namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtDecoratorBaseT
{
	public ECommonBtDecoratorType Type { get; set; }

	public ICommonBtDecoratorBaseT()
	{
		Type = ECommonBtDecoratorType.Condition;
	}
}
