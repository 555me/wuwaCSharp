using System;
using CSharpScript.Game.Common.Event;

public class PlayerGameplayCueComponent : BaseGameplayCueComponent
{
	protected int PlayerId;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public override bool NeedAfterTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		PlayerId = ((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>()?.GetPlayerId() ?? 0;
		return true;
	}

	protected override bool OnStart()
	{
		base.OnStart();
		EventSystem.Instance.Add<EntityHandle, EntityHandle>(EEventName.OnChangeRole, OnChangeRole);
		return true;
	}

	protected override bool OnEnd()
	{
		base.OnEnd();
		EventSystem.Instance.Remove(EEventName.OnChangeRole, (Delegate)new Action<EntityHandle, EntityHandle>(OnChangeRole));
		return true;
	}

	protected override void OnTick(float delta)
	{
		float delta2 = delta * (float)TimeUtil.Instance.Millisecond;
		foreach (GameplayCueBase item in GetAllCurrentCueRef())
		{
			if (item.IsActorValid())
			{
				item.Tick(delta2);
			}
		}
	}

	protected override void OnAfterTick(float delta)
	{
		float delta2 = delta * (float)TimeUtil.Instance.Millisecond;
		foreach (GameplayCueBase item in GetAllCurrentCueRef())
		{
			if (item.IsActorValid())
			{
				item.AfterTick(delta2);
			}
		}
	}

	protected override EntityHandle? GetEntityHandle()
	{
		long? num = SceneTeamModel.Instance.GetTeamPlayerData(PlayerId)?.GetCurrentGroup()?.GetCurrentRole()?.CreatureDataId;
		return CreatureModel.Instance.GetEntity(num.GetValueOrDefault());
	}

	private void OnChangeRole(EntityHandle newEntityHandle, EntityHandle? oldEntityHandle)
	{
		foreach (GameplayCueBase item in GetAllCurrentCueRef())
		{
			if (item.EntityHandle != newEntityHandle)
			{
				item.OnChangeRole(newEntityHandle);
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerGameplayCueComponent playerGameplayCueComponent = (PlayerGameplayCueComponent)(object)componentTemplate;
		PlayerId = playerGameplayCueComponent.PlayerId;
		return true;
	}
}
