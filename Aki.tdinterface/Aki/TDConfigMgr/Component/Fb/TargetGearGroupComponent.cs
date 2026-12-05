using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class TargetGearGroupComponent : IComponentBase
{
	private ITargetGearGroupComponent Instance;

	private List<ITargetGearGroupConfig> _GroupConfigsCache;

	private bool _GroupConfigsInited;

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

	public virtual string Type => Instance.Type;

	public virtual List<ITargetGearGroupConfig> GroupConfigs
	{
		get
		{
			if (_GroupConfigsInited)
			{
				return _GroupConfigsCache;
			}
			_GroupConfigsInited = true;
			int groupConfigsLength = Instance.GroupConfigsLength;
			_GroupConfigsCache = new List<ITargetGearGroupConfig>(groupConfigsLength);
			for (int i = 0; i < groupConfigsLength; i++)
			{
				_GroupConfigsCache.Add(ITargetGearGroupConfig.Create(Instance.GroupConfigs(i)));
			}
			return _GroupConfigsCache;
		}
	}

	public static TargetGearGroupComponent Create(ITargetGearGroupComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TargetGearGroupComponent
		{
			Instance = instance.Value
		};
	}
}
