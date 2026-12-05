namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveInteractDanmakuListenerGroupT
{
	public TLiveInteractDanmakuTriggerUnion Trigger { get; set; }

	public int DanmakuPoolId { get; set; }

	public int TriggerCount { get; set; }

	public int MaxTriggerCount { get; set; }

	public ILiveInteractDanmakuListenerGroupT()
	{
		Trigger = null;
		DanmakuPoolId = 0;
		TriggerCount = 0;
		MaxTriggerCount = 0;
	}
}
