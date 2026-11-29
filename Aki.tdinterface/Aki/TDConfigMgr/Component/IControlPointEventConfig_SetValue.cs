using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IControlPointEventConfig_SetValue
{
	public int Index;

	public List<ActionInfo>? LeftInEventActions;

	public List<ActionInfo>? LeftOutEventActions;

	public List<ActionInfo>? RightInEventActions;

	public List<ActionInfo>? RightOutEventActions;
}
