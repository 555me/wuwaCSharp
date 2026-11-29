using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallConditionByEntityTypeT
{
	public ERecallConditionType Type { get; set; }

	public ERecallOperation Operation { get; set; }

	public List<string> EntityTypes { get; set; }

	public List<int> AreaIds { get; set; }

	public IRecallConditionByEntityTypeT()
	{
		Type = ERecallConditionType.ByEntityType;
		Operation = ERecallOperation.Include;
		EntityTypes = null;
		AreaIds = null;
	}
}
