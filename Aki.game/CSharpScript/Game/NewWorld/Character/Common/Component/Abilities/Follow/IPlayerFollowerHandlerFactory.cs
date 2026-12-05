namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IPlayerFollowerHandlerFactory<out T> where T : IPlayerFollowerHandler
{
	T Create(int playerId);
}
