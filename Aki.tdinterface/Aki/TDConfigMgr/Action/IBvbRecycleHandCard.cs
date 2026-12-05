using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbRecycleHandCard : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbRecycleHandCard? FbInstance;

	protected new IBvbRecycleHandCard_SetValue? PocoInterface;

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

	public virtual int? HandCardIndex
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HandCardIndex;
			}
			return PocoInterface?.HandCardIndex;
		}
		set
		{
			GetOrCreatePoco().HandCardIndex = value;
		}
	}

	private IBvbRecycleHandCard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbRecycleHandCard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbRecycleHandCard_SetValue());
	}

	public static IBvbRecycleHandCard Create(Aki.TDConfigMgr.Action.Fb.IBvbRecycleHandCard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbRecycleHandCard
		{
			FbInstance = instance
		};
	}

	public static IBvbRecycleHandCard CreateFromSetValue(IBvbRecycleHandCard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbRecycleHandCard
		{
			PocoInterface = value
		};
	}

	public new IBvbRecycleHandCard_SetValue ToSetValue()
	{
		return new IBvbRecycleHandCard_SetValue
		{
			Type = Type,
			HandCardIndex = HandCardIndex
		};
	}
}
