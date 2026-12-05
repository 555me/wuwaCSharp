using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IFlowInfo_SetValue
{
	public string ObjType;

	public List<string>? Children;

	public List<string>? Reference;

	public List<string>? WeakReference;

	public string? EdPlannedBranch;

	public List<string>? EdTextRef;

	public List<string>? _children;

	public List<string>? _reference;

	public int Id;

	public string Name;

	public int? DungeonId;

	public bool? _folded;

	public int? _selectedStateId;

	public List<int>? _selectedStateIds;

	public IVarContext? VarContext;

	public List<IStateInfo> States;

	public bool? EdIsReserved;
}
