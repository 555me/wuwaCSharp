using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IHitLogicActionByHitType_SetValue
{
	public EHitLogicType Type;

	public List<IActionByHitTypeConfig> Configs;
}
