using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class IStateInfo_SetValue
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

	public bool? _folded;

	public List<ActionInfo> Actions;

	public bool? KeepBgm;

	public bool? OnlyPlayOnce;

	public bool? KeepInVehicle;

	public bool? AllowMultiReference;

	public bool? IgnoreInPlotHandBook;

	public bool? DontInterruptMatch;

	public bool? IsPreloadFlow;

	public bool? IsClientFlow;

	public bool? _showImport;

	public PosA? PlotPos;

	public IStateProgramSpecialProcessChangeTeamOptimization? ProgramSpecialProcess;

	public bool? UseConditionalText;

	public List<int>? _SelectedIndexes;

	public string? EdPlotNode;

	public bool? EdPlotHandleJump;

	public string? EdPlotFileId;

	public int? EdNextPlotKeyId;
}
