namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISystemFunctionT
{
	public ESystemFunction Type { get; set; }

	public ISystemFunctionT()
	{
		Type = ESystemFunction.BuyGoods;
	}
}
