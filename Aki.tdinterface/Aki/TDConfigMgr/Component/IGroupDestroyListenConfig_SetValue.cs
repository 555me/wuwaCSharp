using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IGroupDestroyListenConfig_SetValue
{
	public ETemplateEntityGroupType GroupType;

	public List<ActionInfo> OnTriggerActions;

	public IChangeTemplateInstanceStateConfig? ChangeInstanceStateConfig;
}
