using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Logic;

public interface ISkillContext
{
	void ApplyAllureSmallRecolor(int skillId);

	void ApplyAllureUltimateRecolor(int skillId, IReadOnlyList<int> sourceRanks, int targetRank);

	IReadOnlyList<GridPosition> PickChainCells(int count, out bool anyEffectCarrier);

	void AttachChain(GridPosition pos, int[] chainExtra, bool withBomb, bool withTrail);

	int NextRandom(int maxExclusive);
}
