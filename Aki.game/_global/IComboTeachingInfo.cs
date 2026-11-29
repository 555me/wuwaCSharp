using System.Collections.Generic;
using Aki.Config;

public interface IComboTeachingInfo
{
	int Index { get; set; }

	ComboTeaching Config { get; set; }

	float HoldTotalTime { get; set; }

	float SuccessDelay { get; set; }

	TimerHandle? SuccessHandle { get; set; }

	BaseCheckCondition SuccessCondition { get; set; }

	List<BaseCheckCondition> FailUpdateCondition { get; set; }

	float FailDelay { get; set; }

	TimerHandle? FailHandle { get; set; }

	List<BaseCheckCondition> FailEventCondition { get; set; }

	bool IsEmit { get; set; }

	bool IsHoldAction { get; set; }

	bool IsShowTag { get; set; }

	string ActionInfo { get; set; }

	int? DisplaySkillId { get; set; }

	int BackgroundNodeCount { get; set; }

	bool NeedTickSummon { get; set; }
}
