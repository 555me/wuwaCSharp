using System;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolWaitGoOutTask : SolarSchoolTaskBase
{
	protected override void OnExecute()
	{
		Log.Instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当天起始停驻：等待玩家在主界面点【外出】", default(ReadOnlySpan<(string, object)>));
	}

	public void OnPlayerEnter()
	{
		if (!IsExecuting)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 当天起始停驻点未在执行，忽略【外出】", default(ReadOnlySpan<(string, object)>));
			return;
		}
		SolarSchoolGamePlayModel.Instance.OpenMapView();
		Complete();
	}
}
