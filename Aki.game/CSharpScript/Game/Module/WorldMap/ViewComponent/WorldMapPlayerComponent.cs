using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Base;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public class WorldMapPlayerComponent(OneOf<MapComponent, MapComponentContainer, MapEntity> parent) : MapComponent(parent)
{
	public override EMapComponent ComponentType => EMapComponent.WorldMapPlayer;

	public Vector2D? PlayerUiPosition { get; private set; } = Vector2D.Create(0.0, 0.0);

	public Vector? PlayerWorldPosition { get; private set; }

	public float PlayerRotation { get; set; }

	public bool PlayerOutOfBound { get; set; }

	public void UpdatePlayerPosition()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null)
		{
			return;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		CharacterActorComponent characterActorComponent = ((entity != null) ? ((Entity)entity).GetComponent<CharacterActorComponent>() : null);
		if (characterActorComponent != null)
		{
			if (!MapModel.Instance.CurrentInWorld)
			{
				Vector lastBigScenePlayerPosition = MapUtil.GetLastBigScenePlayerPosition();
				PlayerWorldPosition = lastBigScenePlayerPosition;
			}
			else
			{
				PlayerWorldPosition = characterActorComponent.ActorLocationProxy;
			}
			Vector2D val = Vector2D.Create(PlayerWorldPosition.X, PlayerWorldPosition.Y);
			PlayerUiPosition = MapUtil.WorldPosition2UiPosition2D(val, val);
			PlayerRotation = 0f - (characterActorComponent.ActorRotation.Yaw + 90f);
		}
	}
}
