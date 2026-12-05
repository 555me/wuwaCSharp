using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SceneBulletComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SceneBulletComponent? FbInstance;

	protected new SceneBulletComponent_SetValue? PocoInterface;

	private List<ISceneBulletGroup> _BulletGroupsCache;

	private bool _BulletGroupsInited;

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

	public virtual bool? DisableGenerateByRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DisableGenerateByRange;
			}
			return PocoInterface?.DisableGenerateByRange;
		}
		set
		{
			GetOrCreatePoco().DisableGenerateByRange = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ISceneBulletGroup> bulletGroups = FbInstance.BulletGroups;
				if (bulletGroups != null)
				{
					_BulletGroupsCache = new List<ISceneBulletGroup>(bulletGroups.Count);
					for (int i = 0; i < bulletGroups.Count; i++)
					{
						_BulletGroupsCache.Add(ISceneBulletGroup.Create(bulletGroups[i]));
					}
				}
			}
			else
			{
				_BulletGroupsCache = PocoInterface?.BulletGroups;
			}
			return _BulletGroupsCache;
		}
		set
		{
			GetOrCreatePoco().BulletGroups = value;
			_BulletGroupsInited = false;
		}
	}

	private SceneBulletComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SceneBulletComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SceneBulletComponent_SetValue());
	}

	public static SceneBulletComponent Create(Aki.TDConfigMgr.Component.Fb.SceneBulletComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SceneBulletComponent
		{
			FbInstance = instance
		};
	}

	public static SceneBulletComponent CreateFromSetValue(SceneBulletComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SceneBulletComponent
		{
			PocoInterface = value
		};
	}

	public new SceneBulletComponent_SetValue ToSetValue()
	{
		return new SceneBulletComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DisableGenerateByRange = DisableGenerateByRange,
			BulletGroups = BulletGroups
		};
	}
}
