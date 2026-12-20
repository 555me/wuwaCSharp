using System;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.ComboTimeline;

public class ComboTimelineRoleSwitcher
{
	private class RoleWatch
	{
		public int TargetRoleId;

		public long TargetCreatureDataId;

		public bool IsLost;

		public RoleWatch(int targetRoleId, long targetCreatureDataId)
		{
			TargetRoleId = targetRoleId;
			TargetCreatureDataId = targetCreatureDataId;
		}
	}

	private RoleWatch? CurrentWatch;

	public bool IsLost => CurrentWatch?.IsLost ?? false;

	public bool SwitchTo(int targetRoleId)
	{
		int currentRoleId = GetCurrentRoleId();
		long num = ComboTimelineRoleResolver.FindTeamItem(targetRoleId)?.GetCreatureDataId() ?? 0;
		if (num <= 0)
		{
			Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 切主控失败:编队里找不到目标角色", new ReadOnlySpan<(string, object)>(("RoleId", (object)targetRoleId)));
			return false;
		}
		if (ComboTimelineRoleResolver.IsTargetEntity((Entity?)(object)SceneTeamModel.Instance.GetCurrentEntity?.Entity, num))
		{
			BeginWatch(targetRoleId, num);
			return true;
		}
		SceneTeamController.Instance.RequestChangeRole(num, new RequestChangeRoleParams
		{
			CanUseGoBattleSkill = false
		});
		int currentRoleId2 = GetCurrentRoleId();
		if (!ComboTimelineRoleResolver.IsTargetEntity((Entity?)(object)SceneTeamModel.Instance.GetCurrentEntity?.Entity, num))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("目标RoleId", targetRoleId);
			buffer[1] = ("当前RoleId", currentRoleId2);
			instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 切主控失败:请求后主控仍非目标角色", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		BeginWatch(targetRoleId, num);
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("RoleId", targetRoleId);
		buffer2[1] = ("原RoleId", currentRoleId);
		instance2.Info((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 已切主控到回退点角色", (ReadOnlySpan<(string, object)>)buffer2);
		return true;
	}

	public void StopWatch()
	{
		if (CurrentWatch != null)
		{
			CurrentWatch = null;
			EventSystem.Instance.Remove<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}
	}

	private void BeginWatch(int targetRoleId, long targetCreatureDataId)
	{
		if (CurrentWatch != null)
		{
			CurrentWatch.TargetRoleId = targetRoleId;
			CurrentWatch.TargetCreatureDataId = targetCreatureDataId;
			CurrentWatch.IsLost = false;
		}
		else
		{
			CurrentWatch = new RoleWatch(targetRoleId, targetCreatureDataId);
			EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		}
	}

	private void OnChangeRole(EntityHandle newEntity, EntityHandle? oldEntity)
	{
		RoleWatch currentWatch = CurrentWatch;
		if (currentWatch != null)
		{
			int? num;
			if (newEntity == null)
			{
				num = null;
			}
			else
			{
				WorldEntity? entity = newEntity.Entity;
				num = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetRoleId());
			}
			int? num2 = num;
			int valueOrDefault = num2.GetValueOrDefault();
			if (!ComboTimelineRoleResolver.IsTargetEntity((Entity?)(object)newEntity?.Entity, currentWatch.TargetCreatureDataId))
			{
				currentWatch.IsLost = true;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("回退点RoleId", currentWatch.TargetRoleId);
				buffer[1] = ("当前RoleId", valueOrDefault);
				instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline] 主控被切离回退点角色,现场已不一致", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private static int GetCurrentRoleId()
	{
		SceneTeamModel instance = SceneTeamModel.Instance;
		int? num;
		if (instance == null)
		{
			num = null;
		}
		else
		{
			EntityHandle? getCurrentEntity = instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				num = null;
			}
			else
			{
				WorldEntity? entity = getCurrentEntity.Entity;
				num = ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<CreatureDataComponent>()?.GetRoleId());
			}
		}
		int? num2 = num;
		return num2.GetValueOrDefault();
	}
}
