namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRequestSystemFunctionT
{
	public IBuyGoodsT SystemFunction { get; set; }

	public IRequestSystemFunctionT()
	{
		SystemFunction = null;
	}
}
