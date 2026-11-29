using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPatrol : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPatrol? FbInstance;

	protected new IPatrol_SetValue? PocoInterface;

	private List<IPatrolAction>? _ActionsCache;

	private bool _ActionsInited;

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

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	public virtual List<int>? SplineEntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityIds;
			}
			return PocoInterface?.SplineEntityIds;
		}
		set
		{
			GetOrCreatePoco().SplineEntityIds = value;
		}
	}

	public virtual bool IsCircle
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCircle;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsCircle;
		}
		set
		{
			GetOrCreatePoco().IsCircle = value;
		}
	}

	public virtual List<IPatrolAction>? Actions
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
				List<Aki.TDConfigMgr.Component.Fb.IPatrolAction> actions = FbInstance.Actions;
				if (actions != null)
				{
					_ActionsCache = new List<IPatrolAction>(actions.Count);
					for (int i = 0; i < actions.Count; i++)
					{
						_ActionsCache.Add(IPatrolAction.Create(actions[i]));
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

	private IPatrol_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPatrol 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPatrol_SetValue());
	}

	public static IPatrol Create(Aki.TDConfigMgr.Component.Fb.IPatrol? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPatrol
		{
			FbInstance = instance
		};
	}

	public static IPatrol CreateFromSetValue(IPatrol_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPatrol
		{
			PocoInterface = value
		};
	}

	public new IPatrol_SetValue ToSetValue()
	{
		return new IPatrol_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			SplineEntityId = SplineEntityId,
			SplineEntityIds = SplineEntityIds,
			IsCircle = IsCircle,
			Actions = Actions
		};
	}
}
