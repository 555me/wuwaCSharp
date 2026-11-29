namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IVisualNovelCgLoadImageT
{
	public EVisualNovelCgType Type { get; set; }

	public int ImageId { get; set; }

	public IVisualNovelCgLoadImageT()
	{
		Type = EVisualNovelCgType.LoadPrefab;
		ImageId = 0;
	}
}
