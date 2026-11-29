using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFlowListInfo
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFlowListInfo Instance;

	private Dictionary<int, IFlowTextConfig> _TextsCache;

	private bool _TextsInited;

	private List<IFlowInfo> _FlowsCache;

	private bool _FlowsInited;

	private List<IFlowSelectedNode>? __MultiSelectedNodesCache;

	private bool __MultiSelectedNodesInited;

	private List<EAction>? __FilterActionsCache;

	private bool __FilterActionsInited;

	private List<EAction>? __HighlightActionsCache;

	private bool __HighlightActionsInited;

	private List<string>? __HighlightDataPathsCache;

	private bool __HighlightDataPathsInited;

	public virtual int Id => Instance.Id;

	public virtual Dictionary<int, IFlowTextConfig> Texts
	{
		get
		{
			if (_TextsInited)
			{
				return _TextsCache;
			}
			_TextsInited = true;
			_TextsCache = new Dictionary<int, IFlowTextConfig>();
			int textsLength = Instance.TextsLength;
			for (int i = 0; i < textsLength; i++)
			{
				Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_IFlowTextConfig? record_Int_IFlowTextConfig = Instance.Texts(i);
				if (record_Int_IFlowTextConfig.HasValue)
				{
					Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_IFlowTextConfig value = record_Int_IFlowTextConfig.Value;
					int key = value.Key;
					_TextsCache[key] = IFlowTextConfig.Create(value.Value);
				}
			}
			return _TextsCache;
		}
	}

	public virtual List<IFlowInfo> Flows
	{
		get
		{
			if (_FlowsInited)
			{
				return _FlowsCache;
			}
			_FlowsInited = true;
			int flowsLength = Instance.FlowsLength;
			_FlowsCache = new List<IFlowInfo>(flowsLength);
			for (int i = 0; i < flowsLength; i++)
			{
				_FlowsCache.Add(IFlowInfo.Create(Instance.Flows(i)));
			}
			return _FlowsCache;
		}
	}

	public virtual int? _SelectedFlowId
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance._SelectedFlowId;
		}
	}

	public virtual List<IFlowSelectedNode>? _MultiSelectedNodes
	{
		get
		{
			if (__MultiSelectedNodesInited)
			{
				return __MultiSelectedNodesCache;
			}
			__MultiSelectedNodesInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int multiSelectedNodesLength = Instance._MultiSelectedNodesLength;
			__MultiSelectedNodesCache = new List<IFlowSelectedNode>(multiSelectedNodesLength);
			for (int i = 0; i < multiSelectedNodesLength; i++)
			{
				__MultiSelectedNodesCache.Add(IFlowSelectedNode.Create(Instance._MultiSelectedNodes(i)));
			}
			return __MultiSelectedNodesCache;
		}
	}

	public virtual string? _FilterText => Instance._FilterText;

	public virtual string? _HighlightText => Instance._HighlightText;

	public virtual List<EAction>? _FilterActions
	{
		get
		{
			if (__FilterActionsInited)
			{
				return __FilterActionsCache;
			}
			__FilterActionsInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int filterActionsLength = Instance._FilterActionsLength;
			__FilterActionsCache = new List<EAction>(filterActionsLength);
			for (int i = 0; i < filterActionsLength; i++)
			{
				__FilterActionsCache.Add((EAction)Instance._FilterActions(i));
			}
			return __FilterActionsCache;
		}
	}

	public virtual List<EAction>? _HighlightActions
	{
		get
		{
			if (__HighlightActionsInited)
			{
				return __HighlightActionsCache;
			}
			__HighlightActionsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int highlightActionsLength = Instance._HighlightActionsLength;
			__HighlightActionsCache = new List<EAction>(highlightActionsLength);
			for (int i = 0; i < highlightActionsLength; i++)
			{
				__HighlightActionsCache.Add((EAction)Instance._HighlightActions(i));
			}
			return __HighlightActionsCache;
		}
	}

	public virtual string? _FilterEntityIdText => Instance._FilterEntityIdText;

	public virtual string? _HighlightEntityIdText => Instance._HighlightEntityIdText;

	public virtual List<string>? _HighlightDataPaths
	{
		get
		{
			if (__HighlightDataPathsInited)
			{
				return __HighlightDataPathsCache;
			}
			__HighlightDataPathsInited = true;
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			int highlightDataPathsLength = Instance._HighlightDataPathsLength;
			__HighlightDataPathsCache = new List<string>(highlightDataPathsLength);
			for (int i = 0; i < highlightDataPathsLength; i++)
			{
				__HighlightDataPathsCache.Add(Instance._HighlightDataPaths(i));
			}
			return __HighlightDataPathsCache;
		}
	}

	public virtual string? _FocusDataPath => Instance._FocusDataPath;

	public virtual string? EdPlotPath => null;

	public virtual bool? EdPreviewOnly => null;

	public virtual Dictionary<string, List<string>>? EdBubbleActorNames => null;

	public static IFlowListInfo Create(Aki.UniverseEditor.Interface.Fbs.Action.IFlowListInfo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFlowListInfo
		{
			Instance = instance.Value
		};
	}
}
