using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public interface IRhythmShipSettlementViewData
{
	int SubLevelId { get; set; }

	RhythmSettleReasonPb Reason { get; set; }

	RhythmResultPayload Payload { get; set; }

	Dictionary<ERhythmShipSettlementType, int> SettlementItemMap { get; set; }
}
