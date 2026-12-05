namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayEffect2T
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public IPlayEffect2T()
	{
		Type = EEffectType.Effect;
		Path = null;
	}
}
