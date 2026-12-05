using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ILifePoint_SetValue
{
	public ESimpleGameplayType Type;

	public ILifePointColorBoard ColorBoard;

	public int StepLimit;

	public string TidDesc;

	public List<ILifePointMaxStepRewardRuleItem>? MaxStepRewardRule;

	public bool? CloseUiAfterCompletion;

	public string? EdTidDesc;
}
