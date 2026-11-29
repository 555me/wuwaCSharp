using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IAnsEvent_SetValue
{
	public ESceneItemSeqEventCbType Type;

	public string EventName;

	public ActionInfo Action;

	public float Duration;
}
