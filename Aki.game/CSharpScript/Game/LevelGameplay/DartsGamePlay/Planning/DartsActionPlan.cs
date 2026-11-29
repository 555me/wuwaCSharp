using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public sealed class DartsActionPlan : IDartsFrozenPlan
{
	public string ActionId { get; }

	public EDartsSide Owner { get; }

	public EDartsActionKind Kind { get; }

	public bool Simultaneous { get; }

	public bool ConsumeRemainingTurn { get; }

	public IReadOnlyList<DartsProjectilePlan> Projectiles { get; }

	public int ProjectileCount => Projectiles.Count;

	public bool IsFrozen => true;

	public DartsActionPlan(string actionId, EDartsSide owner, EDartsActionKind kind, bool simultaneous, bool consumeRemainingTurn, IReadOnlyList<DartsProjectilePlan> projectiles)
	{
		if (string.IsNullOrWhiteSpace(actionId))
		{
			throw new ArgumentException("Action id is required", "actionId");
		}
		if (projectiles.Count <= 0 || projectiles.Count > 3)
		{
			throw new ArgumentOutOfRangeException("projectiles");
		}
		ActionId = actionId;
		Owner = owner;
		Kind = kind;
		Simultaneous = simultaneous;
		ConsumeRemainingTurn = consumeRemainingTurn;
		DartsProjectilePlan[] array = new DartsProjectilePlan[projectiles.Count];
		for (int i = 0; i < projectiles.Count; i++)
		{
			if (projectiles[i].ProjectileIndex != i)
			{
				throw new ArgumentException("Projectile indices must be contiguous from zero", "projectiles");
			}
			array[i] = projectiles[i];
		}
		Projectiles = array;
	}
}
