using System;

namespace Aki.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IChairPresentationHost
{
	int OwnerPlayerId { get; }

	long ChairCreatureDataId { get; set; }

	bool IsChairShown { get; set; }

	Func<bool> IsLocalOwner { get; set; }

	Action<Entity, EChairPerformanceState> ChangeChairPerformanceState { get; set; }

	Action<Entity, bool> SetChairPerformanceControlledExternally { get; set; }

	Action CleanupCurrentChair { get; set; }
}
