using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventSystemFunction : LevelEventBase
{
	public LevelEventSystemFunction(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		IBuyGoods systemFunction = ((RequestSystemFunction)inParams).SystemFunction;
		if (systemFunction != null)
		{
			IBuyGoods val = systemFunction;
			PayShopController.Instance.SendRequestPayShopBuy(val.GoodsId);
		}
	}
}
