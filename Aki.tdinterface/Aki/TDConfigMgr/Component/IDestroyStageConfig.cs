using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDestroyStageConfig : ILifeStageConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IDestroyStageConfig? FbInstance;

	protected new IDestroyStageConfig_SetValue? PocoInterface;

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

	public virtual long? BulletId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BulletId;
			}
			return PocoInterface?.BulletId;
		}
		set
		{
			GetOrCreatePoco().BulletId = value;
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

	private IDestroyStageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDestroyStageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDestroyStageConfig_SetValue());
	}

	public static IDestroyStageConfig Create(Aki.TDConfigMgr.Component.Fb.IDestroyStageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDestroyStageConfig
		{
			FbInstance = instance
		};
	}

	public static IDestroyStageConfig CreateFromSetValue(IDestroyStageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDestroyStageConfig
		{
			PocoInterface = value
		};
	}

	public new IDestroyStageConfig_SetValue ToSetValue()
	{
		return new IDestroyStageConfig_SetValue
		{
			PerformDuration = PerformDuration,
			BulletId = BulletId,
			Actions = Actions
		};
	}
}
