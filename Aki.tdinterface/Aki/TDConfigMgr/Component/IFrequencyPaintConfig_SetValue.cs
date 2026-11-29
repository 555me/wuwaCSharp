using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IFrequencyPaintConfig_SetValue
{
	public string EntityState;

	public IFrequencyPaintLineBase LineType;

	public List<ActionInfo> SuccessActions;
}
