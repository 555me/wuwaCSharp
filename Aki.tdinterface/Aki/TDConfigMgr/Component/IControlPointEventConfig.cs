using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IControlPointEventConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IControlPointEventConfig? FbInstance;

	protected IControlPointEventConfig_SetValue? PocoInterface;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _LeftInEventActionsCache;

	private bool _LeftInEventActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _LeftOutEventActionsCache;

	private bool _LeftOutEventActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _RightInEventActionsCache;

	private bool _RightInEventActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _RightOutEventActionsCache;

	private bool _RightOutEventActionsInited;

	public virtual int Index
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Index;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Index;
		}
		set
		{
			GetOrCreatePoco().Index = value;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? LeftInEventActions
	{
		get
		{
			if (_LeftInEventActionsInited)
			{
				return _LeftInEventActionsCache;
			}
			_LeftInEventActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> leftInEventActions = FbInstance.LeftInEventActions;
				if (leftInEventActions != null)
				{
					_LeftInEventActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(leftInEventActions.Count);
					for (int i = 0; i < leftInEventActions.Count; i++)
					{
						_LeftInEventActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(leftInEventActions[i]));
					}
				}
			}
			else
			{
				_LeftInEventActionsCache = PocoInterface?.LeftInEventActions;
			}
			return _LeftInEventActionsCache;
		}
		set
		{
			GetOrCreatePoco().LeftInEventActions = value;
			_LeftInEventActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? LeftOutEventActions
	{
		get
		{
			if (_LeftOutEventActionsInited)
			{
				return _LeftOutEventActionsCache;
			}
			_LeftOutEventActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> leftOutEventActions = FbInstance.LeftOutEventActions;
				if (leftOutEventActions != null)
				{
					_LeftOutEventActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(leftOutEventActions.Count);
					for (int i = 0; i < leftOutEventActions.Count; i++)
					{
						_LeftOutEventActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(leftOutEventActions[i]));
					}
				}
			}
			else
			{
				_LeftOutEventActionsCache = PocoInterface?.LeftOutEventActions;
			}
			return _LeftOutEventActionsCache;
		}
		set
		{
			GetOrCreatePoco().LeftOutEventActions = value;
			_LeftOutEventActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? RightInEventActions
	{
		get
		{
			if (_RightInEventActionsInited)
			{
				return _RightInEventActionsCache;
			}
			_RightInEventActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> rightInEventActions = FbInstance.RightInEventActions;
				if (rightInEventActions != null)
				{
					_RightInEventActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(rightInEventActions.Count);
					for (int i = 0; i < rightInEventActions.Count; i++)
					{
						_RightInEventActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(rightInEventActions[i]));
					}
				}
			}
			else
			{
				_RightInEventActionsCache = PocoInterface?.RightInEventActions;
			}
			return _RightInEventActionsCache;
		}
		set
		{
			GetOrCreatePoco().RightInEventActions = value;
			_RightInEventActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? RightOutEventActions
	{
		get
		{
			if (_RightOutEventActionsInited)
			{
				return _RightOutEventActionsCache;
			}
			_RightOutEventActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> rightOutEventActions = FbInstance.RightOutEventActions;
				if (rightOutEventActions != null)
				{
					_RightOutEventActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(rightOutEventActions.Count);
					for (int i = 0; i < rightOutEventActions.Count; i++)
					{
						_RightOutEventActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(rightOutEventActions[i]));
					}
				}
			}
			else
			{
				_RightOutEventActionsCache = PocoInterface?.RightOutEventActions;
			}
			return _RightOutEventActionsCache;
		}
		set
		{
			GetOrCreatePoco().RightOutEventActions = value;
			_RightOutEventActionsInited = false;
		}
	}

	private IControlPointEventConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IControlPointEventConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IControlPointEventConfig_SetValue());
	}

	public static IControlPointEventConfig Create(Aki.TDConfigMgr.Component.Fb.IControlPointEventConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IControlPointEventConfig
		{
			FbInstance = instance
		};
	}

	public static IControlPointEventConfig CreateFromSetValue(IControlPointEventConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IControlPointEventConfig
		{
			PocoInterface = value
		};
	}

	public IControlPointEventConfig_SetValue ToSetValue()
	{
		return new IControlPointEventConfig_SetValue
		{
			Index = Index,
			LeftInEventActions = LeftInEventActions,
			LeftOutEventActions = LeftOutEventActions,
			RightInEventActions = RightInEventActions,
			RightOutEventActions = RightOutEventActions
		};
	}
}
