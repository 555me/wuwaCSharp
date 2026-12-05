namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveEffectBaseT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public IRemoveEffectBaseT()
	{
		Type = EEffectType.Effect;
		Path = null;
	}
}
