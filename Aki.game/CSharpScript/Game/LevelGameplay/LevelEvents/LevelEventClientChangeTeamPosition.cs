using System;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventClientChangeTeamPosition(int id) : LevelEventBase(id)
{
	[StaticVariableRuleIgnore]
	private static readonly int MECHA_PLACEMENT_ID = -100;

	[StaticVariableRuleIgnore]
	private static readonly int MECHA_DRIVER_PLACEMENT_ID = -101;

	[StaticVariableRuleIgnore]
	private static readonly int USE_MECHA_SKILL_ID = 800072;

	private bool WaitingTeleportBlockSkill;

	private bool UseSkillResult = true;

	private int SkillFailTimes;

	private bool IsWaitingSkillEnd;

	private TimerHandle? WaitRetryTimer;

	private void ResetState()
	{
		SkillFailTimes = 0;
		UseSkillResult = true;
		IsWaitingSkillEnd = false;
		if (EventSystem.Instance.Has(EEventName.TeleportBlockSkillStateChange, OnTeleportBlockSkillStateChange))
		{
			EventSystem.Instance.Remove(EEventName.TeleportBlockSkillStateChange, (Action)OnTeleportBlockSkillStateChange);
		}
		WaitingTeleportBlockSkill = false;
		StopWaitRetryTimer();
	}

	public override void ExecuteNew(ActionParams inParams, GeneralContext context, int? actionId = null)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		ResetState();
		ClientChangeTeamPosition val = (ClientChangeTeamPosition)(object)((inParams is ClientChangeTeamPosition) ? inParams : null);
		if (val == null)
		{
			FinishExecute(value: false);
			return;
		}
		int roleId = val.PositionId;
		Log.Instance.Info((ELogModule)43, (ELogAuthor)114, "[LevelEventClientChangeTeamPosition] 开始", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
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
		SceneTeamItem getCurrentTeamItem = SceneTeamModel.Instance.GetCurrentTeamItem;
		bool flag = getCurrentTeamItem?.IsMecha() ?? false;
		if (roleId == MECHA_DRIVER_PLACEMENT_ID)
		{
			if (flag)
			{
				ProcessChangeMecha(getCurrentTeamItem?.EntityHandle);
			}
			else
			{
				FinishExecute(value: true);
			}
			return;
		}
		if (roleId == MECHA_PLACEMENT_ID)
		{
			if (!flag)
			{
				ProcessChangeMecha(getCurrentTeamItem?.EntityHandle);
			}
			else
			{
				FinishExecute(value: true);
			}
			return;
		}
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

	private void ProcessChangeMecha(EntityHandle? current)
	{
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		if (TeleportModel.Instance.IsSkillBlocked)
		{
			if (!WaitingTeleportBlockSkill)
			{
				WaitingTeleportBlockSkill = true;
				EventSystem.Instance.Add(EEventName.TeleportBlockSkillStateChange, (Action)OnTeleportBlockSkillStateChange);
			}
			return;
		}
		if (current == null || !current.Valid)
		{
			FinishExecute(value: true);
			return;
		}
		WorldEntity? entity = current.Entity;
		CharacterSkillComponent characterSkillComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterSkillComponent>() : null);
		if (characterSkillComponent == null)
		{
			FinishExecute(value: true);
			return;
		}
		EventSystem.Instance.AddWithTarget<int, int>(current.Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
		IsWaitingSkillEnd = true;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(characterSkillComponent.BeginSkillAsync(USE_MECHA_SKILL_ID), (Action<bool>)((bool result) =>
		{
			UseSkillResult = result;
			if (!result)
			{
				SkillFailTimes++;
				IsWaitingSkillEnd = false;
				EventSystem.Instance.RemoveWithTarget<int, int>(current.Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
				if (SkillFailTimes > 10)
				{
					FinishExecute(value: true);
				}
				else
				{
					StartWaitRetryTimer();
				}
			}
		})));
	}

	private void OnCharSkillEnd(int entityId, int skillId)
	{
		if (skillId == USE_MECHA_SKILL_ID)
		{
			IsWaitingSkillEnd = false;
			EntityHandle entityById = CreatureModel.Instance.GetEntityById(entityId);
			if (entityById != null && entityById.Valid)
			{
				EventSystem.Instance.RemoveWithTarget<int, int>(entityById.Entity, EEventName.OnSkillEnd, OnCharSkillEnd);
			}
			FinishExecute(value: true);
		}
	}

	private void OnTeleportBlockSkillStateChange()
	{
		if (!IsWaitingSkillEnd && WaitingTeleportBlockSkill && !TeleportModel.Instance.IsSkillBlocked)
		{
			EventSystem.Instance.Remove(EEventName.TeleportBlockSkillStateChange, (Action)OnTeleportBlockSkillStateChange);
			WaitingTeleportBlockSkill = false;
			ProcessChangeMecha(SceneTeamModel.Instance.GetCurrentTeamItem?.EntityHandle);
		}
	}

	private void StartWaitRetryTimer()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		if (WaitRetryTimer != null)
		{
			return;
		}
		WaitRetryTimer = TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			StopWaitRetryTimer();
			if (!IsWaitingSkillEnd && !WaitingTeleportBlockSkill && !UseSkillResult)
			{
				ProcessChangeMecha(SceneTeamModel.Instance.GetCurrentTeamItem?.EntityHandle);
			}
		}), 200f, (Stat)null, "LevelEventClientChangeTeamPosition wait retry skill", true, 1f);
	}

	private void StopWaitRetryTimer()
	{
		TimerHandle? waitRetryTimer = WaitRetryTimer;
		if (waitRetryTimer != null)
		{
			waitRetryTimer.Remove();
		}
		WaitRetryTimer = null;
	}

	protected override void OnFinish()
	{
		ResetState();
	}
}
