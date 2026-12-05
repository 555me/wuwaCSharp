using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ChildQuestNodeStatus
{
	[OriginalName("CQNS_NotActive")]
	CqnsNotActive,
	[OriginalName("CQNS_Enter")]
	CqnsEnter,
	[OriginalName("CQNS_EnterAction")]
	CqnsEnterAction,
	[OriginalName("CQNS_Progress")]
	CqnsProgress,
	[OriginalName("CQNS_Finished")]
	CqnsFinished,
	[OriginalName("CQNS_FinishAction")]
	CqnsFinishAction,
	[OriginalName("CQNS_Fail")]
	CqnsFail
}
