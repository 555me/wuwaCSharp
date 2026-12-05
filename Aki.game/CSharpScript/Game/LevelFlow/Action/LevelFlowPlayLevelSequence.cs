using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelFlow.Action;

public class LevelFlowPlayLevelSequence : LevelFlowActionBase
{
	private PlayLevelSequence? Params;

	public LevelFlowPlayLevelSequence Init(PlayLevelSequence params_)
	{
		Params = params_;
		return this;
	}

	protected override void OnExecute()
	{
		if (Params == null)
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "参数类型错误", default(ReadOnlySpan<(string, object)>));
			FinishExecute(isSuccess: false);
			return;
		}
		if (string.IsNullOrEmpty(Params.LevelSequencePath))
		{
			Log.Instance.Error((ELogModule)275, (ELogAuthor)59, "LevelSequence路径为空", new ReadOnlySpan<(string, object)>(("Context", (object)null)));
			FinishExecute(isSuccess: false);
		}
		LevelFlowResourceManager.HandleSequence(Params);
		FinishExecute(isSuccess: true);
	}

	protected override void LogExecuteInfo()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("ActionId", ActionId);
		buffer[1] = ("ActionName", GetType().Name);
		ref(string, object) reference = ref buffer[2];
		PlayLevelSequence? val = Params;
		reference = ("LevelSequencePath", (val != null) ? val.LevelSequencePath : null);
		ref(string, object) reference2 = ref buffer[3];
		PlayLevelSequence? val2 = Params;
		reference2 = ("Mark", (val2 != null) ? val2.Mark : null);
		instance.Info((ELogModule)275, (ELogAuthor)59, "执行行为", (ReadOnlySpan<(string, object)>)buffer);
	}
}
