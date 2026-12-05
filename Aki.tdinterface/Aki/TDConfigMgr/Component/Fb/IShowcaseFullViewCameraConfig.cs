using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IShowcaseFullViewCameraConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IShowcaseFullViewCameraConfig Instance;

	private PosAndRot? _PosAndRotCache;

	private bool _PosAndRotInited;

	public virtual float Fov => Instance.Fov;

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

	public static IShowcaseFullViewCameraConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IShowcaseFullViewCameraConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IShowcaseFullViewCameraConfig
		{
			Instance = instance.Value
		};
	}
}
