using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IFlowListInfo
{
	protected Aki.TDConfigMgr.Action.Fb.IFlowListInfo? FbInstance;

	protected IFlowListInfo_SetValue? PocoInterface;

	private Dictionary<int, IFlowTextConfig> _TextsCache;

	private bool _TextsInited;

	private List<IFlowInfo> _FlowsCache;

	private bool _FlowsInited;

	private List<IFlowSelectedNode>? __MultiSelectedNodesCache;

	private bool __MultiSelectedNodesInited;

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	public virtual Dictionary<int, IFlowTextConfig> Texts
	{
		get
		{
			if (_TextsInited)
			{
				return _TextsCache;
			}
			_TextsInited = true;
			if (FbInstance != null)
			{
				Dictionary<int, Aki.TDConfigMgr.Action.Fb.IFlowTextConfig> texts = FbInstance.Texts;
				if (texts != null)
				{
					_TextsCache = new Dictionary<int, IFlowTextConfig>();
					foreach (KeyValuePair<int, Aki.TDConfigMgr.Action.Fb.IFlowTextConfig> item in texts)
					{
						_TextsCache[item.Key] = IFlowTextConfig.Create(item.Value);
					}
				}
			}
			else if (PocoInterface != null)
			{
				_TextsCache = PocoInterface?.Texts;
			}
			return _TextsCache;
		}
		set
		{
			GetOrCreatePoco().Texts = value;
			_TextsInited = false;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IFlowInfo> flows = FbInstance.Flows;
				if (flows != null)
				{
					_FlowsCache = new List<IFlowInfo>(flows.Count);
					for (int i = 0; i < flows.Count; i++)
					{
						_FlowsCache.Add(IFlowInfo.Create(flows[i]));
					}
				}
			}
			else
			{
				_FlowsCache = PocoInterface?.Flows;
			}
			return _FlowsCache;
		}
		set
		{
			GetOrCreatePoco().Flows = value;
			_FlowsInited = false;
		}
	}

	public virtual int? _SelectedFlowId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._SelectedFlowId;
			}
			return PocoInterface?._selectedFlowId;
		}
		set
		{
			GetOrCreatePoco()._selectedFlowId = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IFlowSelectedNode> multiSelectedNodes = FbInstance._MultiSelectedNodes;
				if (multiSelectedNodes != null)
				{
					__MultiSelectedNodesCache = new List<IFlowSelectedNode>(multiSelectedNodes.Count);
					for (int i = 0; i < multiSelectedNodes.Count; i++)
					{
						__MultiSelectedNodesCache.Add(IFlowSelectedNode.Create(multiSelectedNodes[i]));
					}
				}
			}
			else
			{
				__MultiSelectedNodesCache = PocoInterface?._multiSelectedNodes;
			}
			return __MultiSelectedNodesCache;
		}
		set
		{
			GetOrCreatePoco()._multiSelectedNodes = value;
			__MultiSelectedNodesInited = false;
		}
	}

	public virtual string? _FilterText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._FilterText;
			}
			return PocoInterface?._filterText;
		}
		set
		{
			GetOrCreatePoco()._filterText = value;
		}
	}

	public virtual string? _HighlightText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._HighlightText;
			}
			return PocoInterface?._highlightText;
		}
		set
		{
			GetOrCreatePoco()._highlightText = value;
		}
	}

	public virtual List<EAction>? _FilterActions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._FilterActions;
			}
			return PocoInterface?._filterActions;
		}
		set
		{
			GetOrCreatePoco()._filterActions = value;
		}
	}

	public virtual List<EAction>? _HighlightActions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._HighlightActions;
			}
			return PocoInterface?._highlightActions;
		}
		set
		{
			GetOrCreatePoco()._highlightActions = value;
		}
	}

	public virtual string? _FilterEntityIdText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._FilterEntityIdText;
			}
			return PocoInterface?._filterEntityIdText;
		}
		set
		{
			GetOrCreatePoco()._filterEntityIdText = value;
		}
	}

	public virtual string? _HighlightEntityIdText
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._HighlightEntityIdText;
			}
			return PocoInterface?._highlightEntityIdText;
		}
		set
		{
			GetOrCreatePoco()._highlightEntityIdText = value;
		}
	}

	public virtual List<string>? _HighlightDataPaths
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._HighlightDataPaths;
			}
			return PocoInterface?._highlightDataPaths;
		}
		set
		{
			GetOrCreatePoco()._highlightDataPaths = value;
		}
	}

	public virtual string? _FocusDataPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance._FocusDataPath;
			}
			return PocoInterface?._focusDataPath;
		}
		set
		{
			GetOrCreatePoco()._focusDataPath = value;
		}
	}

	public virtual string? EdPlotPath
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotPath;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotPath = value;
		}
	}

	public virtual bool? EdPreviewOnly
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPreviewOnly;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPreviewOnly = value;
		}
	}

	public virtual Dictionary<string, List<string>>? EdBubbleActorNames
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdBubbleActorNames;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdBubbleActorNames = value;
		}
	}

	private IFlowListInfo_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFlowListInfo 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFlowListInfo_SetValue());
	}

	public static IFlowListInfo Create(Aki.TDConfigMgr.Action.Fb.IFlowListInfo? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFlowListInfo
		{
			FbInstance = instance
		};
	}

	public static IFlowListInfo CreateFromSetValue(IFlowListInfo_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFlowListInfo
		{
			PocoInterface = value
		};
	}

	public IFlowListInfo_SetValue ToSetValue()
	{
		return new IFlowListInfo_SetValue
		{
			Id = Id,
			Texts = Texts,
			Flows = Flows,
			_selectedFlowId = _SelectedFlowId,
			_multiSelectedNodes = _MultiSelectedNodes,
			_filterText = _FilterText,
			_highlightText = _HighlightText,
			_filterActions = _FilterActions,
			_highlightActions = _HighlightActions,
			_filterEntityIdText = _FilterEntityIdText,
			_highlightEntityIdText = _HighlightEntityIdText,
			_highlightDataPaths = _HighlightDataPaths,
			_focusDataPath = _FocusDataPath,
			EdPlotPath = EdPlotPath,
			EdPreviewOnly = EdPreviewOnly,
			EdBubbleActorNames = EdBubbleActorNames
		};
	}
}
