using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFoxJumpInteractPoint : IExploreSkillInteractType
{
	protected new Aki.TDConfigMgr.Component.Fb.IFoxJumpInteractPoint? FbInstance;

	protected new IFoxJumpInteractPoint_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _ActionsCache;

	private bool _ActionsInited;

	public override EExploreSkillInteractType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EExploreSkillInteractType.PullGiant;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int LockConfigId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LockConfigId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.LockConfigId;
		}
		set
		{
			GetOrCreatePoco().LockConfigId = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> Actions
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

	public virtual IFoxJumpInteractPointRelationType PositionConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PositionConfig;
			}
			return PocoInterface?.PositionConfig;
		}
		set
		{
			GetOrCreatePoco().PositionConfig = value;
		}
	}

	private IFoxJumpInteractPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFoxJumpInteractPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFoxJumpInteractPoint_SetValue());
	}

	public static IFoxJumpInteractPoint Create(Aki.TDConfigMgr.Component.Fb.IFoxJumpInteractPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFoxJumpInteractPoint
		{
			FbInstance = instance
		};
	}

	public static IFoxJumpInteractPoint CreateFromSetValue(IFoxJumpInteractPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFoxJumpInteractPoint
		{
			PocoInterface = value
		};
	}

	public new IFoxJumpInteractPoint_SetValue ToSetValue()
	{
		return new IFoxJumpInteractPoint_SetValue
		{
			Type = Type,
			LockConfigId = LockConfigId,
			Actions = Actions,
			PositionConfig = PositionConfig
		};
	}
}
