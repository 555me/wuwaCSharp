using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class BindBuffToTeam(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private long[] BuffIds = Array.Empty<long>();

	private long[] TeamCreatureDataIds = Array.Empty<long>();

	private string AddReason = "BindBuffToTeam";

	private string RemoveReason = "BindBuffToTeam";

	private bool OnlyMyRole;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		string[] array = extraEffectParameters_[0].Split('#');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i]);
		}
		string[] array2 = extraEffectParameters_;
		OnlyMyRole = int.Parse(((array2.Length > 1) ? array2[1] : null) ?? "0") == 1;
	}

	public override void OnCreated()
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("buffId", BuffId);
		buffer[1] = ("handle", ActiveHandleId);
		buffer[2] = ("buffIds", string.Join(",", BuffIds));
		buffer[3] = ("onlyMyRole", OnlyMyRole);
		instance.Info((ELogModule)35, (ELogAuthor)103, "BindBuffToTeam OnCreated", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		AddReason = $"额外效果为进入小队角色附加buff（前置buff Id={BuffId}, handle={ActiveHandleId}）";
		RemoveReason = $"额外效果为退出小队角色移除buff（前置buff Id={BuffId}, handle={ActiveHandleId}）";
		TeamCreatureDataIds = Array.Empty<long>();
		if (SceneTeamModel.Instance.IsTeamReady)
		{
			OnChangeTeam();
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("buffId", BuffId);
		buffer[1] = ("handle", ActiveHandleId);
		buffer[2] = ("buffIds", string.Join(",", BuffIds));
		buffer[3] = ("teamCreatureDataIds", string.Join(",", TeamCreatureDataIds));
		instance.Info((ELogModule)35, (ELogAuthor)103, "BindBuffToTeam OnRemoved 清除所有绑定buff", (ReadOnlySpan<(string, object)>)buffer);
		EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		for (int i = 0; i < TeamCreatureDataIds.Length; i++)
		{
			long creatureDataId = TeamCreatureDataIds[i];
			EntityHandle? entityHandle = CreatureModel.Instance?.GetEntity(creatureDataId);
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null);
			}
			BaseBuffComponent baseBuffComponent = (BaseBuffComponent)obj;
			if (baseBuffComponent != null && baseBuffComponent.HasBuffAuthority())
			{
				for (int j = 0; j < BuffIds.Length; j++)
				{
					int stackCount = BuffController.Instance.GetBuffDefinition(BuffIds[j])?.DefaultStackCount ?? (-1);
					baseBuffComponent.RemoveBuff(BuffIds[j], stackCount, RemoveReason, PendingBuff?.MessageId);
				}
			}
		}
		TeamCreatureDataIds = Array.Empty<long>();
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	private void OnChangeTeam()
	{
		if (PendingBuff != null)
		{
			List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities(OnlyMyRole);
			long[] array = new long[teamEntities.Count];
			for (int i = 0; i < teamEntities.Count; i++)
			{
				array[i] = teamEntities[i].CreatureDataId;
			}
			AddNewMembers(teamEntities);
			RemoveOldMembers(array);
			TeamCreatureDataIds = array;
		}
	}

	private void AddNewMembers(List<EntityHandle> handles)
	{
		for (int i = 0; i < handles.Count; i++)
		{
			EntityHandle entityHandle = handles[i];
			WorldEntity? entity = entityHandle.Entity;
			BaseBuffComponent baseBuffComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null);
			bool flag = baseBuffComponent?.HasBuffAuthority() ?? false;
			bool flag2 = Array.IndexOf(TeamCreatureDataIds, entityHandle.CreatureDataId) < 0;
			if ((baseBuffComponent != null) & flag & flag2)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("targetCreatureDataId", entityHandle.CreatureDataId);
				buffer[1] = ("buffIds", string.Join(",", BuffIds));
				instance.Info((ELogModule)35, (ELogAuthor)103, "BindBuffToTeam 新入队角色添加buff", (ReadOnlySpan<(string, object)>)buffer);
				for (int j = 0; j < BuffIds.Length; j++)
				{
					baseBuffComponent.AddIterativeBuff(BuffIds[j], PendingBuff, null, isIterable: false, AddReason);
				}
			}
		}
	}

	private void RemoveOldMembers(long[] newCreatureDataIds)
	{
		for (int i = 0; i < TeamCreatureDataIds.Length; i++)
		{
			long num = TeamCreatureDataIds[i];
			if (Array.IndexOf(newCreatureDataIds, num) >= 0)
			{
				continue;
			}
			EntityHandle? entityHandle = CreatureModel.Instance?.GetEntity(num);
			object obj;
			if (entityHandle == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseBuffComponent>() : null);
			}
			BaseBuffComponent baseBuffComponent = (BaseBuffComponent)obj;
			bool flag = baseBuffComponent?.HasBuffAuthority() ?? false;
			if ((baseBuffComponent != null) & flag)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("targetCreatureDataId", num);
				buffer[1] = ("buffIds", string.Join(",", BuffIds));
				instance.Info((ELogModule)35, (ELogAuthor)103, "BindBuffToTeam 出队角色移除buff", (ReadOnlySpan<(string, object)>)buffer);
				for (int j = 0; j < BuffIds.Length; j++)
				{
					int stackCount = BuffController.Instance.GetBuffDefinition(BuffIds[j])?.DefaultStackCount ?? (-1);
					baseBuffComponent.RemoveBuff(BuffIds[j], stackCount, RemoveReason, PendingBuff.MessageId);
				}
			}
		}
	}

	public override string GetDebugEffectString()
	{
		string text = (OnlyMyRole ? "小队" : "全队");
		return "为" + text + "绑定buff" + string.Join("、", BuffIds);
	}
}
