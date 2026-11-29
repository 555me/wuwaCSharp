using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ChangeFlowTemplate_SetValue
{
	public IFlowTemplateMode TemplateMode;

	public PosA? TargetPos;

	public List<int>? ActorIdArray;

	public List<int>? TalkerIds;
}
