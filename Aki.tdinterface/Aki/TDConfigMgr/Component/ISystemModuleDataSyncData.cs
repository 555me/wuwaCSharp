using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISystemModuleDataSyncData
{
	protected Aki.TDConfigMgr.Component.Fb.ISystemModuleDataSyncData? FbInstance;

	protected ISystemModuleDataSyncData_SetValue? PocoInterface;

	public virtual ESyncDataSystemType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESyncDataSystemType.MotorRacing;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISystemModuleDataSyncData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISystemModuleDataSyncData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISystemModuleDataSyncData_SetValue());
	}

	public static ISystemModuleDataSyncData Create(Aki.TDConfigMgr.Component.Fb.ISystemModuleDataSyncData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISystemModuleDataSyncData
		{
			FbInstance = instance
		};
	}

	public static ISystemModuleDataSyncData CreateFromSetValue(ISystemModuleDataSyncData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISystemModuleDataSyncData
		{
			PocoInterface = value
		};
	}

	public ISystemModuleDataSyncData_SetValue ToSetValue()
	{
		return new ISystemModuleDataSyncData_SetValue
		{
			Type = Type
		};
	}
}
