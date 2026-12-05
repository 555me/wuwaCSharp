using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallConditionByGroupT
{
	public ERecallConditionType Type { get; set; }

	public ERecallOperation Operation { get; set; }

	public List<int> GroupIds { get; set; }

	public IRecallConditionByGroupT()
	{
		Type = ERecallConditionType.ByEntityType;
		Operation = ERecallOperation.Include;
		GroupIds = null;
	}
}
