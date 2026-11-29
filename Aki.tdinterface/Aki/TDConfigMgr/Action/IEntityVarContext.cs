using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityVarContext : IVarContext
{
	protected new Aki.TDConfigMgr.Action.Fb.IEntityVarContext? FbInstance;

	protected new IEntityVarContext_SetValue? PocoInterface;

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

	public virtual EEntityVarMatchType? MatchType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MatchType;
			}
			return PocoInterface?.MatchType;
		}
		set
		{
			GetOrCreatePoco().MatchType = value;
		}
	}

	private IEntityVarContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityVarContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityVarContext_SetValue());
	}

	public static IEntityVarContext Create(Aki.TDConfigMgr.Action.Fb.IEntityVarContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityVarContext
		{
			FbInstance = instance
		};
	}

	public static IEntityVarContext CreateFromSetValue(IEntityVarContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityVarContext
		{
			PocoInterface = value
		};
	}

	public new IEntityVarContext_SetValue ToSetValue()
	{
		return new IEntityVarContext_SetValue
		{
			Type = Type,
			Id = Id,
			MatchType = MatchType
		};
	}
}
