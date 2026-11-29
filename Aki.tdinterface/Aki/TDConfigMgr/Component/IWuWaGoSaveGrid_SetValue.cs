using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoSaveGrid_SetValue
{
	public EWuWaGoEntityType Type;

	public IWuWaGoGridLinkData LinkData;

	public List<IWuWaGoHintStepBase>? HintSteps;
}
