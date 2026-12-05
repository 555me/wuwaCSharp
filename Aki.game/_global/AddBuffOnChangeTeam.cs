using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;

public class AddBuffOnChangeTeam(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private long[] BuffIds = Array.Empty<long>();

	private int[]? TeamEntityIds;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		string[] array = parameters.ExtraEffectParameters_[0].Split('#');
		BuffIds = new long[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			BuffIds[i] = long.Parse(array[i]);
		}
		List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities();
		TeamEntityIds = new int[teamEntities.Count];
		for (int j = 0; j < teamEntities.Count; j++)
		{
			TeamEntityIds[j] = teamEntities[j].Id;
		}
	}

	public override void OnCreated()
	{
		if (OwnerBuffComponent.HasBuffAuthority())
		{
			EventSystem.Instance.Add(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override void OnRemoved(bool bPremature)
	{
		IBuffComponent? ownerBuffComponent = OwnerBuffComponent;
		if (ownerBuffComponent != null && ownerBuffComponent.HasBuffAuthority())
		{
			EventSystem.Instance.Remove(EEventName.OnUpdateSceneTeam, (Action)OnChangeTeam);
		}
	}

	public override object? OnExecute(params object[] parameters)
	{
		return null;
	}

	private void OnChangeTeam()
	{
		IActiveBuff buffByHandle = OwnerBuffComponent.GetBuffByHandle(ActiveHandleId);
		if (buffByHandle == null || !buffByHandle.IsValid())
		{
			return;
		}
		List<EntityHandle> teamEntities = SceneTeamModel.Instance.GetTeamEntities();
		foreach (EntityHandle item in teamEntities)
		{
			if (TeamEntityIds == null || Array.IndexOf(TeamEntityIds, item.Id) < 0)
			{
				CharacterBuffComponent component = ((Entity)item.Entity).GetComponent<CharacterBuffComponent>();
				for (int i = 0; i < BuffIds.Length; i++)
				{
					component?.AddIterativeBuff(BuffIds[i], buffByHandle, null, isIterable: false, $"新入队角色加Buff（前置buff Id={BuffId}, handle={ActiveHandleId}）");
				}
			}
		}
		TeamEntityIds = new int[teamEntities.Count];
		for (int j = 0; j < teamEntities.Count; j++)
		{
			TeamEntityIds[j] = teamEntities[j].Id;
		}
	}
}
