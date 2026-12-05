using System.Collections.Generic;
using CSharpScript.Game.LevelEntityAbility;
using CSharpScript.Game.LevelGamePlay.SceneInteract;

namespace CSharpScript.Game.NewWorld.Player.Component;

public class PlayerSceneInteractComponent : EntityComponent
{
	private LevelEntityAbilityContainer? AbilityContainer;

	private ISceneInteractPoint? BestInteractPoint;

	private readonly HashSet<int> InteractingPointIds = new HashSet<int>();

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	public void SetBestInteractPoint(ISceneInteractPoint? bestInteractPoint)
	{
		BestInteractPoint = bestInteractPoint;
	}

	public ISceneInteractPoint? GetBestInteractPoint()
	{
		return BestInteractPoint;
	}

	public int? AddInteractingPoint(ISceneInteractPoint point)
	{
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (!pointId.HasValue)
		{
			return null;
		}
		InteractingPointIds.Add(pointId.Value);
		return pointId;
	}

	public void RemoveInteractingPoint(int pointId)
	{
		InteractingPointIds.Remove(pointId);
	}

	public bool IsInteractingPoint(ISceneInteractPoint point)
	{
		int? pointId = SceneInteractPointManager.Instance.GetPointId(point);
		if (pointId.HasValue)
		{
			return InteractingPointIds.Contains(pointId.Value);
		}
		return false;
	}

	protected override bool OnStart()
	{
		if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId() == PlayerInfoModel.Instance.GetId())
		{
			AbilityContainer = new LevelEntityAbilityContainer(((EntityComponent)this).Entity);
			AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSearchSceneInteractPoint);
			AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSceneInteractPointView);
			AbilityContainer.AddAbility(ELevelEntityAbilityType.PlayerSceneInteractTag);
			SceneInteractPointManager.Instance.AddPointRemovedListener(OnInteractPointRemoved);
		}
		return true;
	}

	protected override void OnTick(float delta)
	{
		AbilityContainer?.Tick(delta);
	}

	protected override bool OnEnd()
	{
		if (((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPlayerId() == PlayerInfoModel.Instance.GetId())
		{
			SceneInteractPointManager.Instance.RemovePointRemovedListener(OnInteractPointRemoved);
		}
		BestInteractPoint = null;
		InteractingPointIds.Clear();
		AbilityContainer?.Destroy();
		AbilityContainer = null;
		return true;
	}

	private void OnInteractPointRemoved(int pointId)
	{
		InteractingPointIds.Remove(pointId);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PlayerSceneInteractComponent playerSceneInteractComponent = (PlayerSceneInteractComponent)(object)componentTemplate;
		if (playerSceneInteractComponent.AbilityContainer == null)
		{
			AbilityContainer = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)AbilityContainer), "AbilityContainer"))
		{
			return false;
		}
		if (playerSceneInteractComponent.BestInteractPoint == null)
		{
			BestInteractPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BestInteractPoint), "BestInteractPoint"))
		{
			return false;
		}
		if (playerSceneInteractComponent.InteractingPointIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<int>(InteractingPointIds), "InteractingPointIds"))
		{
			return false;
		}
		return true;
	}
}
