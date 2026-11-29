using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicSpawnMonsterComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicSpawnMonsterComponent? FbInstance;

	protected new DynamicSpawnMonsterComponent_SetValue? PocoInterface;

	private List<IConditionSpawnMonster> _GroupCache;

	private bool _GroupInited;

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

	public virtual List<IConditionSpawnMonster> Group
	{
		get
		{
			if (_GroupInited)
			{
				return _GroupCache;
			}
			_GroupInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionSpawnMonster> list = FbInstance.Group;
				if (list != null)
				{
					_GroupCache = new List<IConditionSpawnMonster>(list.Count);
					for (int i = 0; i < list.Count; i++)
					{
						_GroupCache.Add(IConditionSpawnMonster.Create(list[i]));
					}
				}
			}
			else
			{
				_GroupCache = PocoInterface?.Group;
			}
			return _GroupCache;
		}
		set
		{
			GetOrCreatePoco().Group = value;
			_GroupInited = false;
		}
	}

	private DynamicSpawnMonsterComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicSpawnMonsterComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicSpawnMonsterComponent_SetValue());
	}

	public static DynamicSpawnMonsterComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicSpawnMonsterComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicSpawnMonsterComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicSpawnMonsterComponent CreateFromSetValue(DynamicSpawnMonsterComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicSpawnMonsterComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicSpawnMonsterComponent_SetValue ToSetValue()
	{
		return new DynamicSpawnMonsterComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Group = Group
		};
	}
}
