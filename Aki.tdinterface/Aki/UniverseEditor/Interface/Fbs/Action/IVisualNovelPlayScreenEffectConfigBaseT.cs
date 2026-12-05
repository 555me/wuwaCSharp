namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPlayScreenEffectConfigBaseT
{
	public EVisualNovelScreenEffectType Type { get; set; }

	public IVisualNovelPlayScreenEffectConfigBaseT()
	{
		Type = EVisualNovelScreenEffectType.OneShot;
	}
}
