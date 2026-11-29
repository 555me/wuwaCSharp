using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.MechanismTimeline;

public class MechanismEventInfo : IMechanismEventInfo
{
	public required ISceneItemSeqEventCbType Info { get; set; }

	public required string SeqGuid { get; set; }
}
