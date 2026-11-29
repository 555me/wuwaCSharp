using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbSelectCard : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbSelectCard? FbInstance;

	protected new IBvbSelectCard_SetValue? PocoInterface;

	public override EBvbPlayerOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBvbPlayerOperationType.BvbDeploy;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int>? CardIdList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CardIdList;
			}
			return PocoInterface?.CardIdList;
		}
		set
		{
			GetOrCreatePoco().CardIdList = value;
		}
	}

	private IBvbSelectCard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbSelectCard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbSelectCard_SetValue());
	}

	public static IBvbSelectCard Create(Aki.TDConfigMgr.Action.Fb.IBvbSelectCard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbSelectCard
		{
			FbInstance = instance
		};
	}

	public static IBvbSelectCard CreateFromSetValue(IBvbSelectCard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbSelectCard
		{
			PocoInterface = value
		};
	}

	public new IBvbSelectCard_SetValue ToSetValue()
	{
		return new IBvbSelectCard_SetValue
		{
			Type = Type,
			CardIdList = CardIdList
		};
	}
}
