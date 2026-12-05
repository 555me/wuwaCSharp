namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayEffectT
{
	public string Path { get; set; }

	public TPos2Union Pos2 { get; set; }

	public IPlayEffectT()
	{
		Path = null;
		Pos2 = null;
	}
}
