namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

internal class PlayerFollowerChairHandlerFactory : IPlayerFollowerHandlerFactory<IPlayerFollowerChairHandler>
{
	public IPlayerFollowerChairHandler Create(int playerId)
	{
		return PlayerFollowerChairHandler.Create(playerId);
	}
}
