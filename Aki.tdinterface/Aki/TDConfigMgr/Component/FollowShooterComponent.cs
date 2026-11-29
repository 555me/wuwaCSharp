using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class FollowShooterComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.FollowShooterComponent? FbInstance;

	protected new FollowShooterComponent_SetValue? PocoInterface;

	private IFollowShooterJellyFishConfig _TypeConfigCache;

	private bool _TypeConfigInited;

	private List<IEntityCategory>? _LockableCategoriesCache;

	private bool _LockableCategoriesInited;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual string Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	public virtual IFollowShooterJellyFishConfig? TypeConfig
	{
		get
		{
			if (_TypeConfigInited)
			{
				return _TypeConfigCache;
			}
			_TypeConfigInited = true;
			if (FbInstance != null)
			{
				_TypeConfigCache = IFollowShooterJellyFishConfig.Create(FbInstance.TypeConfig);
			}
			else
			{
				_TypeConfigCache = PocoInterface?.TypeConfig;
			}
			return _TypeConfigCache;
		}
		set
		{
			GetOrCreatePoco().TypeConfig = value;
			_TypeConfigInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityCategory> lockableCategories = FbInstance.LockableCategories;
				if (lockableCategories != null)
				{
					_LockableCategoriesCache = new List<IEntityCategory>(lockableCategories.Count);
					for (int i = 0; i < lockableCategories.Count; i++)
					{
						_LockableCategoriesCache.Add(IEntityCategory.Create(lockableCategories[i]));
					}
				}
			}
			else
			{
				_LockableCategoriesCache = PocoInterface?.LockableCategories;
			}
			return _LockableCategoriesCache;
		}
		set
		{
			GetOrCreatePoco().LockableCategories = value;
			_LockableCategoriesInited = false;
		}
	}

	private FollowShooterComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("FollowShooterComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new FollowShooterComponent_SetValue());
	}

	public static FollowShooterComponent Create(Aki.TDConfigMgr.Component.Fb.FollowShooterComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new FollowShooterComponent
		{
			FbInstance = instance
		};
	}

	public static FollowShooterComponent CreateFromSetValue(FollowShooterComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new FollowShooterComponent
		{
			PocoInterface = value
		};
	}

	public new FollowShooterComponent_SetValue ToSetValue()
	{
		return new FollowShooterComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config,
			TypeConfig = TypeConfig,
			LockableCategories = LockableCategories
		};
	}
}
