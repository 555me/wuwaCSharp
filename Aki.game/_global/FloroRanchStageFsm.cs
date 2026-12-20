using System;
using System.Collections.Generic;

public class FloroRanchStageFsm : FloroRanchFsmBase<EFloroRanchStageStateType, FloroRanchStateBase>
{
	protected override void InitStateInstance()
	{
		CurrentStateType = EFloroRanchStageStateType.None;
		RegisterState(EFloroRanchStageStateType.GameStart, new FloroRanchGameStartState(this));
		RegisterState(EFloroRanchStageStateType.DailyInStage, new FloroRanchDailyInStageState(this));
		RegisterState(EFloroRanchStageStateType.StageFail, new FloroRanchStageFailState(this));
		RegisterState(EFloroRanchStageStateType.StageSuccess, new FloroRanchStageSuccessState(this));
		RegisterState(EFloroRanchStageStateType.GameExit, new FloroRanchGameExitState(this));
	}

	protected override bool CheckCanChangeState(EFloroRanchStageStateType curStateType, EFloroRanchStageStateType nextStateType)
	{
		if (!FloroRanchDefine.FloroRanchStageTransitionMap.TryGetValue(curStateType, out List<EFloroRanchStageStateType> value))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("curStateType", curStateType);
			buffer[1] = ("nextStateType", nextStateType);
			instance.Error((ELogModule)249, (ELogAuthor)59, "FloroRanchStageFsm 检查状态转换失败", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		if (!value.Contains(nextStateType))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("curStateType", curStateType);
			buffer2[1] = ("nextStateType", nextStateType);
			instance2.Error((ELogModule)249, (ELogAuthor)59, "FloroRanchStageFsm 检查状态转换失败", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		return true;
	}
}
