using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGroupDestroyListenConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IGroupDestroyListenConfig? FbInstance;

	protected IGroupDestroyListenConfig_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo> _OnTriggerActionsCache;

	private bool _OnTriggerActionsInited;

	private IChangeTemplateInstanceStateConfig _ChangeInstanceStateConfigCache;

	private bool _ChangeInstanceStateConfigInited;

	public virtual ETemplateEntityGroupType GroupType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GroupType;
			}
			if (PocoInterface == null)
			{
				return (ETemplateEntityGroupType)0;
			}
			return PocoInterface.GroupType;
		}
		set
		{
			GetOrCreatePoco().GroupType = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo> OnTriggerActions
	{
		get
		{
			if (_OnTriggerActionsInited)
			{
				return _OnTriggerActionsCache;
			}
			_OnTriggerActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> onTriggerActions = FbInstance.OnTriggerActions;
				if (onTriggerActions != null)
				{
					_OnTriggerActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(onTriggerActions.Count);
					for (int i = 0; i < onTriggerActions.Count; i++)
					{
						_OnTriggerActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(onTriggerActions[i]));
					}
				}
			}
			else
			{
				_OnTriggerActionsCache = PocoInterface?.OnTriggerActions;
			}
			return _OnTriggerActionsCache;
		}
		set
		{
			GetOrCreatePoco().OnTriggerActions = value;
			_OnTriggerActionsInited = false;
		}
	}

	public virtual IChangeTemplateInstanceStateConfig? ChangeInstanceStateConfig
	{
		get
		{
			if (_ChangeInstanceStateConfigInited)
			{
				return _ChangeInstanceStateConfigCache;
			}
			_ChangeInstanceStateConfigInited = true;
			if (FbInstance != null)
			{
				_ChangeInstanceStateConfigCache = IChangeTemplateInstanceStateConfig.Create(FbInstance.ChangeInstanceStateConfig);
			}
			else
			{
				_ChangeInstanceStateConfigCache = PocoInterface?.ChangeInstanceStateConfig;
			}
			return _ChangeInstanceStateConfigCache;
		}
		set
		{
			GetOrCreatePoco().ChangeInstanceStateConfig = value;
			_ChangeInstanceStateConfigInited = false;
		}
	}

	private IGroupDestroyListenConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGroupDestroyListenConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGroupDestroyListenConfig_SetValue());
	}

	public static IGroupDestroyListenConfig Create(Aki.TDConfigMgr.Component.Fb.IGroupDestroyListenConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGroupDestroyListenConfig
		{
			FbInstance = instance
		};
	}

	public static IGroupDestroyListenConfig CreateFromSetValue(IGroupDestroyListenConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGroupDestroyListenConfig
		{
			PocoInterface = value
		};
	}

	public IGroupDestroyListenConfig_SetValue ToSetValue()
	{
		return new IGroupDestroyListenConfig_SetValue
		{
			GroupType = GroupType,
			OnTriggerActions = OnTriggerActions,
			ChangeInstanceStateConfig = ChangeInstanceStateConfig
		};
	}
}
