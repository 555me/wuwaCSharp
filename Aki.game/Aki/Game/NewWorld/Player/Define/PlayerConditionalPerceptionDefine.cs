using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace Aki.Game.NewWorld.Player.Define;

public static class PlayerConditionalPerceptionDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EConditionalPerceptionEnableType, HashSet<ENearbyTrackingType>> ConditionalPerceptionEntityTagsMap = new Dictionary<EConditionalPerceptionEnableType, HashSet<ENearbyTrackingType>> { [EConditionalPerceptionEnableType.LawlessZone] = new HashSet<ENearbyTrackingType> { (ENearbyTrackingType)4 } };
}
