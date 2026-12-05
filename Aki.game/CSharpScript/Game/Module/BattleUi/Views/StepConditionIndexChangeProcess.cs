namespace CSharpScript.Game.Module.BattleUi.Views;

public class StepConditionIndexChangeProcess(EMissionItemView viewId, int stepId, int? curConditionTextIndex) : TPendingProcess
{
	public readonly EMissionItemView ViewId = viewId;

	public readonly int StepId = stepId;

	public readonly int? CurConditionTextIndex = curConditionTextIndex;

	public override EMissionProcessType ProcessType => EMissionProcessType.StepConditionIndexChange;

	public override bool IsSkipAnim => false;
}
