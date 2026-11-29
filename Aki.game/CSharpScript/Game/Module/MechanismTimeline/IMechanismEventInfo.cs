using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.MechanismTimeline;

public interface IMechanismEventInfo
{
	ISceneItemSeqEventCbType Info { get; set; }

	string SeqGuid { get; set; }
}
