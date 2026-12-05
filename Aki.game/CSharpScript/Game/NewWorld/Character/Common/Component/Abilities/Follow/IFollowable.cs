namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IFollowable
{
	EntityHandle? GetFollower();

	bool IsFollowerEnable();
}
