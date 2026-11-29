using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IDeadEyeEffectConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IDeadEyeEffectConfig? FbInstance;

	protected IDeadEyeEffectConfig_SetValue? PocoInterface;

	public virtual string FilterEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FilterEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.FilterEffect;
		}
		set
		{
			GetOrCreatePoco().FilterEffect = value;
		}
	}

	public virtual string? TargetIdleMaterialDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetIdleMaterialDa;
			}
			return PocoInterface?.TargetIdleMaterialDa;
		}
		set
		{
			GetOrCreatePoco().TargetIdleMaterialDa = value;
		}
	}

	public virtual string? TargetLockedMaterialDa
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TargetLockedMaterialDa;
			}
			return PocoInterface?.TargetLockedMaterialDa;
		}
		set
		{
			GetOrCreatePoco().TargetLockedMaterialDa = value;
		}
	}

	private IDeadEyeEffectConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDeadEyeEffectConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDeadEyeEffectConfig_SetValue());
	}

	public static IDeadEyeEffectConfig Create(Aki.TDConfigMgr.Action.Fb.IDeadEyeEffectConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDeadEyeEffectConfig
		{
			FbInstance = instance
		};
	}

	public static IDeadEyeEffectConfig CreateFromSetValue(IDeadEyeEffectConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDeadEyeEffectConfig
		{
			PocoInterface = value
		};
	}

	public IDeadEyeEffectConfig_SetValue ToSetValue()
	{
		return new IDeadEyeEffectConfig_SetValue
		{
			FilterEffect = FilterEffect,
			TargetIdleMaterialDa = TargetIdleMaterialDa,
			TargetLockedMaterialDa = TargetLockedMaterialDa
		};
	}
}
