using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEntityTemplateContext : IVarContext
{
	protected new Aki.TDConfigMgr.Action.Fb.IEntityTemplateContext? FbInstance;

	protected new IEntityTemplateContext_SetValue? PocoInterface;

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

	public virtual string Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private IEntityTemplateContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityTemplateContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityTemplateContext_SetValue());
	}

	public static IEntityTemplateContext Create(Aki.TDConfigMgr.Action.Fb.IEntityTemplateContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityTemplateContext
		{
			FbInstance = instance
		};
	}

	public static IEntityTemplateContext CreateFromSetValue(IEntityTemplateContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityTemplateContext
		{
			PocoInterface = value
		};
	}

	public new IEntityTemplateContext_SetValue ToSetValue()
	{
		return new IEntityTemplateContext_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
