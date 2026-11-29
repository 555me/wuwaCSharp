using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowEnableHookMark : LevelFlowActionBase
{
	private bool IsEnable;

	public LevelFlowEnableHookMark Init(bool isEnable)
	{
		IsEnable = isEnable;
		return this;
	}

	protected override void OnExecute()
	{
		EventSystem.Instance.Emit(EEventName.EnableGrapplingHookMark, IsEnable);
		FinishExecute(isSuccess: true);
	}
}
