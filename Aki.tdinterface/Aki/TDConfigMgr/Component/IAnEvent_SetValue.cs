using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IAnEvent_SetValue
{
	public ESceneItemSeqEventCbType Type;

	public string EventName;

	public ActionInfo Action;
}
