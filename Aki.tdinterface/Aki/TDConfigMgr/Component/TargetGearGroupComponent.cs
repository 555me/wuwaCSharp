using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TargetGearGroupComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TargetGearGroupComponent? FbInstance;

	protected new TargetGearGroupComponent_SetValue? PocoInterface;

	private List<ITargetGearGroupConfig> _GroupConfigsCache;

	private bool _GroupConfigsInited;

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

	public virtual string Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<ITargetGearGroupConfig> GroupConfigs
	{
		get
		{
			if (_GroupConfigsInited)
			{
				return _GroupConfigsCache;
			}
			_GroupConfigsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.ITargetGearGroupConfig> groupConfigs = FbInstance.GroupConfigs;
				if (groupConfigs != null)
				{
					_GroupConfigsCache = new List<ITargetGearGroupConfig>(groupConfigs.Count);
					for (int i = 0; i < groupConfigs.Count; i++)
					{
						_GroupConfigsCache.Add(ITargetGearGroupConfig.Create(groupConfigs[i]));
					}
				}
			}
			else
			{
				_GroupConfigsCache = PocoInterface?.GroupConfigs;
			}
			return _GroupConfigsCache;
		}
		set
		{
			GetOrCreatePoco().GroupConfigs = value;
			_GroupConfigsInited = false;
		}
	}

	private TargetGearGroupComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TargetGearGroupComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TargetGearGroupComponent_SetValue());
	}

	public static TargetGearGroupComponent Create(Aki.TDConfigMgr.Component.Fb.TargetGearGroupComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TargetGearGroupComponent
		{
			FbInstance = instance
		};
	}

	public static TargetGearGroupComponent CreateFromSetValue(TargetGearGroupComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TargetGearGroupComponent
		{
			PocoInterface = value
		};
	}

	public new TargetGearGroupComponent_SetValue ToSetValue()
	{
		return new TargetGearGroupComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Type = Type,
			GroupConfigs = GroupConfigs
		};
	}
}
