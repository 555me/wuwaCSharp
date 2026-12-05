using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class FollowDecorationComponent : IComponentBase
{
	private IFollowDecorationComponent Instance;

	private IFollowDecorationChairConfig? _DecorationConfigCache;

	private bool _DecorationConfigInited;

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

	public virtual IFollowDecorationChairConfig DecorationConfig
	{
		get
		{
			if (_DecorationConfigInited)
			{
				return _DecorationConfigCache;
			}
			_DecorationConfigInited = true;
			_DecorationConfigCache = IFollowDecorationChairConfig.Create(Instance.DecorationConfig);
			return _DecorationConfigCache;
		}
	}

	public static FollowDecorationComponent Create(IFollowDecorationComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FollowDecorationComponent
		{
			Instance = instance.Value
		};
	}
}
