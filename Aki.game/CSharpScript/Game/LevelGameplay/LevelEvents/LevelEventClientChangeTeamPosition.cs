using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventClientChangeTeamPosition : LevelEventBase
{
	public LevelEventClientChangeTeamPosition(int id)
		: base(id)
	{
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		ClientChangeTeamPosition val = (ClientChangeTeamPosition)(object)((inParams is ClientChangeTeamPosition) ? inParams : null);
		int roleId = val.PositionId;
		if (SceneTeamModel.Instance.IsTeamReady)
		{
			ChangeRole(roleId);
			return;
		}
		UniTaskExtensions.ContinueWith<bool>(WaitUpdateSceneTeam(), (Action<bool>)((bool r) =>
		{
			ChangeRole(roleId);
		}));
	}

	private UniTask<bool> WaitUpdateSceneTeam()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return SceneTeamModel.Instance.LoadTeamPromise?.Promise ?? UniTask.FromResult<bool>(true);
	}

	private void ChangeRole(int roleId)
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			if (RoleConfig.Instance.GetBaseRoleId(teamItem.GetConfigId) == roleId)
			{
				SceneTeamController.Instance.RequestChangeRole(teamItem.GetCreatureDataId());
				break;
			}
		}
		FinishExecute(value: true);
	}
}
