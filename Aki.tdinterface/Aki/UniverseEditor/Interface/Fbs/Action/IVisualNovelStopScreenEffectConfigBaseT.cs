namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelStopScreenEffectConfigBaseT
{
	public EVisualNovelStopScreenEffectType Type { get; set; }

	public IVisualNovelStopScreenEffectConfigBaseT()
	{
		Type = EVisualNovelStopScreenEffectType.Persistent;
	}
}
