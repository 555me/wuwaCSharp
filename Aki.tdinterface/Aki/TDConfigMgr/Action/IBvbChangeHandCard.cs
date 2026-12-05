using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IBvbChangeHandCard : IBvbPlayerOperationType
{
	protected new Aki.TDConfigMgr.Action.Fb.IBvbChangeHandCard? FbInstance;

	protected new IBvbChangeHandCard_SetValue? PocoInterface;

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

	private IBvbChangeHandCard_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBvbChangeHandCard 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBvbChangeHandCard_SetValue());
	}

	public static IBvbChangeHandCard Create(Aki.TDConfigMgr.Action.Fb.IBvbChangeHandCard? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBvbChangeHandCard
		{
			FbInstance = instance
		};
	}

	public static IBvbChangeHandCard CreateFromSetValue(IBvbChangeHandCard_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBvbChangeHandCard
		{
			PocoInterface = value
		};
	}

	public new IBvbChangeHandCard_SetValue ToSetValue()
	{
		return new IBvbChangeHandCard_SetValue
		{
			Type = Type,
			HandCardIndex = HandCardIndex
		};
	}
}
