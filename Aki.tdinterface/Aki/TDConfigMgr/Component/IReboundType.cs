using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IReboundType
{
	protected Aki.TDConfigMgr.Component.Fb.IReboundType? FbInstance;

	protected IReboundType_SetValue? PocoInterface;

	public virtual EReboundOptionType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EReboundOptionType.ForwardFront;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IReboundType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IReboundType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IReboundType_SetValue());
	}

	public static IReboundType Create(Aki.TDConfigMgr.Component.Fb.IReboundType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IReboundType
		{
			FbInstance = instance
		};
	}

	public static IReboundType CreateFromSetValue(IReboundType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IReboundType
		{
			PocoInterface = value
		};
	}

	public IReboundType_SetValue ToSetValue()
	{
		return new IReboundType_SetValue
		{
			Type = Type
		};
	}
}
