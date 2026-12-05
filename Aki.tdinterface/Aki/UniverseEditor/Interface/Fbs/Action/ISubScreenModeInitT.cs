using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISubScreenModeInitT
{
	public ESubScreenOperationType Type { get; set; }

	public List<TSubScreenInitDataUnion> InitConfigs { get; set; }

	public ISubScreenModeInitT()
	{
		Type = ESubScreenOperationType.Init;
		InitConfigs = null;
	}
}
