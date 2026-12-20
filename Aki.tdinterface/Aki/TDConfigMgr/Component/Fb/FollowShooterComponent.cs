using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class FollowShooterComponent : IComponentBase
{
	private IFollowShooterComponent Instance;

	private Aki.TDConfigMgr.Component.IFollowShooterConfig _TypeConfigCache;

	private bool _TypeConfigInited;

	private List<IEntityCategory>? _LockableCategoriesCache;

	private bool _LockableCategoriesInited;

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

	public virtual string Config => Instance.Config;

	public virtual Aki.TDConfigMgr.Component.IFollowShooterConfig TypeConfig
	{
		get
		{
			if (_TypeConfigInited)
			{
				return _TypeConfigCache;
			}
			_TypeConfigInited = true;
			_TypeConfigCache = ComponentReadHelper.ReadFollowShooterComponent_TypeConfig(Instance);
			return _TypeConfigCache;
		}
	}

	public virtual List<IEntityCategory>? LockableCategories
	{
		get
		{
			if (_LockableCategoriesInited)
			{
				return _LockableCategoriesCache;
			}
			_LockableCategoriesInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int lockableCategoriesLength = Instance.LockableCategoriesLength;
			_LockableCategoriesCache = new List<IEntityCategory>(lockableCategoriesLength);
			for (int i = 0; i < lockableCategoriesLength; i++)
			{
				_LockableCategoriesCache.Add(IEntityCategory.Create(Instance.LockableCategories(i)));
			}
			return _LockableCategoriesCache;
		}
	}

	public static FollowShooterComponent Create(IFollowShooterComponent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FollowShooterComponent
		{
			Instance = instance.Value
		};
	}
}
