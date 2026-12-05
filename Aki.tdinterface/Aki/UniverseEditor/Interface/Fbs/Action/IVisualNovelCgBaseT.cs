namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelCgBaseT
{
	public EVisualNovelCgType Type { get; set; }

	public IVisualNovelCgBaseT()
	{
		Type = EVisualNovelCgType.LoadPrefab;
	}
}
