using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICommonBtContext : IVarContext
{
	protected new Aki.TDConfigMgr.Action.Fb.ICommonBtContext? FbInstance;

	protected new ICommonBtContext_SetValue? PocoInterface;

	public override EVarContext Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (EVarContext)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private ICommonBtContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new ICommonBtContext_SetValue());
	}

	public static ICommonBtContext Create(Aki.TDConfigMgr.Action.Fb.ICommonBtContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICommonBtContext
		{
			FbInstance = instance
		};
	}

	public static ICommonBtContext CreateFromSetValue(ICommonBtContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICommonBtContext
		{
			PocoInterface = value
		};
	}

	public new ICommonBtContext_SetValue ToSetValue()
	{
		return new ICommonBtContext_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
