namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowerMechaHandlerFactory : IPlayerFollowerHandlerFactory<IPlayerFollowerMechaHandler>
{
	public IPlayerFollowerMechaHandler Create(int playerId)
	{
		PlayerFollowerMechaHandler playerFollowerMechaHandler = new PlayerFollowerMechaHandler();
		playerFollowerMechaHandler.SetPlayerId(playerId);
		return playerFollowerMechaHandler;
	}
}
