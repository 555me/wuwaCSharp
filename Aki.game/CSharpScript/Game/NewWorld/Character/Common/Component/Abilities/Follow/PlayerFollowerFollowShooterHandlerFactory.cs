namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowerFollowShooterHandlerFactory : IPlayerFollowerHandlerFactory<IPlayerFollowerFollowShooterHandler>
{
	public IPlayerFollowerFollowShooterHandler Create(int playerId)
	{
		return new PlayerFollowerFollowShooterHandler(playerId);
	}
}
