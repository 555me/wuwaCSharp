using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStartFlowTemplateT
{
	public IFlowTemplateModeT TemplateMode { get; set; }

	public IPosAT TargetPos { get; set; }

	public List<int> ActorIdArray { get; set; }

	public List<int> TalkerIds { get; set; }

	public byte NullMask { get; set; }

	public IStartFlowTemplateT()
	{
		TemplateMode = null;
		TargetPos = null;
		ActorIdArray = null;
		TalkerIds = null;
		NullMask = 0;
	}
}
