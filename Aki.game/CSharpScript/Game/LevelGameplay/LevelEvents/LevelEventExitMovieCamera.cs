using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Camera;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventExitMovieCamera : LevelEventBase
{
	public LevelEventExitMovieCamera(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (!(inParams is ExitMovieCamera))
		{
			FinishExecute(value: false);
			return;
		}
		Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent离开电影镜头", default(ReadOnlySpan<(string, object)>));
		CameraModel.Instance?.MainModel.StopMovieCamera((bool success) =>
		{
			FinishExecute(success);
			Log.Instance.Info((ELogModule)10, (ELogAuthor)58, "[电影镜头]通过LevelEvent离开电影镜头结果", new ReadOnlySpan<(string, object)>(("success", (object)success)));
		}, "关卡事件,停止电影镜头");
	}
}
