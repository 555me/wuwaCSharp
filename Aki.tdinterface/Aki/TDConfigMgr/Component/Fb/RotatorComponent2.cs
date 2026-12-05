using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class RotatorComponent2 : IComponentBase
{
	private IRotatorComponent2 Instance;

	private List<IStateRotationConfig> _ConfigCache;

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

	public virtual List<IStateRotationConfig> Config
	{
		get
		{
			if (_ConfigInited)
			{
				return _ConfigCache;
			}
			_ConfigInited = true;
			int configLength = Instance.ConfigLength;
			_ConfigCache = new List<IStateRotationConfig>(configLength);
			for (int i = 0; i < configLength; i++)
			{
				_ConfigCache.Add(IStateRotationConfig.Create(Instance.Config(i)));
			}
			return _ConfigCache;
		}
	}

	public static RotatorComponent2 Create(IRotatorComponent2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RotatorComponent2
		{
			Instance = instance.Value
		};
	}
}
