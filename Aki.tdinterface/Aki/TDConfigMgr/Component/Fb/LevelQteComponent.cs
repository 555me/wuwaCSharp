using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class LevelQteComponent : IComponentBase
{
	private ILevelQteComponent Instance;

	private ISingleBtnQte? _QteConfigCache;

	private bool _QteConfigInited;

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

	public virtual ISingleBtnQte QteConfig
	{
		get
		{
			if (_QteConfigInited)
			{
				return _QteConfigCache;
			}
			_QteConfigInited = true;
			_QteConfigCache = ISingleBtnQte.Create(Instance.QteConfig);
			return _QteConfigCache;
		}
	}

	public static LevelQteComponent Create(ILevelQteComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new LevelQteComponent
		{
			Instance = instance.Value
		};
	}
}
