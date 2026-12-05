namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelCgLoadPrefabT
{
	public EVisualNovelCgType Type { get; set; }

	public int PrefabId { get; set; }

	public string AnimationName { get; set; }

	public IVisualNovelCgLoadPrefabT()
	{
		Type = EVisualNovelCgType.LoadPrefab;
		PrefabId = 0;
		AnimationName = null;
	}
}
