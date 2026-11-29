namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IItemGetUiConfigSpecialQuestT
{
	public EItemGetUiType Type { get; set; }

	public string Title { get; set; }

	public bool ShowDetail { get; set; }

	public byte NullMask { get; set; }

	public IItemGetUiConfigSpecialQuestT()
	{
		Type = EItemGetUiType.None;
		Title = null;
		ShowDetail = false;
		NullMask = 0;
	}
}
