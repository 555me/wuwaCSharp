namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public static class DartsAbilityPriority
{
	public const int FatalStrike = 1;

	public const int TripleBurst = 2;

	public const int GuaranteedHit = 3;

	public const int MirrorCatchUp = 4;

	public const int BlockFinishRoute = 5;

	public const int NonCompeting = int.MaxValue;

	public static bool IsHigherPriority(in DartsEffectCommand candidate, in DartsEffectCommand current)
	{
		if (candidate.Priority >= current.Priority)
		{
			if (candidate.Priority == current.Priority)
			{
				return candidate.StableIndex < current.StableIndex;
			}
			return false;
		}
		return true;
	}
}
