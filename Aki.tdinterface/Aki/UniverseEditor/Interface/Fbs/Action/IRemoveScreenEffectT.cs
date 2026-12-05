namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveScreenEffectT
{
	public EEffectType Type { get; set; }

	public string Path { get; set; }

	public IRemoveScreenEffectT()
	{
		Type = EEffectType.Effect;
		Path = null;
	}
}
