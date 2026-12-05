using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class GravityFlipComponent : IComponentBase
{
	private IGravityFlipComponent Instance;

	private List<IGravityFlipConfig> _ConfigCache;

	private bool _ConfigInited;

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

	public virtual List<IGravityFlipConfig> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			int configLength = Instance.ConfigLength;
			_ConfigCache = new List<IGravityFlipConfig>(configLength);
			for (int i = 0; i < configLength; i++)
			{
				_ConfigCache.Add(IGravityFlipConfig.Create(Instance.Config(i)));
			}
			return _ConfigCache;
		}
	}

	public virtual EGravityFlipType DefaultGravity => (EGravityFlipType)Instance.DefaultGravity;

	public static GravityFlipComponent Create(IGravityFlipComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GravityFlipComponent
		{
			Instance = instance.Value
		};
	}
}
