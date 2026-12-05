using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket;

public class ElementalFieldBlockReactionForFire : IElementalFieldReaction
{
	private readonly HashSet<int> RequestedTargets = new HashSet<int>();

	private bool CanAffect(EntityHandle detector, EntityHandle target)
	{
		if (!target.Valid)
		{
			return false;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		return FormationDataController.Instance.GetPlayerEntity(playerId) == target.Entity;
	}

	public void ExecuteEnter(EntityHandle detector, EntityHandle target)
	{
		if (!RequestedTargets.Contains(target.Id) && CanAffect(detector, target))
		{
			ElementalCasketModel.Instance.RequestFireFieldBlock();
			RequestedTargets.Add(target.Id);
		}
	}

	public void ExecuteLeave(EntityHandle detector, EntityHandle target)
	{
		if (RequestedTargets.Contains(target.Id))
		{
			ElementalCasketModel.Instance.ReleaseFireFieldBlock();
			RequestedTargets.Remove(target.Id);
		}
	}
}
