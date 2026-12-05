using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBuyGoods : ISystemFunction
{
	protected new Aki.TDConfigMgr.Action.Fb.IBuyGoods? FbInstance;

	protected new IBuyGoods_SetValue? PocoInterface;

	public override ESystemFunction Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESystemFunction.BuyGoods;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int GoodsId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GoodsId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.GoodsId;
		}
		set
		{
			GetOrCreatePoco().GoodsId = value;
		}
	}

	private IBuyGoods_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBuyGoods 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBuyGoods_SetValue());
	}

	public static IBuyGoods Create(Aki.TDConfigMgr.Action.Fb.IBuyGoods? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBuyGoods
		{
			FbInstance = instance
		};
	}

	public static IBuyGoods CreateFromSetValue(IBuyGoods_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBuyGoods
		{
			PocoInterface = value
		};
	}

	public new IBuyGoods_SetValue ToSetValue()
	{
		return new IBuyGoods_SetValue
		{
			Type = Type,
			GoodsId = GoodsId
		};
	}
}
