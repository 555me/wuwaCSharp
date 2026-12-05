using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SystemModuleDataSyncComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SystemModuleDataSyncComponent? FbInstance;

	protected new SystemModuleDataSyncComponent_SetValue? PocoInterface;

	private ISystemModuleDataSyncMotorRacing _SystemModuleDataCache;

	private bool _SystemModuleDataInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual ISystemModuleDataSyncMotorRacing SystemModuleData
	{
		get
		{
			if (_SystemModuleDataInited)
			{
				return _SystemModuleDataCache;
			}
			_SystemModuleDataInited = true;
			if (FbInstance != null)
			{
				_SystemModuleDataCache = ISystemModuleDataSyncMotorRacing.Create(FbInstance.SystemModuleData);
			}
			else
			{
				_SystemModuleDataCache = PocoInterface?.SystemModuleData;
			}
			return _SystemModuleDataCache;
		}
		set
		{
			GetOrCreatePoco().SystemModuleData = value;
			_SystemModuleDataInited = false;
		}
	}

	private SystemModuleDataSyncComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SystemModuleDataSyncComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SystemModuleDataSyncComponent_SetValue());
	}

	public static SystemModuleDataSyncComponent Create(Aki.TDConfigMgr.Component.Fb.SystemModuleDataSyncComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SystemModuleDataSyncComponent
		{
			FbInstance = instance
		};
	}

	public static SystemModuleDataSyncComponent CreateFromSetValue(SystemModuleDataSyncComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SystemModuleDataSyncComponent
		{
			PocoInterface = value
		};
	}

	public new SystemModuleDataSyncComponent_SetValue ToSetValue()
	{
		return new SystemModuleDataSyncComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			SystemModuleData = SystemModuleData
		};
	}
}
