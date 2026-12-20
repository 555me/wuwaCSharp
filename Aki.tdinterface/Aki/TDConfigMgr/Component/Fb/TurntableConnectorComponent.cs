using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TurntableConnectorComponent : IComponentBase
{
	private ITurntableConnectorComponent Instance;

	private ICircuitConnect? _GameplayCache;

	private bool _GameplayInited;

	private ITurntableConnectorNormalDiskSockets? _DiskSocketsCache;

	private bool _DiskSocketsInited;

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

	public virtual ICircuitConnect Gameplay
	{
		get
		{
			if (_GameplayInited)
			{
				return _GameplayCache;
			}
			_GameplayInited = true;
			_GameplayCache = ICircuitConnect.Create(Instance.Gameplay);
			return _GameplayCache;
		}
	}

	public virtual ITurntableConnectorNormalDiskSockets DiskSockets
	{
		get
		{
			if (_DiskSocketsInited)
			{
				return _DiskSocketsCache;
			}
			_DiskSocketsInited = true;
			_DiskSocketsCache = ITurntableConnectorNormalDiskSockets.Create(Instance.DiskSockets);
			return _DiskSocketsCache;
		}
	}

	public static TurntableConnectorComponent Create(ITurntableConnectorComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TurntableConnectorComponent
		{
			Instance = instance.Value
		};
	}
}
