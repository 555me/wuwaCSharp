using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class IAddTimeConfig
{
	protected Aki.TDConfigMgr.Quest.Fb.IAddTimeConfig? FbInstance;

	protected IAddTimeConfig_SetValue? PocoInterface;

	private IKillMonster _MonsterConfigCache;

	private bool _MonsterConfigInited;

	private List<IAddTimeStateCondition>? _StateConfigCache;

	private bool _StateConfigInited;

	public virtual IKillMonster? MonsterConfig
	{
		get
		{
			if (_MonsterConfigInited)
			{
				return _MonsterConfigCache;
			}
			_MonsterConfigInited = true;
			if (FbInstance != null)
			{
				_MonsterConfigCache = IKillMonster.Create(FbInstance.MonsterConfig);
			}
			else
			{
				_MonsterConfigCache = PocoInterface?.MonsterConfig;
			}
			return _MonsterConfigCache;
		}
		set
		{
			GetOrCreatePoco().MonsterConfig = value;
			_MonsterConfigInited = false;
		}
	}

	public virtual List<IAddTimeStateCondition>? StateConfig
	{
		get
		{
			if (_StateConfigInited)
			{
				return _StateConfigCache;
			}
			_StateConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Quest.Fb.IAddTimeStateCondition> stateConfig = FbInstance.StateConfig;
				if (stateConfig != null)
				{
					_StateConfigCache = new List<IAddTimeStateCondition>(stateConfig.Count);
					for (int i = 0; i < stateConfig.Count; i++)
					{
						_StateConfigCache.Add(IAddTimeStateCondition.Create(stateConfig[i]));
					}
				}
			}
			else
			{
				_StateConfigCache = PocoInterface?.StateConfig;
			}
			return _StateConfigCache;
		}
		set
		{
			GetOrCreatePoco().StateConfig = value;
			_StateConfigInited = false;
		}
	}

	private IAddTimeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IAddTimeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IAddTimeConfig_SetValue());
	}

	public static IAddTimeConfig Create(Aki.TDConfigMgr.Quest.Fb.IAddTimeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAddTimeConfig
		{
			FbInstance = instance
		};
	}

	public static IAddTimeConfig CreateFromSetValue(IAddTimeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAddTimeConfig
		{
			PocoInterface = value
		};
	}

	public IAddTimeConfig_SetValue ToSetValue()
	{
		return new IAddTimeConfig_SetValue
		{
			MonsterConfig = MonsterConfig,
			StateConfig = StateConfig
		};
	}
}
