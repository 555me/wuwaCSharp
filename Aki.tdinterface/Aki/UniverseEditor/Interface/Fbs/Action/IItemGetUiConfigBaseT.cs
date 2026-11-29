namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IItemGetUiConfigBaseT
{
	public EItemGetUiType Type { get; set; }

	public IItemGetUiConfigBaseT()
	{
		Type = EItemGetUiType.None;
	}
}
