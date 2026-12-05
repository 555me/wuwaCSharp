using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStateInfoT
{
	public string ObjType { get; set; }

	public List<string> Children { get; set; }

	public List<string> Reference { get; set; }

	public List<string> WeakReference { get; set; }

	public int Id { get; set; }

	public string Name { get; set; }

	public bool _Folded { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public bool KeepBgm { get; set; }

	public bool OnlyPlayOnce { get; set; }

	public bool KeepInVehicle { get; set; }

	public bool AllowMultiReference { get; set; }

	public bool IgnoreInPlotHandBook { get; set; }

	public bool DontInterruptMatch { get; set; }

	public bool IsPreloadFlow { get; set; }

	public bool IsClientFlow { get; set; }

	public bool _ShowImport { get; set; }

	public IPosAT PlotPos { get; set; }

	public IStateProgramSpecialProcessChangeTeamOptimizationT ProgramSpecialProcess { get; set; }

	public bool UseConditionalText { get; set; }

	public List<int> _SelectedIndexes { get; set; }

	public ushort NullMask { get; set; }

	public IStateInfoT()
	{
		ObjType = null;
		Children = null;
		Reference = null;
		WeakReference = null;
		Id = 0;
		Name = null;
		_Folded = false;
		Actions = null;
		KeepBgm = false;
		OnlyPlayOnce = false;
		KeepInVehicle = false;
		AllowMultiReference = false;
		IgnoreInPlotHandBook = false;
		DontInterruptMatch = false;
		IsPreloadFlow = false;
		IsClientFlow = false;
		_ShowImport = false;
		PlotPos = null;
		ProgramSpecialProcess = null;
		UseConditionalText = false;
		_SelectedIndexes = null;
		NullMask = 0;
	}
}
