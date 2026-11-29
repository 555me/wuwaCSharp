using System;
using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public sealed class DartsCompiledAbilitySet
{
	public int SkillConfigId { get; }

	public IReadOnlyList<DartsEffectCommand> Commands { get; }

	private DartsEffectCommand[] TurnStartCommands { get; }

	private DartsEffectCommand[] BeforeProjectileCommands { get; }

	private DartsEffectCommand[] AfterHitResolvedCommands { get; }

	private DartsEffectCommand[] AfterProjectileCommands { get; }

	public DartsCompiledAbilitySet(int skillConfigId, DartsEffectCommand[] commands)
	{
		SkillConfigId = skillConfigId;
		Commands = commands;
		TurnStartCommands = CopyCommands(commands, EDartsPlanningAbilityTrigger.PlanTurnStart);
		BeforeProjectileCommands = CopyCommands(commands, EDartsPlanningAbilityTrigger.PlanBeforeProjectile);
		AfterHitResolvedCommands = CopyCommands(commands, EDartsPlanningAbilityTrigger.PlanAfterHitResolved);
		AfterProjectileCommands = CopyCommands(commands, EDartsPlanningAbilityTrigger.PlanAfterProjectile);
	}

	public IReadOnlyList<DartsEffectCommand> GetCommands(EDartsPlanningAbilityTrigger trigger)
	{
		return trigger switch
		{
			EDartsPlanningAbilityTrigger.PlanTurnStart => (IReadOnlyList<DartsEffectCommand>)TurnStartCommands, 
			EDartsPlanningAbilityTrigger.PlanBeforeProjectile => BeforeProjectileCommands, 
			EDartsPlanningAbilityTrigger.PlanAfterHitResolved => AfterHitResolvedCommands, 
			EDartsPlanningAbilityTrigger.PlanAfterProjectile => AfterProjectileCommands, 
			_ => Array.Empty<DartsEffectCommand>(), 
		};
	}

	private static DartsEffectCommand[] CopyCommands(IReadOnlyList<DartsEffectCommand> commands, EDartsPlanningAbilityTrigger trigger)
	{
		int num = 0;
		for (int i = 0; i < commands.Count; i++)
		{
			if (commands[i].Trigger == trigger)
			{
				num++;
			}
		}
		if (num == 0)
		{
			return Array.Empty<DartsEffectCommand>();
		}
		DartsEffectCommand[] array = new DartsEffectCommand[num];
		int num2 = 0;
		for (int j = 0; j < commands.Count; j++)
		{
			if (commands[j].Trigger == trigger)
			{
				array[num2++] = commands[j];
			}
		}
		return array;
	}
}
