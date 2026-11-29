using System.Collections.Generic;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class FollowDefine
{
	public const int PRIORITY_VEHICLE = 103;

	public const int WAIT_FOLLOWER_TIME = 90000;

	[StaticVariableRuleIgnore]
	public static readonly Dictionary<int, int> PlayerFollowerPriority = new Dictionary<int, int>
	{
		{ 1, 100 },
		{ 2, 98 },
		{ 3, 99 },
		{ 666, 97 },
		{ 4, 99999 }
	};
}
