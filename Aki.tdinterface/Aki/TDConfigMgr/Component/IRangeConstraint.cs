using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IRangeConstraint
{
	protected Aki.TDConfigMgr.Component.Fb.IRangeConstraint? FbInstance;

	protected IRangeConstraint_SetValue? PocoInterface;

	public virtual ERangeConstraint Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERangeConstraint.SearchSpawnMonsterPoint;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRangeConstraint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRangeConstraint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRangeConstraint_SetValue());
	}

	public static IRangeConstraint Create(Aki.TDConfigMgr.Component.Fb.IRangeConstraint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRangeConstraint
		{
			FbInstance = instance
		};
	}

	public static IRangeConstraint CreateFromSetValue(IRangeConstraint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRangeConstraint
		{
			PocoInterface = value
		};
	}

	public IRangeConstraint_SetValue ToSetValue()
	{
		return new IRangeConstraint_SetValue
		{
			Type = Type
		};
	}
}
