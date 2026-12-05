using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ItemFoundationMatch : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ItemFoundationMatch? FbInstance;

	protected ItemFoundationMatch_SetValue? PocoInterface;

	public virtual int MatchEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MatchEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MatchEntityId;
		}
		set
		{
			GetOrCreatePoco().MatchEntityId = value;
		}
	}

	private ItemFoundationMatch_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ItemFoundationMatch 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ItemFoundationMatch_SetValue());
	}

	public static ItemFoundationMatch Create(Aki.TDConfigMgr.Action.Fb.ItemFoundationMatch? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ItemFoundationMatch
		{
			FbInstance = instance
		};
	}

	public static ItemFoundationMatch CreateFromSetValue(ItemFoundationMatch_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ItemFoundationMatch
		{
			PocoInterface = value
		};
	}

	public ItemFoundationMatch_SetValue ToSetValue()
	{
		return new ItemFoundationMatch_SetValue
		{
			MatchEntityId = MatchEntityId
		};
	}
}
