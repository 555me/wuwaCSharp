using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollComboCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollComboCameraConfig Instance;

	private PosAndRot? _PosAndRotCache;

	private bool _PosAndRotInited;

	public virtual int ComboId => Instance.ComboId;

	public virtual PosAndRot PosAndRot
	{
		get
		{
			if (_PosAndRotInited)
			{
				return _PosAndRotCache;
			}
			_PosAndRotInited = true;
			_PosAndRotCache = PosAndRot.Create(Instance.PosAndRot);
			return _PosAndRotCache;
		}
	}

	public static IDollComboCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollComboCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollComboCameraConfig
		{
			Instance = instance.Value
		};
	}
}
