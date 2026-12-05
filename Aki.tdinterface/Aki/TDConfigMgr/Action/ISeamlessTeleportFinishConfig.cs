using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISeamlessTeleportFinishConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISeamlessTeleportFinishConfig? FbInstance;

	protected ISeamlessTeleportFinishConfig_SetValue? PocoInterface;

	public virtual bool? IsNotStopScreenEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsNotStopScreenEffect;
			}
			return PocoInterface?.IsNotStopScreenEffect;
		}
		set
		{
			GetOrCreatePoco().IsNotStopScreenEffect = value;
		}
	}

	public virtual int? EffectExtraState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectExtraState;
			}
			return PocoInterface?.EffectExtraState;
		}
		set
		{
			GetOrCreatePoco().EffectExtraState = value;
		}
	}

	private ISeamlessTeleportFinishConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISeamlessTeleportFinishConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISeamlessTeleportFinishConfig_SetValue());
	}

	public static ISeamlessTeleportFinishConfig Create(Aki.TDConfigMgr.Action.Fb.ISeamlessTeleportFinishConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISeamlessTeleportFinishConfig
		{
			FbInstance = instance
		};
	}

	public static ISeamlessTeleportFinishConfig CreateFromSetValue(ISeamlessTeleportFinishConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISeamlessTeleportFinishConfig
		{
			PocoInterface = value
		};
	}

	public ISeamlessTeleportFinishConfig_SetValue ToSetValue()
	{
		return new ISeamlessTeleportFinishConfig_SetValue
		{
			IsNotStopScreenEffect = IsNotStopScreenEffect,
			EffectExtraState = EffectExtraState
		};
	}
}
