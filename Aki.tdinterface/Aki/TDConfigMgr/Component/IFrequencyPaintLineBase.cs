using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintLineBase
{
	protected Aki.TDConfigMgr.Component.Fb.IFrequencyPaintLineBase? FbInstance;

	protected IFrequencyPaintLineBase_SetValue? PocoInterface;

	public virtual EFrequencyPaintLineType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFrequencyPaintLineType.Straight;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFrequencyPaintLineBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFrequencyPaintLineBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFrequencyPaintLineBase_SetValue());
	}

	public static IFrequencyPaintLineBase Create(Aki.TDConfigMgr.Component.Fb.IFrequencyPaintLineBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFrequencyPaintLineBase
		{
			FbInstance = instance
		};
	}

	public static IFrequencyPaintLineBase CreateFromSetValue(IFrequencyPaintLineBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFrequencyPaintLineBase
		{
			PocoInterface = value
		};
	}

	public IFrequencyPaintLineBase_SetValue ToSetValue()
	{
		return new IFrequencyPaintLineBase_SetValue
		{
			Type = Type
		};
	}
}
