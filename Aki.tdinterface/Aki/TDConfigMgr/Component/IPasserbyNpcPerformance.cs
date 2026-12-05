using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcPerformance
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcPerformance? FbInstance;

	protected IPasserbyNpcPerformance_SetValue? PocoInterface;

	public virtual string? EffectGroupDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectGroupDa;
			}
			return PocoInterface?.EffectGroupDa;
		}
		set
		{
			GetOrCreatePoco().EffectGroupDa = value;
		}
	}

	private IPasserbyNpcPerformance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcPerformance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcPerformance_SetValue());
	}

	public static IPasserbyNpcPerformance Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcPerformance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcPerformance
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcPerformance CreateFromSetValue(IPasserbyNpcPerformance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcPerformance
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcPerformance_SetValue ToSetValue()
	{
		return new IPasserbyNpcPerformance_SetValue
		{
			EffectGroupDa = EffectGroupDa
		};
	}
}
