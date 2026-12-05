using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcDeviceGradeConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IPasserbyNpcDeviceGradeConfig? FbInstance;

	protected IPasserbyNpcDeviceGradeConfig_SetValue? PocoInterface;

	private IPasserbyNpcSpawnCountOverride _SpawnCountOverrideCache;

	private bool _SpawnCountOverrideInited;

	public virtual IPasserbyNpcSpawnCountOverride? SpawnCountOverride
	{
		get
		{
			if (_SpawnCountOverrideInited)
			{
				return _SpawnCountOverrideCache;
			}
			_SpawnCountOverrideInited = true;
			if (FbInstance != null)
			{
				_SpawnCountOverrideCache = IPasserbyNpcSpawnCountOverride.Create(FbInstance.SpawnCountOverride);
			}
			else
			{
				_SpawnCountOverrideCache = PocoInterface?.SpawnCountOverride;
			}
			return _SpawnCountOverrideCache;
		}
		set
		{
			GetOrCreatePoco().SpawnCountOverride = value;
			_SpawnCountOverrideInited = false;
		}
	}

	private IPasserbyNpcDeviceGradeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcDeviceGradeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcDeviceGradeConfig_SetValue());
	}

	public static IPasserbyNpcDeviceGradeConfig Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcDeviceGradeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcDeviceGradeConfig
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcDeviceGradeConfig CreateFromSetValue(IPasserbyNpcDeviceGradeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcDeviceGradeConfig
		{
			PocoInterface = value
		};
	}

	public IPasserbyNpcDeviceGradeConfig_SetValue ToSetValue()
	{
		return new IPasserbyNpcDeviceGradeConfig_SetValue
		{
			SpawnCountOverride = SpawnCountOverride
		};
	}
}
