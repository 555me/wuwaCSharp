using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.LevelGamePlay;

public class LevelEventRestorePhantomFormation : LevelEventBase
{
	public LevelEventRestorePhantomFormation(int id)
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
		if (!instance.IsPhantomTeam && instance.IsTeamReady)
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)49, "[RestorePhantomFormation] 当前已是角色队伍", default(ReadOnlySpan<(string, object)>));
			FinishExecute(value: true);
		}
		else
		{
			Log.Instance.Info((ELogModule)122, (ELogAuthor)49, "[RestorePhantomFormation] 开始等待队伍更新", default(ReadOnlySpan<(string, object)>));
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		}
	}

	private void OnUpdateSceneTeam()
	{
		bool flag = !SceneTeamModel.Instance.IsPhantomTeam;
		Log.Instance.Info((ELogModule)122, (ELogAuthor)49, "[RestorePhantomFormation] 队伍更新完成", new ReadOnlySpan<(string, object)>(("isRole", (object)flag)));
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		FinishExecute(flag);
	}
}
