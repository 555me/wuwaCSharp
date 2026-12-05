namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

internal static class PlayerFollowerChairHandlerFactoryInstance
{
	public static IPlayerFollowerHandlerFactory<IPlayerFollowerChairHandler> Instance { get; } = new PlayerFollowerChairHandlerFactory();
}
