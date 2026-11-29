using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;

public interface IPlayerFollowerChairHandler : IPlayerFollowerHandler
{
	void SummonChair();

	long GetChairCreatureDataId();

	bool IsSummonedChairSitDownNotSettled(Entity chairEntity);

	bool IsSummonedChairManualSitBlocked(Entity chairEntity);

	bool IsChairSpaceOccupied(Entity chairEntity);

	void SetChairSpaceOccupied(Entity chairEntity, bool occupied, AActor? triggerActor = null, AActor? currentOccupantActor = null);

	void ExitSitDownDueToOverlap();

	void ExitSitDownDueToPlayerMove();

	void RecallChairDueToTickGroundCheck();

	void HideChairDueToLeaveRange(Entity chairEntity, int transactionVersion);

	void TryStartRemoteVisibilityByChairEntity(Entity chairEntity);

	void TryRebindLocalChairEntity(Entity chairEntity);

	void OnRemoteChairPresentationNotify(long chairCreatureDataId, bool isShow, Vector? location, Rotator? rotation);
}
