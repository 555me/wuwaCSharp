namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPlayScreenEffectPersistentT
{
	public EVisualNovelScreenEffectType Type { get; set; }

	public string PersistentEffectPath { get; set; }

	public IVisualNovelPlayScreenEffectPersistentT()
	{
		Type = EVisualNovelScreenEffectType.OneShot;
		PersistentEffectPath = null;
	}
}
