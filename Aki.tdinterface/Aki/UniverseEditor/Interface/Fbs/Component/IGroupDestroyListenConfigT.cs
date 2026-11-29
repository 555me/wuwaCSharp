using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupDestroyListenConfigT
{
	public ETemplateEntityGroupType GroupType { get; set; }

	public List<IActionInfoT> OnTriggerActions { get; set; }

	public IChangeTemplateInstanceStateConfigT ChangeInstanceStateConfig { get; set; }

	public IGroupDestroyListenConfigT()
	{
		GroupType = ETemplateEntityGroupType.None;
		OnTriggerActions = null;
		ChangeInstanceStateConfig = null;
	}
}
