using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISpecificScanEffect
{
	protected Aki.TDConfigMgr.Action.Fb.ISpecificScanEffect? FbInstance;

	protected ISpecificScanEffect_SetValue? PocoInterface;

	public virtual ESpecificScanType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return (ESpecificScanType)0;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISpecificScanEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISpecificScanEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISpecificScanEffect_SetValue());
	}

	public static ISpecificScanEffect Create(Aki.TDConfigMgr.Action.Fb.ISpecificScanEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISpecificScanEffect
		{
			FbInstance = instance
		};
	}

	public static ISpecificScanEffect CreateFromSetValue(ISpecificScanEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISpecificScanEffect
		{
			PocoInterface = value
		};
	}

	public ISpecificScanEffect_SetValue ToSetValue()
	{
		return new ISpecificScanEffect_SetValue
		{
			Type = Type
		};
	}
}
