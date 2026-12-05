using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

namespace CSharpScript.Game.Utils.Command;

public class TCommandHandleParamsAddFollower : TCommandHandleParams<ICommandTypeAddFollower>
{
	public required PlayerFollowerInfo PlayerFollowerInfo;
}
