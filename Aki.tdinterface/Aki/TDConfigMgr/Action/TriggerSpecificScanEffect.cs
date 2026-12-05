using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TriggerSpecificScanEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TriggerSpecificScanEffect? FbInstance;

	protected TriggerSpecificScanEffect_SetValue? PocoInterface;

	public virtual ISpecificScanEffect ScanEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScanEffect;
			}
			return PocoInterface?.ScanEffect;
		}
		set
		{
			GetOrCreatePoco().ScanEffect = value;
		}
	}

	private TriggerSpecificScanEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TriggerSpecificScanEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TriggerSpecificScanEffect_SetValue());
	}

	public static TriggerSpecificScanEffect Create(Aki.TDConfigMgr.Action.Fb.TriggerSpecificScanEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TriggerSpecificScanEffect
		{
			FbInstance = instance
		};
	}

	public static TriggerSpecificScanEffect CreateFromSetValue(TriggerSpecificScanEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TriggerSpecificScanEffect
		{
			PocoInterface = value
		};
	}

	public TriggerSpecificScanEffect_SetValue ToSetValue()
	{
		return new TriggerSpecificScanEffect_SetValue
		{
			ScanEffect = ScanEffect
		};
	}
}
