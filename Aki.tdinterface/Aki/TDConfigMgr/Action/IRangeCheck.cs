using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IRangeCheck
{
	protected Aki.TDConfigMgr.Action.Fb.IRangeCheck? FbInstance;

	protected IRangeCheck_SetValue? PocoInterface;

	public virtual ERangeCheckType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ERangeCheckType.Cone;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IRangeCheck_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IRangeCheck 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IRangeCheck_SetValue());
	}

	public static IRangeCheck Create(Aki.TDConfigMgr.Action.Fb.IRangeCheck? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IRangeCheck
		{
			FbInstance = instance
		};
	}

	public static IRangeCheck CreateFromSetValue(IRangeCheck_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IRangeCheck
		{
			PocoInterface = value
		};
	}

	public IRangeCheck_SetValue ToSetValue()
	{
		return new IRangeCheck_SetValue
		{
			Type = Type
		};
	}
}
