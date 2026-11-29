namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public class PlayerFollowerInfo(long creatureDataId, int? priority = 0)
{
	public long CreatureDataId = creatureDataId;

	public int Priority = priority.GetValueOrDefault();

	public static int Compare(PlayerFollowerInfo a, PlayerFollowerInfo b)
	{
		return a.Priority - b.Priority;
	}
}
