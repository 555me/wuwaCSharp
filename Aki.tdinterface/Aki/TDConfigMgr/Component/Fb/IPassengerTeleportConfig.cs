using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IPassengerTeleportConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IPassengerTeleportConfig Instance;

	private PosA? _PosACache;

	private bool _PosAInited;

	public virtual PosA? PosA
	{
		get
		{
			if (_PosAInited)
			{
				return _PosACache;
			}
			_PosAInited = true;
			_PosACache = Aki.TDConfigMgr.Action.Fb.PosA.Create(Instance.PosA);
			return _PosACache;
		}
	}

	public static IPassengerTeleportConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IPassengerTeleportConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPassengerTeleportConfig
		{
			Instance = instance.Value
		};
	}
}
