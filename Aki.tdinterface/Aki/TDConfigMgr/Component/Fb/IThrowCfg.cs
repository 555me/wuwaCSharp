using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IThrowCfg
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IThrowCfg Instance;

	private Aki.TDConfigMgr.Component.IThrowMotion _MotionConfigCache;

	private bool _MotionConfigInited;

	public virtual Aki.TDConfigMgr.Component.IThrowMotion MotionConfig
	{
		get
		{
			if (_MotionConfigInited)
			{
				return _MotionConfigCache;
			}
			_MotionConfigInited = true;
			_MotionConfigCache = ComponentReadHelper.ReadIThrowCfg_MotionConfig(Instance);
			return _MotionConfigCache;
		}
	}

	public static IThrowCfg Create(Aki.UniverseEditor.Interface.Fbs.Component.IThrowCfg? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IThrowCfg
		{
			Instance = instance.Value
		};
	}
}
