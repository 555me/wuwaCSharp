using Aki.Protocol;

public sealed class DiceGameEntityCreateData
{
	internal DiceGameMatchUnit Entity { get; }

	internal DiceGameEntityCreateData(DiceGameMatchUnit entityData)
	{
		Entity = entityData;
	}
}
