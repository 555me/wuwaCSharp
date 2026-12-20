using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Plot;

public class PlotAiRoleHider
{
	private HashSet<int> HiddenEntityIds = new HashSet<int>();

	private bool IsHiding;

	public void Hide(string reason)
	{
		if (!IsHiding)
		{
			IsHiding = true;
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
			Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[剧情隐藏助战角色] 进入隐藏态", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
		}
		HideAllAiRole(reason);
	}

	public void Restore(string reason)
	{
		if (!IsHiding)
		{
			return;
		}
		IsHiding = false;
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnBeforeChangeRole, OnBeforeChangeRole);
		EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnUpdateSceneTeam);
		foreach (int hiddenEntityId in HiddenEntityIds)
		{
			Entity val = EntitySystem.Instance.Get(hiddenEntityId);
			if (val != null)
			{
				val.EnableByKey((EEntityDisableKey)11, true);
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("reason", reason);
		buffer[1] = ("count", HiddenEntityIds.Count);
		instance.Info((ELogModule)115, (ELogAuthor)75, "[剧情隐藏助战角色] 恢复", (ReadOnlySpan<(string, object)>)buffer);
		HiddenEntityIds.Clear();
	}

	private void HideAllAiRole(string reason)
	{
		int? num = SceneTeamModel.Instance.GetCurrentEntity?.Id;
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems(onlyMyRole: true))
		{
			if (teamItem.IsControl())
			{
				continue;
			}
			WorldEntity worldEntity = teamItem.EntityHandle?.Entity;
			if (worldEntity != null && ((ObjectBase)worldEntity).Id != num && !HiddenEntityIds.Contains(((ObjectBase)worldEntity).Id))
			{
				RoleTeamComponent component = ((Entity)worldEntity).GetComponent<RoleTeamComponent>();
				if (component != null && component.GetTeamState() == ETeamState.OnStageWithAi)
				{
					((Entity)worldEntity).GetComponent<CharacterSkillComponent>()?.StopAllSkills("PlotAiRoleHider.Hide");
					((Entity)worldEntity).DisableByKey((EEntityDisableKey)11, true);
					HiddenEntityIds.Add(((ObjectBase)worldEntity).Id);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("reason", reason);
					buffer[1] = ("entityId", ((ObjectBase)worldEntity).Id);
					buffer[2] = ("creatureDataId", teamItem.GetCreatureDataId());
					instance.Info((ELogModule)115, (ELogAuthor)75, "[剧情隐藏助战角色] 隐藏", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	private void OnBeforeChangeRole(EntityHandle newEntity, EntityHandle? lastEntity)
	{
		if (HiddenEntityIds.Remove(newEntity.Id))
		{
			WorldEntity? entity = newEntity.Entity;
			if (entity != null)
			{
				((Entity)entity).EnableByKey((EEntityDisableKey)11, true);
			}
			Log.Instance.Info((ELogModule)115, (ELogAuthor)75, "[剧情隐藏助战角色] 切换到被隐藏角色，解除隐藏", new ReadOnlySpan<(string, object)>(("entityId", (object)newEntity.Id)));
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? lastEntity)
	{
		HideAllAiRole("OnChangeRole");
	}

	private void OnUpdateSceneTeam()
	{
		HideAllAiRole("OnUpdateSceneTeam");
	}
}
