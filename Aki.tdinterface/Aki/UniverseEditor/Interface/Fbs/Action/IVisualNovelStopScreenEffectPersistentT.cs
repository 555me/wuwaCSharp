namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelStopScreenEffectPersistentT
{
	public EVisualNovelStopScreenEffectType Type { get; set; }

	public string PersistentEffectPath { get; set; }

	public IVisualNovelStopScreenEffectPersistentT()
	{
		Type = EVisualNovelStopScreenEffectType.Persistent;
		PersistentEffectPath = null;
	}
}
