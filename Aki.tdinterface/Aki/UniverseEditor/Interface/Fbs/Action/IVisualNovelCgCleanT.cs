namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelCgCleanT
{
	public EVisualNovelCgType Type { get; set; }

	public IVisualNovelCgCleanT()
	{
		Type = EVisualNovelCgType.LoadPrefab;
	}
}
