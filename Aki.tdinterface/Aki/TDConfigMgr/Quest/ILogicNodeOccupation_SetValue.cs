using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class ILogicNodeOccupation_SetValue
{
	public List<string> Occupations;

	public string TidDesc;

	public List<ActionInfo>? ExitActions;

	public List<ActionInfo>? ReenterActions;

	public List<int>? BanInteractEntities;

	public bool? ReclaimOccupationWhenEnter;

	public string? EdTidDesc;
}
