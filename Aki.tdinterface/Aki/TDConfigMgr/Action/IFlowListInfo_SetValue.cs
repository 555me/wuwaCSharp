using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IFlowListInfo_SetValue
{
	public int Id;

	public Dictionary<int, IFlowTextConfig> Texts;

	public List<IFlowInfo> Flows;

	public int? _selectedFlowId;

	public List<IFlowSelectedNode>? _multiSelectedNodes;

	public string? _filterText;

	public string? _highlightText;

	public List<EAction>? _filterActions;

	public List<EAction>? _highlightActions;

	public string? _filterEntityIdText;

	public string? _highlightEntityIdText;

	public List<string>? _highlightDataPaths;

	public string? _focusDataPath;

	public string? EdPlotPath;

	public bool? EdPreviewOnly;

	public Dictionary<string, List<string>>? EdBubbleActorNames;
}
