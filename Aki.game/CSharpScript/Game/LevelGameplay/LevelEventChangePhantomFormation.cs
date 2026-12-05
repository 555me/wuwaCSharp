using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelEventChangePhantomFormation : LevelEventBase
{
	public LevelEventChangePhantomFormation(int id)
		: base(id)
	{
	}

	protected override void ExecuteInGm(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		FinishExecute(value: true);
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		if (inParams == null)
		{
			FinishExecute(value: false);
			return;
		}
		SceneTeamModel instance = SceneTeamModel.Instance;
		if (instance.IsPhantomTeam && instance.IsTeamReady)
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)49, "[ChangePhantomFormation] 当前已是声骸队伍", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: true);
		}
		else
		{
			Log.Instance.Info((ELogModule)119, (ELogAuthor)49, "[ChangePhantomFormation] 开始等待队伍更新", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		}
	}

	private void OnUpdateSceneTeam()
	{
		bool isPhantomTeam = SceneTeamModel.Instance.IsPhantomTeam;
		Log.Instance.Info((ELogModule)119, (ELogAuthor)49, "[ChangePhantomFormation] 队伍更新完成", new ReadOnlySpan<(string, object)>(("isPhantom", (object)isPhantomTeam)));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		FinishExecute(isPhantomTeam);
	}
}
