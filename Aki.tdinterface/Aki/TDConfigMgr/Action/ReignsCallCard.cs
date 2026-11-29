using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsCallCard : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsCallCard? FbInstance;

	protected ReignsCallCard_SetValue? PocoInterface;

	public virtual int CardId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CardId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.CardId;
		}
		set
		{
			GetOrCreatePoco().CardId = value;
		}
	}

	private ReignsCallCard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ReignsCallCard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ReignsCallCard_SetValue());
	}

	public static ReignsCallCard Create(Aki.TDConfigMgr.Action.Fb.ReignsCallCard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsCallCard
		{
			FbInstance = instance
		};
	}

	public static ReignsCallCard CreateFromSetValue(ReignsCallCard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ReignsCallCard
		{
			PocoInterface = value
		};
	}

	public ReignsCallCard_SetValue ToSetValue()
	{
		return new ReignsCallCard_SetValue
		{
			CardId = CardId
		};
	}
}
