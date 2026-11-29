using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SystemModuleDataSyncComponent : IComponentBase
{
	private ISystemModuleDataSyncComponent Instance;

	private ISystemModuleDataSyncMotorRacing? _SystemModuleDataCache;

	private bool _SystemModuleDataInited;

	public override bool? Disabled
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Disabled;
		}
	}

	public override bool? EdIsLocked => null;

	public virtual ISystemModuleDataSyncMotorRacing SystemModuleData
	{
		get
		{
			if (_SystemModuleDataInited)
			{
				return _SystemModuleDataCache;
			}
			_SystemModuleDataInited = true;
			_SystemModuleDataCache = ISystemModuleDataSyncMotorRacing.Create(Instance.SystemModuleData);
			return _SystemModuleDataCache;
		}
	}

	public static SystemModuleDataSyncComponent Create(ISystemModuleDataSyncComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SystemModuleDataSyncComponent
		{
			Instance = instance.Value
		};
	}
}
