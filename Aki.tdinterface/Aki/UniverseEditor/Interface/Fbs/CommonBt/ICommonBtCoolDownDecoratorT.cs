namespace Aki.UniverseEditor.Interface.Fbs.CommonBt;

public class ICommonBtCoolDownDecoratorT
{
	public ECommonBtDecoratorType Type { get; set; }

	public int CoolDown { get; set; }

	public ICommonBtCoolDownDecoratorT()
	{
		Type = ECommonBtDecoratorType.Condition;
		CoolDown = 0;
	}
}
