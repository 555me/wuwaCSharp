using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IBuyGoods : ISystemFunction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IBuyGoods Instance;

	public override ESystemFunction Type => (ESystemFunction)Instance.Type;

	public virtual int GoodsId => Instance.GoodsId;

	public static IBuyGoods Create(Aki.UniverseEditor.Interface.Fbs.Action.IBuyGoods? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBuyGoods
		{
			Instance = instance.Value
		};
	}
}
