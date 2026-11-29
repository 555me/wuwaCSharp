using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class StopUiScreenEffect : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.StopUiScreenEffect? FbInstance;

	protected StopUiScreenEffect_SetValue? PocoInterface;

	public virtual string EffectDaPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectDaPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectDaPath;
		}
		set
		{
			GetOrCreatePoco().EffectDaPath = value;
		}
	}

	private StopUiScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("StopUiScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new StopUiScreenEffect_SetValue());
	}

	public static StopUiScreenEffect Create(Aki.TDConfigMgr.Action.Fb.StopUiScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new StopUiScreenEffect
		{
			FbInstance = instance
		};
	}

	public static StopUiScreenEffect CreateFromSetValue(StopUiScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new StopUiScreenEffect
		{
			PocoInterface = value
		};
	}

	public StopUiScreenEffect_SetValue ToSetValue()
	{
		return new StopUiScreenEffect_SetValue
		{
			EffectDaPath = EffectDaPath
		};
	}
}
