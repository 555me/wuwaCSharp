using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowInfoT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public int Id { get; set; }

	public string Name { get; set; }

	public int DungeonId { get; set; }

	public bool _Folded { get; set; }

	public int _SelectedStateId { get; set; }

	public List<int> _SelectedStateIds { get; set; }

	public TVarContextUnion VarContext { get; set; }

	public List<IStateInfoT> States { get; set; }

	public byte NullMask { get; set; }

	public IFlowInfoT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Id = 0;
		Name = null;
		DungeonId = 0;
		_Folded = false;
		_SelectedStateId = 0;
		_SelectedStateIds = null;
		VarContext = null;
		States = null;
		NullMask = 0;
	}
}
