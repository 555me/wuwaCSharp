using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITraceTracing_SetValue
{
	public ESimpleGameplayType Type;

	public ETraceTracingImageType ImageResourceType;

	public ITraceTracingGridBoard BoardConfig;

	public int StepLimit;

	public List<ITraceTracingMaxStepRewardRuleItem>? MaxStepRewardRule;

	public bool? RemainUiAfterCompletion;
}
