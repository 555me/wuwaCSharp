using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAnsEventT
{
	public ESceneItemSeqEventCbType Type { get; set; }

	public string EventName { get; set; }

	public IActionInfoT Action { get; set; }

	public float Duration { get; set; }

	public IAnsEventT()
	{
		Type = ESceneItemSeqEventCbType.ANS;
		EventName = null;
		Action = null;
		Duration = 0f;
	}
}
