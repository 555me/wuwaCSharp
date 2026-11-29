using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Ui;

public class FormationEventBridge
{
	private static void OnWorldDoneAndCloseLoading()
	{
		FormationController.Instance.PreloadFormationUi();
	}

	private static void OnLoadingNetDataDone()
	{
		FormationNetHandler.GetFormationDataRequest();
	}

	private static void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		int? num = SceneTeamModel.Instance.GetCurrentTeamItem?.GetConfigId;
		if (num.HasValue && num != 0)
		{
			FormationModel.Instance.CurrentFormationData?.SetCurrentRole(num.Value);
		}
	}

	private static void OnCloseView(EUiViewName viewName, int viewId)
	{
		FormationNetHandler.FlushCachedNotify(viewName);
	}

	private static void OnPrewarFormationChanged()
	{
		BattleTeamModel.Instance.RefreshAllMultiRoleData();
	}

	private static void OnPrewarReadyChanged(int playerId, bool ready)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("{PlayerId}", playerId);
		buffer[1] = ("{IsReady}", ready);
		instance.Info((ELogModule)45, (ELogAuthor)108, "[BattleTeam]玩家{PlayerId} 返回准备游戏,是否准备:{IsReady}", (ReadOnlySpan<(string, object)>)buffer);
		BattleTeamModel.Instance.SetPlayerReady(playerId, ready);
	}

	private static void OnDissolvePrewar()
	{
		FormationController.Instance.CloseBattleTeamView();
	}

	private static void OnRoleLevelUp(int configId, int exp, int level)
	{
		UpdateSelfRoleSlot(configId, (BattleRoleData roleData) =>
		{
			roleData.Level = level;
		});
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.LevelUp);
	}

	private static void OnRoleSkinChanged(int configId)
	{
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(configId);
		if (roleDataById != null)
		{
			int newSkinId = roleDataById.GetRoleSkinId();
			UpdateSelfRoleSlot(configId, (BattleRoleData roleData) =>
			{
				roleData.SkinId = newSkinId;
			});
			EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.SkinChange);
		}
	}

	public static void RegisterAll()
	{
		EventSystem.Instance.Add(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add(EEventName.PrewarFormationChanged, (Action)OnPrewarFormationChanged);
		EventSystem.Instance.Add(EEventName.PrewarReadyChanged, (Delegate)new Action<int, bool>(OnPrewarReadyChanged));
		EventSystem.Instance.Add(EEventName.DissolvePrewar, (Action)OnDissolvePrewar);
		EventSystem.Instance.Add(EEventName.RoleLevelUp, (Delegate)new Action<int, int, int>(OnRoleLevelUp));
		EventSystem.Instance.Add(EEventName.OnRoleSkinChange, (Delegate)new Action<int>(OnRoleSkinChanged));
	}

	public static void UnregisterAll()
	{
		EventSystem.Instance.Remove(EEventName.WorldDoneAndCloseLoading, (Action)OnWorldDoneAndCloseLoading);
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnLoadingNetDataDone);
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
		EventSystem.Instance.Remove(EEventName.PrewarFormationChanged, (Action)OnPrewarFormationChanged);
		EventSystem.Instance.Remove(EEventName.PrewarReadyChanged, (Delegate)new Action<int, bool>(OnPrewarReadyChanged));
		EventSystem.Instance.Remove(EEventName.DissolvePrewar, (Action)OnDissolvePrewar);
		EventSystem.Instance.Remove(EEventName.RoleLevelUp, (Delegate)new Action<int, int, int>(OnRoleLevelUp));
		EventSystem.Instance.Remove(EEventName.OnRoleSkinChange, (Delegate)new Action<int>(OnRoleSkinChanged));
	}

	private static void UpdateSelfRoleSlot(int configId, Action<BattleRoleData> mutator)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		bool flag = false;
		foreach (BattleRoleSlotData allSlot in instance.GetAllSlots())
		{
			BattleRoleData roleData = allSlot.RoleData;
			if (roleData != null && roleData.IsSelf && roleData.ConfigId == configId)
			{
				mutator(roleData);
				flag = true;
			}
		}
		if (flag && instance.Context.IsMultiInstanceDungeon)
		{
			InstanceDungeonEntranceController.Instance.MatchChangeRoleRequest(instance.OwnRoleConfigIdList.Item1);
		}
	}
}
