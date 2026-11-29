using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class EntityGroupComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.EntityGroupComponent? FbInstance;

	protected new EntityGroupComponent_SetValue? PocoInterface;

	private List<IEntityStateTrigger> _StateTriggersCache;

	private bool _StateTriggersInited;

	private IFinishStateTrigger _FinishStateCache;

	private bool _FinishStateInited;

	private IFailureStateTrigger _FailureStateCache;

	private bool _FailureStateInited;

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

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	public virtual List<IEntityStateTrigger> StateTriggers
	{
		get
		{
			if (_StateTriggersInited)
			{
				return _StateTriggersCache;
			}
			_StateTriggersInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IEntityStateTrigger> stateTriggers = FbInstance.StateTriggers;
				if (stateTriggers != null)
				{
					_StateTriggersCache = new List<IEntityStateTrigger>(stateTriggers.Count);
					for (int i = 0; i < stateTriggers.Count; i++)
					{
						_StateTriggersCache.Add(IEntityStateTrigger.Create(stateTriggers[i]));
					}
				}
			}
			else
			{
				_StateTriggersCache = PocoInterface?.StateTriggers;
			}
			return _StateTriggersCache;
		}
		set
		{
			GetOrCreatePoco().StateTriggers = value;
			_StateTriggersInited = false;
		}
	}

	public virtual IFinishStateTrigger FinishState
	{
		get
		{
			if (_FinishStateInited)
			{
				return _FinishStateCache;
			}
			_FinishStateInited = true;
			if (FbInstance != null)
			{
				_FinishStateCache = IFinishStateTrigger.Create(FbInstance.FinishState);
			}
			else
			{
				_FinishStateCache = PocoInterface?.FinishState;
			}
			return _FinishStateCache;
		}
		set
		{
			GetOrCreatePoco().FinishState = value;
			_FinishStateInited = false;
		}
	}

	public virtual IFailureStateTrigger? FailureState
	{
		get
		{
			if (_FailureStateInited)
			{
				return _FailureStateCache;
			}
			_FailureStateInited = true;
			if (FbInstance != null)
			{
				_FailureStateCache = IFailureStateTrigger.Create(FbInstance.FailureState);
			}
			else
			{
				_FailureStateCache = PocoInterface?.FailureState;
			}
			return _FailureStateCache;
		}
		set
		{
			GetOrCreatePoco().FailureState = value;
			_FailureStateInited = false;
		}
	}

	private EntityGroupComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("EntityGroupComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new EntityGroupComponent_SetValue());
	}

	public static EntityGroupComponent Create(Aki.TDConfigMgr.Component.Fb.EntityGroupComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new EntityGroupComponent
		{
			FbInstance = instance
		};
	}

	public static EntityGroupComponent CreateFromSetValue(EntityGroupComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new EntityGroupComponent
		{
			PocoInterface = value
		};
	}

	public new EntityGroupComponent_SetValue ToSetValue()
	{
		return new EntityGroupComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			EntityIds = EntityIds,
			StateTriggers = StateTriggers,
			FinishState = FinishState,
			FailureState = FailureState
		};
	}
}
