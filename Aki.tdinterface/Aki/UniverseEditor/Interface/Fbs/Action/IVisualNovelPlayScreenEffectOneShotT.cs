namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPlayScreenEffectOneShotT
{
	public EVisualNovelScreenEffectType Type { get; set; }

	public string OneShotEffectPath { get; set; }

	public IVisualNovelPlayScreenEffectOneShotT()
	{
		Type = EVisualNovelScreenEffectType.OneShot;
		OneShotEffectPath = null;
	}
}
