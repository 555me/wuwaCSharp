using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class MechaPerformComponent : EntityComponent
{
	private long? CurrentDriver;

	private int? CurrentDriverRoleId;

	private long? LastDriver;

	public override bool NeedActivateInternal => true;

	protected override void OnActivate()
	{
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		component.ComponentDataMap.TryGetValue("MechaComponentPb", out EntityComponentPb value);
		if (value != null && value.MechaComponentPb != null)
		{
			SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(value.MechaComponentPb.Driver, new GetTeamItemOptions
			{
				ParamType = ETeamParamType.ConfigId,
				OwnerPlayerId = component.GetPlayerId()
			});
			if (teamItem != null)
			{
				SetDriver(teamItem.GetCreatureDataId());
			}
		}
	}

	public void SetDriver(long creatureDataId, bool clearIfNotExist = false)
	{
		if (creatureDataId == CurrentDriver)
		{
			return;
		}
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		foreach (SceneTeamItem item in SceneTeamModel.Instance.GetTeamItemsByPlayer(component.GetPlayerId()))
		{
			if (item.GetCreatureDataId() == creatureDataId)
			{
				LastDriver = CurrentDriver;
				CurrentDriver = item.GetCreatureDataId();
				CurrentDriverRoleId = item.GetConfigId;
				EventSystem.Instance.Emit(EEventName.OnMechaChangeDriver, component.GetCreatureDataId(), CurrentDriver, LastDriver);
				return;
			}
		}
		if (clearIfNotExist)
		{
			ClearDriver();
		}
	}

	public void ClearDriver(bool clearLast = false)
	{
		if (clearLast)
		{
			LastDriver = null;
		}
		else
		{
			LastDriver = CurrentDriver;
		}
		CurrentDriver = null;
		CurrentDriverRoleId = null;
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		EventSystem.Instance.Emit(EEventName.OnMechaChangeDriver, component.GetCreatureDataId(), CurrentDriver, LastDriver);
	}

	public long? GetDriver()
	{
		return CurrentDriver;
	}

	public int? GetDriverRoleId()
	{
		return CurrentDriverRoleId;
	}

	public long? GetLastDriver()
	{
		return LastDriver;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		MechaPerformComponent mechaPerformComponent = (MechaPerformComponent)(object)componentTemplate;
		CurrentDriver = mechaPerformComponent.CurrentDriver;
		CurrentDriverRoleId = mechaPerformComponent.CurrentDriverRoleId;
		LastDriver = mechaPerformComponent.LastDriver;
		return true;
	}
}
