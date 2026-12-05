using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class ISceneItemSequenceEventData_SetValue
{
	public string SeqGuid;

	public string SeqPath;

	public List<ISceneItemSeqEventCbType> EventCallbacks;
}
