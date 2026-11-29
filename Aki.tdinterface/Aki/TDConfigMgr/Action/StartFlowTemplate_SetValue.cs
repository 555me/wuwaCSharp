using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class StartFlowTemplate_SetValue
{
	public IFlowTemplateMode TemplateMode;

	public PosA TargetPos;

	public List<int> ActorIdArray;

	public List<int>? TalkerIds;
}
