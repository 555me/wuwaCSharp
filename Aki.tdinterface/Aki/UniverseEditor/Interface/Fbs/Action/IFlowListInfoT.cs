using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowListInfoT
{
	public int Id { get; set; }

	public List<Record_Int_IFlowTextConfigT> Texts { get; set; }

	public List<IFlowInfoT> Flows { get; set; }

	public int _SelectedFlowId { get; set; }

	public List<IFlowSelectedNodeT> _MultiSelectedNodes { get; set; }

	public string _FilterText { get; set; }

	public string _HighlightText { get; set; }

	public List<EAction> _FilterActions { get; set; }

	public List<EAction> _HighlightActions { get; set; }

	public string _FilterEntityIdText { get; set; }

	public string _HighlightEntityIdText { get; set; }

	public List<string> _HighlightDataPaths { get; set; }

	public string _FocusDataPath { get; set; }

	public byte NullMask { get; set; }

	public IFlowListInfoT()
	{
		Id = 0;
		Texts = null;
		Flows = null;
		_SelectedFlowId = 0;
		_MultiSelectedNodes = null;
		_FilterText = null;
		_HighlightText = null;
		_FilterActions = null;
		_HighlightActions = null;
		_FilterEntityIdText = null;
		_HighlightEntityIdText = null;
		_HighlightDataPaths = null;
		_FocusDataPath = null;
		NullMask = 0;
	}
}
