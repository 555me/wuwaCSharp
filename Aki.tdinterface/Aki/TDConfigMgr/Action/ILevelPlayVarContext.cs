using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILevelPlayVarContext : IVarContext
{
	protected new Aki.TDConfigMgr.Action.Fb.ILevelPlayVarContext? FbInstance;

	protected new ILevelPlayVarContext_SetValue? PocoInterface;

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

	private ILevelPlayVarContext_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILevelPlayVarContext 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILevelPlayVarContext_SetValue());
	}

	public static ILevelPlayVarContext Create(Aki.TDConfigMgr.Action.Fb.ILevelPlayVarContext? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILevelPlayVarContext
		{
			FbInstance = instance
		};
	}

	public static ILevelPlayVarContext CreateFromSetValue(ILevelPlayVarContext_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILevelPlayVarContext
		{
			PocoInterface = value
		};
	}

	public new ILevelPlayVarContext_SetValue ToSetValue()
	{
		return new ILevelPlayVarContext_SetValue
		{
			Type = Type,
			Id = Id
		};
	}
}
