using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAnEventT
{
	public ESceneItemSeqEventCbType Type { get; set; }

	public string EventName { get; set; }

	public IActionInfoT Action { get; set; }

	public IAnEventT()
	{
		Type = ESceneItemSeqEventCbType.ANS;
		EventName = null;
		Action = null;
	}
}
