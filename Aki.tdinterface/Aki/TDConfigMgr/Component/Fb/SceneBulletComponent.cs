using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class SceneBulletComponent : IComponentBase
{
	private ISceneBulletComponent Instance;

	private List<ISceneBulletGroup> _BulletGroupsCache;

	private bool _BulletGroupsInited;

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

	public virtual bool? DisableGenerateByRange
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DisableGenerateByRange;
		}
	}

	public virtual List<ISceneBulletGroup> BulletGroups
	{
		get
		{
			if (_BulletGroupsInited)
			{
				return _BulletGroupsCache;
			}
			_BulletGroupsInited = true;
			int bulletGroupsLength = Instance.BulletGroupsLength;
			_BulletGroupsCache = new List<ISceneBulletGroup>(bulletGroupsLength);
			for (int i = 0; i < bulletGroupsLength; i++)
			{
				_BulletGroupsCache.Add(ISceneBulletGroup.Create(Instance.BulletGroups(i)));
			}
			return _BulletGroupsCache;
		}
	}

	public static SceneBulletComponent Create(ISceneBulletComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SceneBulletComponent
		{
			Instance = instance.Value
		};
	}
}
