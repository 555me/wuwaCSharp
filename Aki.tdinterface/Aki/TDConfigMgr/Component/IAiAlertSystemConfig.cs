using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAiAlertSystemConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAiAlertSystemConfig? FbInstance;

	protected IAiAlertSystemConfig_SetValue? PocoInterface;

	public virtual int AreaId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AreaId;
		}
		set
		{
			GetOrCreatePoco().AreaId = value;
		}
	}

	public virtual float? PlayerHatredDeltaValue
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayerHatredDeltaValue;
			}
			return PocoInterface?.PlayerHatredDeltaValue;
		}
		set
		{
			GetOrCreatePoco().PlayerHatredDeltaValue = value;
		}
	}

	private IAiAlertSystemConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAiAlertSystemConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAiAlertSystemConfig_SetValue());
	}

	public static IAiAlertSystemConfig Create(Aki.TDConfigMgr.Component.Fb.IAiAlertSystemConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAiAlertSystemConfig
		{
			FbInstance = instance
		};
	}

	public static IAiAlertSystemConfig CreateFromSetValue(IAiAlertSystemConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAiAlertSystemConfig
		{
			PocoInterface = value
		};
	}

	public IAiAlertSystemConfig_SetValue ToSetValue()
	{
		return new IAiAlertSystemConfig_SetValue
		{
			AreaId = AreaId,
			PlayerHatredDeltaValue = PlayerHatredDeltaValue
		};
	}
}
