using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Action.Fb;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IJigsawItemMatchedConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IJigsawItemMatchedConfig? FbInstance;

	protected IJigsawItemMatchedConfig_SetValue? PocoInterface;

	private Aki.TDConfigMgr.Action.IPieceIndex _TargetIndexCache;

	private bool _TargetIndexInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	private List<IConditionAction>? _ConditionActionsCache;

	private bool _ConditionActionsInited;

	private List<Aki.TDConfigMgr.Action.ActionInfo>? _UnmatchedActionsCache;

	private bool _UnmatchedActionsInited;

	public virtual Aki.TDConfigMgr.Action.IPieceIndex TargetIndex
	{
		get
		{
			if (_TargetIndexInited)
			{
				return _TargetIndexCache;
			}
			_TargetIndexInited = true;
			if (FbInstance != null)
			{
				_TargetIndexCache = Aki.TDConfigMgr.Action.IPieceIndex.Create(FbInstance.TargetIndex);
			}
			else
			{
				_TargetIndexCache = PocoInterface?.TargetIndex;
			}
			return _TargetIndexCache;
		}
		set
		{
			GetOrCreatePoco().TargetIndex = value;
			_TargetIndexInited = false;
		}
	}

	public virtual List<int> JigsawItemIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.JigsawItemIds;
			}
			return PocoInterface?.JigsawItemIds;
		}
		set
		{
			GetOrCreatePoco().JigsawItemIds = value;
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

	public virtual List<IConditionAction>? ConditionActions
	{
		get
		{
			if (_ConditionActionsInited)
			{
				return _ConditionActionsCache;
			}
			_ConditionActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Component.Fb.IConditionAction> conditionActions = FbInstance.ConditionActions;
				if (conditionActions != null)
				{
					_ConditionActionsCache = new List<IConditionAction>(conditionActions.Count);
					for (int i = 0; i < conditionActions.Count; i++)
					{
						_ConditionActionsCache.Add(IConditionAction.Create(conditionActions[i]));
					}
				}
			}
			else
			{
				_ConditionActionsCache = PocoInterface?.ConditionActions;
			}
			return _ConditionActionsCache;
		}
		set
		{
			GetOrCreatePoco().ConditionActions = value;
			_ConditionActionsInited = false;
		}
	}

	public virtual List<Aki.TDConfigMgr.Action.ActionInfo>? UnmatchedActions
	{
		get
		{
			if (_UnmatchedActionsInited)
			{
				return _UnmatchedActionsCache;
			}
			_UnmatchedActionsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ActionInfo> unmatchedActions = FbInstance.UnmatchedActions;
				if (unmatchedActions != null)
				{
					_UnmatchedActionsCache = new List<Aki.TDConfigMgr.Action.ActionInfo>(unmatchedActions.Count);
					for (int i = 0; i < unmatchedActions.Count; i++)
					{
						_UnmatchedActionsCache.Add(Aki.TDConfigMgr.Action.ActionInfo.Create(unmatchedActions[i]));
					}
				}
			}
			else
			{
				_UnmatchedActionsCache = PocoInterface?.UnmatchedActions;
			}
			return _UnmatchedActionsCache;
		}
		set
		{
			GetOrCreatePoco().UnmatchedActions = value;
			_UnmatchedActionsInited = false;
		}
	}

	private IJigsawItemMatchedConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IJigsawItemMatchedConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IJigsawItemMatchedConfig_SetValue());
	}

	public static IJigsawItemMatchedConfig Create(Aki.TDConfigMgr.Component.Fb.IJigsawItemMatchedConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IJigsawItemMatchedConfig
		{
			FbInstance = instance
		};
	}

	public static IJigsawItemMatchedConfig CreateFromSetValue(IJigsawItemMatchedConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IJigsawItemMatchedConfig
		{
			PocoInterface = value
		};
	}

	public IJigsawItemMatchedConfig_SetValue ToSetValue()
	{
		return new IJigsawItemMatchedConfig_SetValue
		{
			TargetIndex = TargetIndex,
			JigsawItemIds = JigsawItemIds,
			Actions = Actions,
			ConditionActions = ConditionActions,
			UnmatchedActions = UnmatchedActions
		};
	}
}
