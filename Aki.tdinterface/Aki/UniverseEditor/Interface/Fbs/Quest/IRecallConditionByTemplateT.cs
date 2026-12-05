using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRecallConditionByTemplateT
{
	public ERecallConditionType Type { get; set; }

	public ERecallOperation Operation { get; set; }

	public List<string> Templates { get; set; }

	public List<int> AreaIds { get; set; }

	public IRecallConditionByTemplateT()
	{
		Type = ERecallConditionType.ByEntityType;
		Operation = ERecallOperation.Include;
		Templates = null;
		AreaIds = null;
	}
}
