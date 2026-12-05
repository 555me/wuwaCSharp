namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowerVehicleHandlerFactory : IPlayerFollowerHandlerFactory<IPlayerFollowerVehicleHandler>
{
	public IPlayerFollowerVehicleHandler Create(int playerId)
	{
		return new PlayerFollowerVehicleHandler();
	}
}
