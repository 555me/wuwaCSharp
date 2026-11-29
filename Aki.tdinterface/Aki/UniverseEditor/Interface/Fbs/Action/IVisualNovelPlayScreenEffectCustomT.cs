namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelPlayScreenEffectCustomT
{
	public EVisualNovelScreenEffectType Type { get; set; }

	public EVisualNovelScreenEffectCustomType CustomType { get; set; }

	public IVisualNovelPlayScreenEffectCustomT()
	{
		Type = EVisualNovelScreenEffectType.OneShot;
		CustomType = EVisualNovelScreenEffectCustomType.BurstEye;
	}
}
