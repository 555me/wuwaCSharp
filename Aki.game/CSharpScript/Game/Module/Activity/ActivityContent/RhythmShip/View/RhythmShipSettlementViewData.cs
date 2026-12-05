using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;

public class RhythmShipSettlementViewData : IRhythmShipSettlementViewData
{
	public int SubLevelId { get; set; }

	public RhythmSettleReasonPb Reason
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public RhythmResultPayload Payload { get; set; }

	public Dictionary<ERhythmShipSettlementType, int> SettlementItemMap { get; set; }
}
