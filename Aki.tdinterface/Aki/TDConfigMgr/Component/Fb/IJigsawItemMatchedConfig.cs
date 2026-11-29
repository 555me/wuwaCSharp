using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IJigsawItemMatchedConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IJigsawItemMatchedConfig Instance;

	private IPieceIndex? _TargetIndexCache;

	private bool _TargetIndexInited;

	private List<int> _JigsawItemIdsCache;

	private bool _JigsawItemIdsInited;

	private List<ActionInfo>? _ActionsCache;

	private bool _ActionsInited;

	private List<IConditionAction>? _ConditionActionsCache;

	private bool _ConditionActionsInited;

	private List<ActionInfo>? _UnmatchedActionsCache;

	private bool _UnmatchedActionsInited;

	public virtual IPieceIndex TargetIndex
	{
		get
		{
			if (_TargetIndexInited)
			{
				return _TargetIndexCache;
			}
			_TargetIndexInited = true;
			_TargetIndexCache = IPieceIndex.Create(Instance.TargetIndex);
			return _TargetIndexCache;
		}
	}

	public virtual List<int> JigsawItemIds
	{
		get
		{
			if (_JigsawItemIdsInited)
			{
				return _JigsawItemIdsCache;
			}
			_JigsawItemIdsInited = true;
			int jigsawItemIdsLength = Instance.JigsawItemIdsLength;
			_JigsawItemIdsCache = new List<int>(jigsawItemIdsLength);
			for (int i = 0; i < jigsawItemIdsLength; i++)
			{
				_JigsawItemIdsCache.Add(Instance.JigsawItemIds(i));
			}
			return _JigsawItemIdsCache;
		}
	}

	public virtual List<ActionInfo>? Actions
	{
		get
		{
			if (_ActionsInited)
			{
				return _ActionsCache;
			}
			_ActionsInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int actionsLength = Instance.ActionsLength;
			_ActionsCache = new List<ActionInfo>(actionsLength);
			for (int i = 0; i < actionsLength; i++)
			{
				_ActionsCache.Add(ActionInfo.Create(Instance.Actions(i)));
			}
			return _ActionsCache;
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
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int conditionActionsLength = Instance.ConditionActionsLength;
			_ConditionActionsCache = new List<IConditionAction>(conditionActionsLength);
			for (int i = 0; i < conditionActionsLength; i++)
			{
				_ConditionActionsCache.Add(IConditionAction.Create(Instance.ConditionActions(i)));
			}
			return _ConditionActionsCache;
		}
	}

	public virtual List<ActionInfo>? UnmatchedActions
	{
		get
		{
			if (_UnmatchedActionsInited)
			{
				return _UnmatchedActionsCache;
			}
			_UnmatchedActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int unmatchedActionsLength = Instance.UnmatchedActionsLength;
			_UnmatchedActionsCache = new List<ActionInfo>(unmatchedActionsLength);
			for (int i = 0; i < unmatchedActionsLength; i++)
			{
				_UnmatchedActionsCache.Add(ActionInfo.Create(Instance.UnmatchedActions(i)));
			}
			return _UnmatchedActionsCache;
		}
	}

	public static IJigsawItemMatchedConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IJigsawItemMatchedConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IJigsawItemMatchedConfig
		{
			Instance = instance.Value
		};
	}
}
