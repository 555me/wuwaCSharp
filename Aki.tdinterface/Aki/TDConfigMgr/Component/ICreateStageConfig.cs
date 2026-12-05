using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICreateStageConfig : ILifeStageConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.ICreateStageConfig? FbInstance;

	protected new ICreateStageConfig_SetValue? PocoInterface;

	private ICreateBulletConfig _BulletConfigCache;

	private bool _BulletConfigInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	public override float? PerformDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformDuration;
			}
			return PocoInterface?.PerformDuration;
		}
		set
		{
			GetOrCreatePoco().PerformDuration = value;
		}
	}

	public virtual ICreateBulletConfig? BulletConfig
	{
		get
		{
			if (_BulletConfigInited)
			{
				return _BulletConfigCache;
			}
			_BulletConfigInited = true;
			if (FbInstance != null)
			{
				_BulletConfigCache = ICreateBulletConfig.Create(FbInstance.BulletConfig);
			}
			else
			{
				_BulletConfigCache = PocoInterface?.BulletConfig;
			}
			return _BulletConfigCache;
		}
		set
		{
			GetOrCreatePoco().BulletConfig = value;
			_BulletConfigInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(actions[i]));
					}
				}
			}
			else
			{
				_ActionsCache = PocoInterface?.Actions;
			}
			return _ActionsCache;
		}
		set
		{
			GetOrCreatePoco().Actions = value;
			_ActionsInited = false;
		}
	}

	private ICreateStageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICreateStageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICreateStageConfig_SetValue());
	}

	public static ICreateStageConfig Create(Aki.TDConfigMgr.Component.Fb.ICreateStageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICreateStageConfig
		{
			FbInstance = instance
		};
	}

	public static ICreateStageConfig CreateFromSetValue(ICreateStageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICreateStageConfig
		{
			PocoInterface = value
		};
	}

	public new ICreateStageConfig_SetValue ToSetValue()
	{
		return new ICreateStageConfig_SetValue
		{
			PerformDuration = PerformDuration,
			BulletConfig = BulletConfig,
			Actions = Actions
		};
	}
}
