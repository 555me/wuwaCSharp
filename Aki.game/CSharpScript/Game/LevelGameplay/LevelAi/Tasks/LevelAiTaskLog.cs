using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.LevelAi.Tasks;

public class LevelAiTaskLog : LevelAiTask
{
	protected override ELevelAiNodeResult ExecuteTask()
	{
		ActionParams? val = Params;
		Log val2 = (Log)(object)((val is Log) ? val : null);
		if (val2 == null)
		{
			return ELevelAiNodeResult.Succeeded;
		}
		switch (val2.Level)
		{
		case "Warn":
			Log.Instance.Warn((ELogModule)96, (ELogAuthor)30, val2.Content, default(ReadOnlySpan<(string, object)>));
			break;
		case "Info":
			Log.Instance.Info((ELogModule)96, (ELogAuthor)30, val2.Content, default(ReadOnlySpan<(string, object)>));
			break;
		case "Error":
			Log.Instance.Error((ELogModule)96, (ELogAuthor)30, val2.Content, default(ReadOnlySpan<(string, object)>));
			break;
		}
		return ELevelAiNodeResult.Succeeded;
	}
}
